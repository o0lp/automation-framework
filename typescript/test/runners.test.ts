/** Runs small suites with each test runner. Some of their tests fail, crash or hang on purpose. */

import assert from "node:assert/strict";
import { existsSync, mkdtempSync, readFileSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { basename, join } from "node:path";
import { after, describe, test } from "node:test";
import {
    CoverageEvidence,
    type RunOptions,
    runTests,
    type TestCaseResult,
    TestReport,
    type TestRunner,
    writeReport,
} from "@o0lp/softly-automation";

const folder = mkdtempSync(join(tmpdir(), "runners-"));
after(() => rmSync(folder, { recursive: true, maxRetries: 5 }));

const suites: Record<TestRunner, { extension: string; args?: string[] }> = {
    vitest: { extension: "vitest.ts", args: ["-c", "test/suites/vitest.config.ts"] },
    jest: { extension: "jest.cjs", args: ["-c", "test/suites/jest.config.cjs"] },
    playwright: { extension: "playwright.ts", args: ["-c", "test/suites"] },
    "node:test": { extension: "node.ts" },
};
const runners = Object.entries(suites) as [TestRunner, (typeof suites)[TestRunner]][];

let count = 0;

function run(runner: TestRunner, suite: string, { args = [], env, ...options }: RunOptions = {}) {
    const { extension, args: config = [] } = suites[runner];
    const report = join(folder, `run-${++count}`);
    return runTests(runner, report, {
        files: [`test/suites/${suite}.${extension}`],
        timeout: 60_000,
        args: [...config, ...args],
        env: {
            GITHUB_ACTIONS: undefined,
            FORCE_COLOR: undefined,
            NO_COLOR: "1",
            OUTPUT: `${report}-output`,
            ...env,
        },
        ...options,
    });
}

const short = (results: TestCaseResult[]) =>
    results.map(({ name, outcome, attempts = 1 }) => `${name}: ${outcome}, ${attempts}`).sort();

describe("test runners", { concurrency: true }, () => {
    for (const [runner, { extension }] of runners)
        describe(runner, { concurrency: true }, () => {
            test("every test has a result", async () => {
                const [times, evidence] = [
                    mkdtempSync(join(folder, "times-")),
                    mkdtempSync(join(folder, "done-")),
                ];
                const env = { FIRST_TIMES: times, SOFTLY_EVIDENCE_DIRECTORY: evidence };
                const results = await run(runner, "cart", { retries: 2, env });
                const projects = runner === "playwright" ? [" (one)", " (two)"] : [""];
                assert.deepEqual(
                    short(results),
                    projects
                        .flatMap((project) => [
                            `fails $1${project}: failed, 3`,
                            `later${project}: skipped, 1`,
                            `passes${project}: passed, 1`,
                            `throws${project}: failed, 3`,
                            `works the second time${project}: flaky, 2`,
                        ])
                        .sort(),
                );
                const find = (name: string) => results.find((it) => it.name === name + projects[0])!;
                const file = `test/suites/cart.${extension}`;
                const failed = find("fails $1");
                const separator = runner === "jest" ? " " : " > ";
                assert.equal(failed.suite, `${file} > cart (new)`);
                assert.equal(failed.id, `${file} > cart (new)${separator}fails $1`);
                assert.match(
                    failed.message!,
                    /cart \(new\).*fails \$1: the order is accepted \(expected 201, but was 500\)/,
                );
                assert.match(failed.bugReport!, /^# .*and 1 more\n/);
                assert.match(
                    failed.bugReport!,
                    /1\. Send `POST https:\/\/shop\.test\/orders`\. The answer is 500/,
                );
                assert.match(failed.bugReport!, /"password":"\*\*\*"/);
                assert.match(failed.bugReport!, /## Command that repeats the last request/);
                const attached = failed.attachments!.find((it) => basename(it).includes("shot"))!;
                assert.equal(readFileSync(attached, "utf8"), "A picture.\n");
                assert.match(find("throws").message!, /no stock/);

                const passed = CoverageEvidence.readPassed(evidence, results);
                assert.deepEqual(passed.names("Pages"), ["/cart", "/flaky"]);

                const report = new TestReport("Shop", results);
                assert.equal(report.exitCode, 1);
                const output = join(folder, `report-${count}`);
                writeReport(report, output);
                const summary = readFileSync(join(output, "summary.md"), "utf8");
                assert(!summary.includes(process.cwd()), summary);
            });

            test("a crash is a failure that a retry can't clear", async () => {
                const results = await run(runner, "wrong", { retries: 1, env: { GO_WRONG: "crash" } });
                const crash = results.find(({ suite }) => suite === runner);
                assert.match(
                    crash?.message ?? "",
                    /^The test process was ended by SIGKILL\.$|exited with code/,
                );
                assert.equal(crash?.outcome, "failed");
                assert(existsSync(crash?.attachments?.[0] ?? ""));
                // node:test and Jest tell what is in a file when it ends.
                if (runner === "vitest" || runner === "playwright") {
                    const wrong = results.filter(({ name }) => name.startsWith("goes wrong"));
                    assert(wrong.length);
                    for (const { outcome, attempts, message } of wrong)
                        assert.deepEqual(
                            [outcome, attempts, message],
                            ["failed", 0, "No result, because the test process stopped early."],
                        );
                }
                assert.equal(new TestReport("", results).exitCode, 1);
            });

            test("a test that ends the process is a failure", async () => {
                const results = await run(runner, "wrong", { env: { GO_WRONG: "exit" } });
                assert.equal(new TestReport("", results).exitCode, 1);
            });

            test("a hanging suite is stopped", async () => {
                const results = await run(runner, "wrong", { timeout: 5000, env: { GO_WRONG: "hang" } });
                const hang = results.find(({ suite }) => suite === runner);
                assert.match(
                    hang?.message ?? "",
                    /^The test process was stopped at its time limit after ([5-9]|1\d)(\.\d)? s/,
                );
            });

            test("a file that can't be loaded fails", async () => {
                const results = await run(runner, "wrong", { env: { GO_WRONG: "load" } });
                assert(results.length && results.every(({ outcome }) => outcome === "failed"));
                assert(JSON.stringify(results).includes("not loaded"), JSON.stringify(results));
            });

            test("an error that no test waits for fails", async () => {
                const results = await run(runner, "wrong", { env: { GO_WRONG: "unhandled" } });
                const report = new TestReport("", results);
                // Jest itself doesn't notice it.
                if (runner !== "jest") {
                    assert.equal(report.exitCode, 1);
                    assert(JSON.stringify(results).includes("nobody waits"), JSON.stringify(results));
                }
            });

            if (runner !== "playwright")
                test("two tests with the same name", async () => {
                    const results = await run(runner, "wrong", { retries: 1, env: { GO_WRONG: "twins" } });
                    const twins = short(results).filter((it) => it.startsWith("twin"));
                    assert.deepEqual(twins, ["twin: failed, 2", "twin: passed, 1"]);
                });

            test("a suite without tests is not a success", async () => {
                const results = await run(runner, "missing");
                assert.equal(new TestReport("", results).exitCode, 1);
            });

            if (runner === "node:test") {
                test("a file without tests is not a success", async () => {
                    const results = await run(runner, "empty");
                    assert.deepEqual(
                        results.map(({ outcome, message }) => [outcome, message]),
                        [["skipped", "The file has no tests."]],
                    );
                    assert.equal(new TestReport("", results).exitCode, 1);
                });

                test("an empty file doesn't prevent a passing test", async () => {
                    const report = join(folder, `run-${++count}`);
                    const results = await runTests(runner, report, {
                        files: ["test/suites/empty.node.ts", "test/suites/passing.node.ts"],
                        timeout: 60_000,
                    });
                    assert.deepEqual(short(results), [
                        "test/suites/empty.node.ts: skipped, 1",
                        "works: passed, 1",
                    ]);
                    assert.equal(new TestReport("", results).exitCode, 0);
                });
            }
        });
});

test("wrong options", async () => {
    await assert.rejects(runTests("mocha" as TestRunner, folder), /There is no test runner 'mocha'/);
    await assert.rejects(runTests("vitest", folder, { retries: -1 }), /can't be negative/);
    await assert.rejects(runTests("vitest", folder, { cwd: tmpdir() }), /Install vitest in '/);
});
