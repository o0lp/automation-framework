import assert from "node:assert/strict";
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { after, describe, test } from "node:test";
import { setTimeout as delay } from "node:timers/promises";
import { Client } from "@o0lp/fetchly";
import { configure, softScope } from "@o0lp/softly";
import { END, findReport, findRoot, reportFor, shortenPaths, START } from "../src/bug-reports.ts";
import {
    attach,
    checkBudgets,
    CoverageEvidence,
    evidence,
    type ProgramOptions,
    recording,
    recordTests,
    runProgram,
    TestReport,
    toJUnit,
    writeReport,
} from "../src/index.ts";

const folder = mkdtempSync(join(tmpdir(), "automation-"));
after(() => rmSync(folder, { recursive: true, maxRetries: 5 }));

const node = (code: string, options?: ProgramOptions) => runProgram([process.execPath, "-e", code], options);

describe("programs", { concurrency: true }, () => {
    test("a program that works", async () => {
        const env = { WORD: "né", HOME: undefined };
        const code = "console.log(process.env.WORD, process.env.HOME); console.error('b')";
        const run = await node(code, { env });
        assert.deepEqual([run.output, run.error, run.exitCode], ["né undefined\n", "b\n", 0]);
        assert(run.succeeded && run.duration > 0);
        assert.equal(run.toTestResult("Game", "Self-test").outcome, "passed");
    });

    test("a program that fails", async () => {
        const run = await node("console.log('x'.repeat(5000)); process.exit(3)");
        const { outcome, message, details } = run.toTestResult("Game", "Self-test");
        assert.deepEqual([outcome, message], ["failed", "The program exited with code 3."]);
        assert.equal(details?.length, 4003);
    });

    test("a program that crashes", { skip: process.platform === "win32" }, async () => {
        const run = await node("process.kill(process.pid, 'SIGSEGV')");
        assert.deepEqual([run.exitCode, run.signal, run.succeeded], [null, "SIGSEGV", false]);
        assert.equal(run.toTestResult("A", "B").message, "The program was ended by SIGSEGV.");
    });

    test("a program that hangs is stopped with what it started", async () => {
        const file = join(folder, "alive");
        const child = `setInterval(() => require('fs').writeFileSync(${JSON.stringify(file)}, ''), 50)`;
        const code = `require('child_process').spawn(process.execPath, ['-e', ${JSON.stringify(child)}], { stdio: 'inherit' }); console.log('started'); for (;;);`;
        const run = await node(code, { timeout: 1000 });
        assert.deepEqual([run.exitCode, run.timedOut, run.output], [null, true, "started\n"]);
        assert.match(run.toTestResult("A", "B").message!, /was stopped at its time limit after [\d.]+ s\.$/);
        rmSync(file, { force: true });
        await delay(300);
        assert(!existsSync(file));
    });

    test("a program that leaves a process behind doesn't block", async () => {
        const code =
            "require('child_process').spawn(process.execPath, ['-e', 'setTimeout(() => {}, 8000)'], { stdio: 'inherit', detached: true }).unref()";
        const start = performance.now();
        const run = await node(code);
        assert(run.succeeded);
        assert(performance.now() - start < 6000);
    });

    test("only the end of much output is kept", async () => {
        const run = await node("console.log('a'.repeat(100000) + 'end')", { maxOutputCharacters: 5 });
        assert.equal(run.output, "aend\n");
    });

    test("another encoding", async () => {
        const run = await node("process.stdout.write(Buffer.from([0xe9]))", { encoding: "windows-1252" });
        assert.equal(run.output, "é");
    });

    test("a result file", async () => {
        const options = { cwd: folder, resultFile: "numbers/result.json" };
        const write = (text: string) =>
            node(`require('fs').writeFileSync('numbers/result.json', ${JSON.stringify(text)})`, options);
        assert.deepEqual((await write('\uFEFF{"Memory":5}')).readResultFile(), { Memory: 5 });
        // The file of the run before is gone.
        const run = await node("process.exit(2)", options);
        assert.throws(() => run.readResultFile(), /did not write its result file .*exited with code 2/);
        const damaged = await write("{");
        assert.throws(() => damaged.readResultFile(), /is not valid \(exited with code 0\)/);
        const other = await node("");
        assert.throws(() => other.readResultFile(), /Pass resultFile/);
    });

    test("a program that can't start, and wrong options", async () => {
        await assert.rejects(runProgram([join(folder, "missing")]), /ENOENT/);
        await assert.rejects(runProgram([]), /Give the program/);
        await assert.rejects(node("", { timeout: 0 }), /has to be more than 0/);
        await assert.rejects(node("", { maxOutputCharacters: 0 }), /at least one/);
        await assert.rejects(node("", { encoding: "nothing" }), RangeError);
    });

    test("Ctrl+C also stops the program", { skip: process.platform === "win32" }, async () => {
        const file = join(folder, "interrupted");
        const inner = `setInterval(() => require('fs').writeFileSync(${JSON.stringify(file)}, ''), 50)`;
        const url = new URL("../src/index.ts", import.meta.url);
        const code =
            `import { runProgram } from ${JSON.stringify(url)};` +
            `setTimeout(() => process.kill(process.pid, 'SIGINT'), 1000);` +
            `await runProgram([process.execPath, '-e', ${JSON.stringify(inner)}]);`;
        const run = await runProgram([process.execPath, "--input-type=module", "-e", code]);
        assert.equal(run.signal, "SIGINT");
        assert(existsSync(file));
        rmSync(file);
        await delay(300);
        assert(!existsSync(file));
    });
});

