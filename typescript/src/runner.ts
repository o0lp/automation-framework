/** Runs a test suite with its own test runner, accounts for every test, and runs failed tests again. */

import { randomUUID } from "node:crypto";
import { existsSync, mkdirSync, readFileSync, writeFileSync } from "node:fs";
import { createRequire } from "node:module";
import { basename, dirname, join, resolve } from "node:path";
import { pathToFileURL } from "node:url";
import { findReport } from "./bug-reports.ts";
import { type ProgramResult, runProgram } from "./program.ts";
import type { TestCaseResult } from "./report.ts";
import { type Ended, type Found, type Listed, NOTES, type Note, type Place, RESULTS, TASK } from "./task.ts";
import { clean } from "./text.ts";

/** The test runners that `runTests` can start. */
export type TestRunner = "vitest" | "jest" | "playwright" | "node:test";

export interface RunOptions {
    /** Files, or patterns as the test runner has them. The default is everything that it finds. */
    readonly files?: readonly string[] | undefined;
    /** How often a failed test runs again. The default is 0. */
    readonly retries?: number | undefined;
    /** For each run, in milliseconds. The default is 30 minutes. */
    readonly timeout?: number | undefined;
    /** More options for the test runner, such as `["--project=firefox"]`. */
    readonly args?: readonly string[] | undefined;
    /** Adds variables, and removes one whose value is undefined. */
    readonly env?: Readonly<Record<string, string | undefined>> | undefined;
    /** The folder of the project with the tests. The default is the current one. */
    readonly cwd?: string | undefined;
}

/**
 * Runs the tests and returns one result for each.
 *
 * Every test that the test runner finds is accounted for. Only tests that reported a failure run again, up to
 * `retries` times. One that then passes is flaky. A process that crashes or reaches its `timeout` is a failure that a
 * retry can't clear. Each run gets a folder of its own in `resultsDirectory`.
 */
export async function runTests(
    runner: TestRunner,
    resultsDirectory: string,
    options: RunOptions = {},
): Promise<TestCaseResult[]> {
    if (!Object.hasOwn(RUNNERS, runner)) throw new TypeError(`There is no test runner '${runner}'.`);
    const { retries = 0 } = options;
    if (!Number.isInteger(retries) || retries < 0)
        throw new RangeError("The number of retries can't be negative.");
    const time = new Date().toISOString().replace(/\D/g, "").slice(0, 14);
    const name = `${runner.replace(":", "-")}-${time}-${randomUUID().slice(0, 6)}`;
    const root = resolve(resultsDirectory, name);
    const places = new Map<string, Place>();
    let results = await run(runner, join(root, "run"), options, places);
    for (let retry = 1; retry <= retries; retry++) {
        const failed = [...new Set(results.filter(canRunAgain).map(keyOf))];
        const again = failed.flatMap((key) => places.get(key) ?? []);
        if (!again.length) break;
        results = mergeRetry(
            results,
            await run(runner, join(root, `retry-${retry}`), options, places, again),
        );
    }
    return results;
}

function canRunAgain({ outcome, id, attempts = 1 }: TestCaseResult): boolean {
    return outcome === "failed" && id !== undefined && attempts > 0;
}

function keyOf({ id = "", name }: Pick<TestCaseResult, "id" | "name">): string {
    return JSON.stringify([id, name]);
}

export function mergeRetry(
    results: readonly TestCaseResult[],
    again: readonly TestCaseResult[],
): TestCaseResult[] {
    const merged = results.map((result): TestCaseResult => {
        const { attempts = 1 } = result;
        const reruns = again.filter((it) => (it.attempts ?? 1) > 0 && keyOf(it) === keyOf(result));
        if (!canRunAgain(result) || !reruns.length) return result;
        // The failed one is only cleared when every rerun with its name passed.
        const hasRecovered = reruns.every(({ outcome }) => outcome === "passed");
        return { ...result, outcome: hasRecovered ? "flaky" : "failed", attempts: attempts + 1 };
    });
    // Keep failures of the process itself, such as a crash.
    return [...merged, ...again.filter(({ outcome, id }) => outcome === "failed" && id === undefined)];
}

