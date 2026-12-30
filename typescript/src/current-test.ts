/** What the running test has besides its checks: files, and evidence of what it did. */

import { appendFileSync } from "node:fs";
import { join, resolve } from "node:path";
import { currentLog, onTestEnd, type TestLog } from "@o0lp/softly";
import { CoverageEvidence } from "./coverage.ts";
import { findReport } from "./bug-reports.ts";
import { recordTests } from "./recorder.ts";
import { NOTES, type Note, TASK } from "./task.ts";

interface Extras {
    readonly evidence: CoverageEvidence;
    readonly attachments: Set<string>;
}

const extras = new WeakMap<TestLog, Extras>();

function current(what: string): Extras {
    const log = currentLog();
    if (!log)
        throw new Error(
            `Use ${what} in a test, with the setup of Softly.Automation for your test runner. No test is running.`,
        );
    const found = extras.get(log) ?? { evidence: new CoverageEvidence(), attachments: new Set() };
    extras.set(log, found);
    return found;
}

/** Notes what this test did, for example `evidence.add("Pages", "/cart")`. It is saved at the end of the test. */
export const evidence = {
    add(kind: string, name: string): void {
        current("evidence").evidence.add(kind, name);
    },
};

/** Adds a file to the result of this test, such as a screenshot: `attach("cart.png")`. */
export function attach(file: string): void {
    current("attach").attachments.add(resolve(file));
}

export function attachmentsOf(log: TestLog | undefined): string[] {
    return [...((log && extras.get(log)?.attachments) ?? [])];
}

let isSetUp = false;

/**
 * What the setup of every test runner does.
 *
 * `runTests` gets reports and files from a line for each test, except from Playwright, which has them in its results.
 */
export function setUp({ writesNotes = true } = {}): void {
    if (isSetUp) return;
    isSetUp = true;
    recordTests();
    onTestEnd(({ name, log, report }) => {
        extras.get(log)?.evidence.save(name);
        const folder = writesNotes && process.env[TASK];
        const note: Note = { id: name, report: findReport(report), attachments: attachmentsOf(log) };
        if (folder && (note.report || note.attachments.length))
            appendFileSync(join(folder, NOTES), `${JSON.stringify(note)}\n`);
    });
}
