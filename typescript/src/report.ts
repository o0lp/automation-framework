/** Results of tests, programs and budgets, and one report of them all. The texts are in spec/. */

import { copyFileSync, mkdirSync, statSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { reportFor } from "./bug-reports.ts";
import { cell, clean, fence, formatNumber, formatSeconds, groupBy, lastPart } from "./text.ts";

/** How a test ended. A flaky one failed, and passed when it was run again. */
export type TestOutcome = "passed" | "failed" | "skipped" | "flaky";

/** The result of one test or check. */
export interface TestCaseResult {
    /** Usually the file and the groups of the test. */
    readonly suite: string;
    readonly name: string;
    readonly outcome: TestOutcome;
    /** What tells this test from all others: its file, groups and name. */
    readonly id?: string | undefined;
    /** In milliseconds. */
    readonly duration?: number | undefined;
    /** Why it failed or was skipped. For a flaky test, why it failed the first time. */
    readonly message?: string | undefined;
    readonly details?: string | undefined;
    /** Full paths of files such as screenshots and logs. */
    readonly attachments?: readonly string[] | undefined;
    /** How often it ran. The default is 1. */
    readonly attempts?: number | undefined;
    /** The report that the test wrote about its failure. Without one, the summary makes one. */
    readonly bugReport?: string | undefined;
}

export interface ReportOptions {
    /** Whether a flaky test makes the whole report fail. Flaky tests are listed either way. */
    readonly failOnFlaky?: boolean | undefined;
}

/** Results merged from any number of test runs, programs and budgets. */
export class TestReport {
    readonly title: string;
    readonly results: readonly TestCaseResult[];
    readonly failOnFlaky: boolean;

    constructor(
        title: string,
        results: Iterable<TestCaseResult>,
        { failOnFlaky = false }: ReportOptions = {},
    ) {
        this.title = title;
        this.results = [...results];
        this.failOnFlaky = failOnFlaky;
    }

    count(outcome: TestOutcome): number {
        return this.results.filter((result) => result.outcome === outcome).length;
    }

    /** Whether something ran and nothing failed. A report in which no test ran is not a success. */
    get succeeded(): boolean {
        return (
            !this.count("failed") &&
            !(this.failOnFlaky && this.count("flaky")) &&
            this.results.some(({ outcome }) => outcome !== "skipped")
        );
    }

    /** 0 for success, otherwise 1. Put it in `process.exitCode`. */
    get exitCode(): 0 | 1 {
        return this.succeeded ? 0 : 1;
    }
}

/** Writes `summary.md` and `junit.xml`, and copies attachments to an `attachments` folder. */
export function writeReport(report: TestReport, directory: string): void {
    mkdirSync(directory, { recursive: true });
    const copied = new TestReport(report.title, copyAttachments(report.results, directory), report);
    writeFileSync(join(directory, "summary.md"), toMarkdown(copied));
    writeFileSync(join(directory, "junit.xml"), toJUnit(copied));
}

/** Formats a report for a pull request or `GITHUB_STEP_SUMMARY`. */
export function toMarkdown(report: TestReport): string {
    const outcomes = ["passed", "failed", "flaky", "skipped"] as const;
    const counts = outcomes.map((outcome) => `${report.count(outcome)} ${outcome}`).join(", ");
    const of = (outcome: TestOutcome) => report.results.filter((result) => result.outcome === outcome);
    let text = `# ${cell(report.title)}\n\n**${report.succeeded ? "Passed" : "Failed"}.** ${counts}.\n`;
    if (of("skipped").length === report.results.length) text += "\nNo test ran.\n";
    text += describeProblems(of("failed"), "Failed");
    text += describeProblems(of("flaky"), "Flaky (failed, then passed when run again)");
    text +=
        "\n## Suites\n\n| Suite | Passed | Failed | Flaky | Skipped | Time |\n|---|---:|---:|---:|---:|---:|\n";
    for (const [name, results] of groupBy(report.results, ({ suite }) => suite)) {
        const part = new TestReport(name, results);
        const numbers = outcomes.map((outcome) => `${part.count(outcome)} | `).join("");
        text += `| ${cell(name)} | ${numbers}${formatSeconds(totalTime(results))} |\n`;
    }
    if (of("skipped").length) {
        text += "\n## Skipped\n\n";
        for (const result of of("skipped"))
            text += `- ${fullName(result)}${result.message?.trim() ? ` (${cell(result.message)})` : ""}\n`;
    }
    const notes = of("passed").filter((it) => it.message !== undefined || it.attachments?.length);
    if (notes.length) {
        text += "\n## Details of passed checks\n\n";
        for (const result of notes) {
            const message = result.message === undefined ? "" : `: ${cell(result.message)}`;
            text += `- ${fullName(result)}${message}${links(result, " ")}\n`;
        }
    }
    return text;
}

function describeProblems(results: TestCaseResult[], heading: string): string {
    let text = results.length ? `\n## ${heading}\n` : "";
    for (const result of results) {
        text += `\n### ${fullName(result)}\n\n`;
        if ((result.attempts ?? 1) > 1) text += `Ran ${result.attempts} times.\n\n`;
        // A page that shows Markdown, such as the job summary of GitHub, puts a copy button on this block.
        const body = clean(reportFor(result));
        const marks = fence(body);
        text += `${marks}markdown\n${body}\n${marks}\n${links(result, "\n")}`;
        if (result.attachments?.length) text += "\n";
    }
    return text;
}

function fullName({ suite, name }: TestCaseResult): string {
    return cell(`${suite}: ${name}`);
}

function links({ attachments = [] }: TestCaseResult, before: string): string {
    return attachments
        .map((file) => {
            const parts = file.replaceAll("\\", "/").split("/");
            return `${before}[${cell(parts.at(-1) ?? "")}](${parts.map(encode).join("/")})`;
        })
        .join("");
}

/** As encodeURIComponent, and also what would end a link in Markdown. */
function encode(part: string): string {
    return encodeURIComponent(part).replace(
        /[!'()*]/g,
        (it) => `%${it.charCodeAt(0).toString(16).toUpperCase()}`,
    );
}

function totalTime(results: readonly TestCaseResult[]): number {
    return results.reduce((sum, { duration = 0 }) => sum + duration, 0);
}

/** An element as in spec/: its name, its attributes, and its text or children. */
export type Element = [name: string, attributes: Record<string, string>, content: string | Element[]];

/** Formats a report as JUnit XML, which most CI systems can read. */
export function toJUnit(report: TestReport): string {
    return `<?xml version="1.0" encoding="utf-8"?>\n${writeElement(toElements(report))}\n`;
}

export function toElements({ title, results }: TestReport): Element {
    const suites = [...groupBy(results, ({ suite }) => suite)].map(([name, suite]): Element => {
        return ["testsuite", { name: clean(name), ...totals(suite) }, suite.map(toTestCase)];
    });
    return ["testsuites", { name: clean(title), ...totals(results) }, orText(suites)];
}

function totals(results: readonly TestCaseResult[]): Record<string, string> {
    const report = new TestReport("", results);
    return {
        tests: String(results.length),
        failures: String(report.count("failed")),
        skipped: String(report.count("skipped")),
        time: formatNumber(totalTime(results) / 1000),
    };
}

const TAGS = { failed: "failure", flaky: "flakyFailure", skipped: "skipped" };

function toTestCase(result: TestCaseResult): Element {
    const { suite, name, outcome, message = "", details = "", duration = 0, attachments = [] } = result;
    const children: Element[] = [];
    if (outcome !== "passed") children.push([TAGS[outcome], { message: clean(message) }, clean(details)]);
    if (attachments.length)
        children.push([
            "system-out",
            {},
            clean(attachments.map((file) => `[[ATTACHMENT|${file}]]`).join("\n")),
        ]);
    const about = { classname: clean(suite), name: clean(name), time: formatNumber(duration / 1000) };
    return ["testcase", about, orText(children)];
}

function orText(children: Element[]): Element[] | string {
    return children.length ? children : "";
}

const ESCAPES: Record<string, string> = { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" };

function writeElement([name, attributes, content]: Element): string {
    // A reader of XML would make spaces of the line ends in an attribute, and change the ones in a text.
    const inText = (text: string) => text.replace(/[&<>"]/g, (it) => ESCAPES[it]!).replaceAll("\r", "&#13;");
    const inAttribute = (text: string) => inText(text).replaceAll("\n", "&#10;").replaceAll("\t", "&#9;");
    const start = Object.entries(attributes).map(([key, value]) => ` ${key}="${inAttribute(value)}"`);
    const inside = typeof content === "string" ? inText(content) : content.map(writeElement).join("");
    const tag = `${name}${start.join("")}`;
    return inside ? `<${tag}>${inside}</${name}>` : `<${tag} />`;
}

function copyAttachments(results: readonly TestCaseResult[], folder: string): TestCaseResult[] {
    let count = 0;
    const copy = (source: string) => {
        const number = String(++count).padStart(3, "0");
        if (!statSync(source, { throwIfNoEntry: false })?.isFile()) return `missing: ${lastPart(source)}`;
        const name = `attachments/${number}-${lastPart(source)}`;
        mkdirSync(join(folder, "attachments"), { recursive: true });
        copyFileSync(source, join(folder, name));
        return name;
    };
    return results.map((result) => ({ ...result, attachments: result.attachments?.map(copy) }));
}