async function run(
    runner: TestRunner,
    folder: string,
    { files = [], timeout = 1_800_000, args = [], env, cwd }: RunOptions,
    places: Map<string, Place>,
    again?: readonly Place[],
): Promise<TestCaseResult[]> {
    mkdirSync(folder, { recursive: true });
    const { command, select } = RUNNERS[runner];
    const program = await runProgram(
        [process.execPath, ...command(cwd ?? "."), ...args, ...(again ? select(again) : files)],
        // Without NODE_TEST_CONTEXT, node:test doesn't take this run for a part of the one that started it.
        { timeout, cwd, env: { NODE_TEST_CONTEXT: undefined, ...env, [TASK]: folder } },
    );
    writeFileSync(join(folder, "output.txt"), program.output + program.error);
    return collect(runner, folder, program, places);
}

function collect(
    runner: TestRunner,
    folder: string,
    program: ProgramResult,
    places: Map<string, Place>,
): TestCaseResult[] {
    const lines = readLines<Listed | Ended>(join(folder, RESULTS));
    const listed = lines.flatMap((line) => ("listed" in line ? line.listed : []));
    const ended = mergeAttempts(lines.filter((line): line is Ended => "outcome" in line));
    for (const found of [...listed, ...ended])
        if (found.id && found.place) places.set(keyOf({ id: found.id, name: found.name }), found.place);
    const notes = Map.groupBy(readLines<Note>(join(folder, NOTES)), ({ id }) => id);
    const results = ended.map((line) => toResult(line, notes.get(line.id ?? "") ?? []));
    const hasFailed = results.some(({ outcome }) => outcome === "failed");
    // Test runners end with 1 when a test failed. Anything else means that tests may be missing.
    const isBroken = !program.succeeded && !(program.exitCode === 1 && hasFailed);
    if (isBroken)
        results.push({
            ...program.toTestResult(runner, basename(folder)),
            message: `The test process ${program.describe()}.`,
            attachments: [join(folder, "output.txt")],
        });
    const reported = new Set(ended.map((line) => keyOf(line)));
    for (const { suite, name, id } of listed)
        if (!reported.has(keyOf({ id, name })))
            results.push({
                suite,
                name,
                id,
                outcome: isBroken ? "failed" : "skipped",
                attempts: 0,
                message: isBroken
                    ? "No result, because the test process stopped early."
                    : "The test runner did not run this test.",
            });
    return results;
}

/** A test runner can run a failed test again by itself. The last attempt counts, and the first one says why. */
function mergeAttempts(lines: readonly Ended[]): Ended[] {
    const merged = new Map<string, Ended>();
    for (const [index, line] of lines.entries()) {
        const key = line.key ?? `line ${index}`;
        const first = merged.get(key);
        if (!first) {
            merged.set(key, line);
            continue;
        }
        const isFlaky =
            first.outcome === "flaky" || (first.outcome === "failed" && line.outcome === "passed");
        merged.set(key, {
            ...first,
            outcome: isFlaky ? "flaky" : line.outcome,
            attempts: (first.attempts ?? 1) + 1,
            duration: (first.duration ?? 0) + (line.duration ?? 0),
            attachments: [...(first.attachments ?? []), ...(line.attachments ?? [])],
        });
    }
    return [...merged.values()];
}

function toResult(line: Ended, notes: readonly Note[]): TestCaseResult {
    const { suite, name, id, outcome, duration, attempts = 1, errors = [], reason } = line;
    const attachments = [...new Set([...(line.attachments ?? []), ...notes.flatMap((it) => it.attachments)])];
    const about = { suite, name, id, outcome, duration, attempts, attachments };
    if (outcome === "passed") return about;
    if (outcome === "skipped") return { ...about, message: reason };
    const texts = errors.flatMap(({ message, stack }) => [message, stack]);
    const reports = notes.flatMap(({ report }) => report ?? []);
    // Only when it is sure whose report it is: two tests of a file can have the same name.
    const noted = reports.length === 1 || attempts > 1 ? reports[0] : undefined;
    const bugReport = texts.map(findReport).find(Boolean) ?? line.report ?? noted;
    return { ...about, ...describe(errors, bugReport), bugReport };
}

