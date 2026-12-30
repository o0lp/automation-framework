/** Runs the cases of the spec folder, which every language must pass. */

import assert from "node:assert/strict";
import { mkdtempSync, readFileSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { test } from "node:test";
import * as fetchly from "@o0lp/fetchly";
import { softScope, type TestLog } from "@o0lp/softly";
import { waitUntil } from "@o0lp/waitr";
import { describeEnvironment } from "../src/bug-reports.ts";
import {
    checkBudgets,
    CoverageEvidence,
    coverageToMarkdown,
    coverageToResults,
    recordTests,
    type TestCaseResult,
    TestReport,
    toMarkdown,
} from "../src/index.ts";
import { type Element, toElements } from "../src/report.ts";
import { mergeRetry } from "../src/runner.ts";

const read = (name: string) =>
    JSON.parse(readFileSync(new URL(`../../spec/${name}.json`, import.meta.url), "utf8"));

/** The cases have seconds. */
function toResults(items: any[]): TestCaseResult[] {
    return items.map(({ duration = 0, bug_report: bugReport, ...item }) => ({
        ...item,
        bugReport,
        duration: duration * 1000,
    }));
}

function neutral(text: string): string[] {
    return text
        .replace(/\*\*Reported:\*\* .*/g, "**Reported:** {time}")
        .replace(/(## Environment\n\n)(?:- .*\n?)+/g, "$1{environment}\n")
        .split("\n");
}

for (const item of read("reports"))
    test(`report: ${item.name}`, () => {
        const options = { failOnFlaky: item.fail_on_flaky };
        const report = new TestReport(item.title, toResults(item.results), options);
        assert.equal(report.exitCode, item.exit_code);
        assert.deepEqual(neutral(toMarkdown(report)), item.markdown);
        assert.deepEqual(toElements(report), item.junit satisfies Element);
    });

for (const { budget, measured, outcome, message } of read("budgets"))
    test(`budget: ${message}`, () => {
        const { is_minimum: isMinimum, ...rest } = budget;
        const measurements = measured === null ? {} : { [budget.name]: Number(measured) };
        const [result] = checkBudgets("S", [{ ...rest, isMinimum }], measurements);
        assert.deepEqual([result?.outcome, result?.message], [outcome, message]);
    });

for (const item of read("retries"))
    test(`retry: ${item.name}`, () => {
        const merged = mergeRetry(toResults(item.first), toResults(item.again));
        assert.deepEqual(
            merged.map((it) => [it.name, it.outcome, it.attempts ?? 1, it.message ?? null]),
            item.merged,
        );
    });

for (const [index, { variables, lines }] of read("environments").entries())
    test(`environment ${index + 1}`, () => {
        const found = describeEnvironment(variables);
        assert.deepEqual(found.slice(0, -2), lines);
        assert.deepEqual(
            found.slice(-2).map(([name]) => name),
            ["System", "Runtime"],
        );
    });

test("coverage", (context) => {
    const { tests, wanted, markdown, failures } = read("coverage");
    const folder = mkdtempSync(join(tmpdir(), "coverage-"));
    context.after(() => rmSync(folder, { recursive: true }));
    const results = tests.flatMap(({ id, outcomes, facts }: any) => {
        const evidence = new CoverageEvidence();
        for (const [kind, name] of facts) evidence.add(kind, name);
        evidence.save(id, folder);
        return outcomes.map((outcome: string) => ({ suite: "S", name: "T", id, outcome }));
    });
    const passed = CoverageEvidence.readPassed(folder, results);
    const items = wanted.flatMap(([kind, names]: [string, string[]]) => passed.check(kind, names));
    assert.deepEqual(coverageToMarkdown(items).split("\n"), markdown);
    assert.deepEqual(
        coverageToResults(items).map(({ suite, name, message }) => `${suite}: ${name}: ${message}`),
        failures,
    );
});

test("recording", async () => {
    const { actions, steps, sections } = read("recording");
    const stop = recordTests();
    let log!: TestLog;
    await softScope(async (current) => {
        log = current;
        for (const action of actions) for (let time = action.times ?? 1; time > 0; time--) await act(action);
        stop();
        await act(actions[0]); // Nothing is recorded after the end.
    });
    assert.deepEqual(log.steps, steps);
    const report = log.bugReport();
    const found = report
        .slice(report.indexOf("## Waits that failed"), report.indexOf("## Environment"))
        .replace(/after [\d.]+ m?s/g, "after {time}")
        .replace("RangeError:", "{type}:");
    assert.deepEqual(found.trim().split("\n"), sections);
});

async function act({ send, wait, ends, value = "" }: any): Promise<void> {
    if (send) {
        const { status, json: body } = send.answer;
        const headers = { "Content-Type": "application/json", "Content-Length": String(body.length) };
        const transport = () => ({ status, body, headers });
        await new fetchly.Client("https://shop.test/", { transport }).request(send.method, send.path, {
            headers: send.token ? { Authorization: `Bearer ${send.token}` } : {},
        });
        return;
    }
    const condition = () => {
        if (ends === "stops with an error") throw new RangeError("broken");
        return value;
    };
    const until = () => ends === "succeeds";
    await waitUntil(condition, { timeout: 0, until, description: wait }).catch(() => {});
}
