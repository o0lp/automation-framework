/** What the processes of `runTests` write for each other: a line of JSON for everything that happened. */

/** The environment variable with the folder of the run. */
export const TASK = "SOFTLY_AUTOMATION_TASK";
/** What the reporter in the test runner writes. */
export const RESULTS = "results.jsonl";
/** What the setup in the tests writes, which can be several processes at the same time. */
export const NOTES = "notes.jsonl";

/** Where a test is, to run it again. */
export interface Place {
    readonly file: string;
    /** The names of its groups, and its own. */
    readonly names: readonly string[];
    readonly line?: number | undefined;
    readonly project?: string | undefined;
}

export interface Listed {
    readonly listed: readonly Found[];
}

/** A test that the test runner found. */
export interface Found {
    readonly suite: string;
    readonly name: string;
    readonly id: string;
    readonly place: Place;
}

export interface TestError {
    readonly message?: string | undefined;
    readonly stack?: string | undefined;
}

/** The result of a test, or of one attempt when `key` is the same as before. */
export interface Ended extends Partial<Found> {
    readonly suite: string;
    readonly name: string;
    readonly key?: string | undefined;
    readonly outcome: "passed" | "failed" | "skipped" | "flaky";
    readonly duration?: number | undefined;
    readonly attempts?: number | undefined;
    /** The first one is why the test failed. */
    readonly errors?: readonly TestError[] | undefined;
    /** Why it was skipped. */
    readonly reason?: string | undefined;
    readonly report?: string | undefined;
    readonly attachments?: readonly string[] | undefined;
}

export interface Note {
    readonly id: string;
    readonly report: string | undefined;
    readonly attachments: readonly string[];
}