function describe(
    errors: Ended["errors"],
    report: string | undefined,
): Pick<TestCaseResult, "message" | "details"> {
    const all = (errors ?? []).map(({ message = "", stack = "" }) => {
        const text = clean(message).trim();
        // The stack repeats the message, behind the name of the error.
        const calls = clean(stack).split("\n    at ").slice(1);
        return { message: text, trace: calls.map((call) => `    at ${call}`).join("\n") };
    });
    // The report has everything, and its title says it in one line.
    const title = report?.split("\n")[0]?.replace(/^#+ /, "");
    const message = title ?? (all[0]?.message || "The test failed.");
    if (title) return { message };
    const rest = all.slice(1).map((error) => [error.message, error.trace].filter(Boolean).join("\n"));
    return { message, details: [all[0]?.trace, ...rest].filter(Boolean).join("\n\n") || undefined };
}

/** Reads what the test process noted. A line that a crash cut off is no result. */
function readLines<T>(file: string): T[] {
    const lines = existsSync(file) ? readFileSync(file, "utf8").split("\n") : [];
    return lines.flatMap((line) => {
        try {
            return [JSON.parse(line)];
        } catch {
            return [];
        }
    });
}

interface RunnerCommand {
    /** The arguments of Node.js that start it with our reporter. */
    readonly command: (cwd: string) => string[];
    /** The arguments that pick tests. They may pick too many, which mergeRetry leaves out. */
    readonly select: (places: readonly Place[]) => string[];
}

const RUNNERS: Record<TestRunner, RunnerCommand> = {
    vitest: {
        command: (cwd) => [
            findProgram("vitest", "vitest.mjs", cwd),
            "run",
            `--reporter=${ownFile("esm/reporters/vitest.js")}`,
            "--reporter=default",
        ],
        select: (places) => [...filesOf(places), ...byName("-t", places)],
    },
    jest: {
        command: (cwd) => [
            findProgram("jest", "bin/jest.js", cwd),
            `--reporters=${ownFile("reporters/jest.js")}`,
            "--reporters=default",
        ],
        select: (places) => [...byName("-t", places), "--runTestsByPath", ...filesOf(places)],
    },
    playwright: {
        command: (cwd) => [
            findProgram("@playwright/test", "cli.js", cwd),
            "test",
            `--reporter=${ownFile("reporters/playwright.js")},line`,
        ],
        select: (places) => [
            ...new Set(places.map(({ file, line }) => `${escape(file)}:${line}`)),
            ...new Set(places.flatMap(({ project }) => (project ? [`--project=${project}`] : []))),
        ],
    },
    "node:test": {
        command: () => [
            `--import=${pathToFileURL(ownFile("node.js"))}`,
            "--test",
            `--test-reporter=${pathToFileURL(ownFile("esm/reporters/node.js"))}`,
            "--test-reporter-destination=stdout",
        ],
        select: (places) => [...byName("--test-name-pattern", places), ...filesOf(places)],
    },
};

function filesOf(places: readonly Place[]): string[] {
    return [...new Set(places.map(({ file }) => file))];
}

/** Without an option when it would get too long for a command line. Then all tests of the files run. */
function byName(option: string, places: readonly Place[]): string[] {
    // What is between the names depends on the test runner and its version.
    const names = [...new Set(places.map((place) => place.names.map(escape).join(".*")))].join("|");
    return names.length < 8000 ? [`${option}=(${names})$`] : [];
}

function escape(text: string): string {
    return text.replace(/[$()*+.?[\\\]^{|}]/g, "\\$&");
}

/** The packed files are CommonJS, which has this variable. */
function ownFile(name: string): string {
    return join(__dirname, name);
}

function findProgram(packageName: string, file: string, cwd: string): string {
    try {
        const { resolve: find } = createRequire(join(resolve(cwd), "package.json"));
        return join(dirname(find(`${packageName}/package.json`)), file);
    } catch (error) {
        const where = resolve(cwd);
        throw new Error(`Install ${packageName} in '${where}' to run its tests.`, { cause: error });
    }
}