test("a budget needs a number", () => {
    const results = checkBudgets("S", [{ name: "toString", limit: 1 }], {});
    assert.equal(results[0]?.message, "Not measured. The budget is at most 1.");
    const text = checkBudgets("S", [{ name: "A", limit: 5 }], { A: "1" as unknown as number });
    assert.deepEqual(
        [text[0]?.outcome, text[0]?.message?.slice(0, 26)],
        ["failed", "Not measured as a number. "],
    );
});

test("the files of a report", () => {
    const picture = join(folder, "a b.png");
    writeFileSync(picture, "picture");
    const output = join(folder, "report");
    const result = { suite: 'S & "T"', name: "<A>\n", duration: 1500, message: "a\tb\r\nc" } as const;
    const attachments = [picture, join(folder, "gone.png")];
    writeReport(
        new TestReport("R", [{ ...result, outcome: "failed", details: "a\r\n]]>", attachments }]),
        output,
    );
    assert.equal(readFileSync(join(output, "attachments/001-a b.png"), "utf8"), "picture");
    assert.match(readFileSync(join(output, "summary.md"), "utf8"), /\(attachments\/001-a%20b\.png\)/);
    assert.equal(
        readFileSync(join(output, "junit.xml"), "utf8"),
        '<?xml version="1.0" encoding="utf-8"?>\n' +
            '<testsuites name="R" tests="1" failures="1" skipped="0" time="1.5">' +
            '<testsuite name="S &amp; &quot;T&quot;" tests="1" failures="1" skipped="0" time="1.5">' +
            '<testcase classname="S &amp; &quot;T&quot;" name="&lt;A&gt;&#10;" time="1.5">' +
            '<failure message="a&#9;b&#13;&#10;c">a&#13;\n]]&gt;</failure>' +
            "<system-out>[[ATTACHMENT|attachments/001-a b.png]]\n[[ATTACHMENT|missing: gone.png]]</system-out>" +
            "</testcase></testsuite></testsuites>\n",
    );
    assert(toJUnit(new TestReport("R", [])).includes('time="0" />'));
});

test("half a report is no report", () => {
    assert.equal(findReport(`a ${START}\r\n# T\r\n${END} b`), "# T");
    assert.equal(findReport(`${START} # T`), undefined);
    assert.equal(findReport(`${START}\n${END}`), undefined);
    assert.equal(findReport(undefined), undefined);
});

test("paths start in the repository", () => {
    const root = join(folder, "repository");
    mkdirSync(join(root, "tests"), { recursive: true });
    writeFileSync(join(root, ".git"), "");
    const found = findRoot(join(root, "tests"));
    assert.equal(shortenPaths(`at ${join(root, "tests", "a.ts")}:3`, found), `at ${join("tests", "a.ts")}:3`);
    assert.equal(shortenPaths("at /a", undefined), "at /a");
});

test("the title of a report has the last part of the suite", () => {
    const title = (suite: string) => reportFor({ suite, name: "A", outcome: "failed" }).split("\n")[0];
    assert.equal(title("tests/cart.test.ts > totals"), "# cart > totals: A: failed without a message");
    assert.equal(title("tests/cart.spec.mjs"), "# cart: A: failed without a message");
    assert.equal(title("Load test"), "# Load test: A: failed without a message");
});

test("evidence", () => {
    const own = new CoverageEvidence();
    assert.throws(() => own.add(" ", "a"), TypeError);
    own.add("Pages", "/b");
    own.add("Pages", "/a");
    assert.deepEqual(
        [own.names("Pages"), own.has("Pages", "/a"), own.has("API", "/a")],
        [["/a", "/b"], true, false],
    );
    own.save("test"); // Without a folder, nothing happens.
    const saved = join(folder, "evidence");
    writeFileSync(join(folder, "kept.txt"), "");
    own.save("test", saved);
    const passed = [{ suite: "S", name: "A", id: "test", outcome: "passed" }] as const;
    assert.deepEqual(CoverageEvidence.readPassed(saved, passed).names("Pages"), ["/a", "/b"]);
    assert.deepEqual(CoverageEvidence.readPassed(join(folder, "none"), passed).names("Pages"), []);
    writeFileSync(join(saved, "x.evidence.json"), "[]");
    assert.throws(() => CoverageEvidence.readPassed(saved, passed), /x\.evidence\.json' is not valid/);
    CoverageEvidence.clear(saved);
    assert.deepEqual(CoverageEvidence.readPassed(saved, passed).names("Pages"), []);
});

test("evidence and files need a test", () => {
    assert.throws(() => evidence.add("Pages", "/"), /No test is running/);
    assert.throws(() => attach("a.png"), /No test is running/);
});

test("recording can be switched off", async () => {
    const shop = new Client("https://shop.test/", { transport: () => ({ status: 200 }) });
    const stop = recordTests();
    const steps = () =>
        softScope(async (log) => {
            await shop.get("a");
            return log.steps.length;
        });
    assert.equal(await steps(), 1);
    recording.enabled = false;
    assert.equal(await steps(), 0);
    recording.enabled = undefined;
    const before = configure({ bugReports: false });
    assert.equal(await steps(), 0);
    configure({ bugReports: before.bugReports });
    stop();
    assert.equal(await steps(), 0);
});
