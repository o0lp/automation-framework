/** Notes the results of Jest for `runTests`. */

import { write, relativePath } from "./write.ts";

/** What is used of the results of Jest, which has no types without another package. */
interface FileResult {
    readonly testFilePath: string;
    readonly failureMessage?: string | null;
    readonly testExecError?: { message?: string; stack?: string } | null;
    readonly testResults: readonly {
        readonly ancestorTitles: readonly string[];
        readonly title: string;
        readonly fullName: string;
        readonly status: "passed" | "failed" | "skipped" | "pending" | "todo" | "disabled" | "focused";
        readonly duration?: number | null;
        readonly failureMessages: readonly string[];
        readonly invocations?: number;
        readonly retryReasons?: readonly string[];
    }[];
}

/** Jest gives an error as one text: its name, its message and its calls. */
function toError(text: string): { message: string; stack: string } {
    return { message: text.split("\n    at ")[0] ?? text, stack: text };
}

export default class {
    onTestFileResult(
        _: unknown,
        { testFilePath, failureMessage, testExecError, testResults }: FileResult,
    ): void {
        const file = relativePath(testFilePath);
        for (const test of testResults) {
            const {
                title: name,
                fullName,
                status,
                failureMessages,
                retryReasons = [],
                invocations = 1,
            } = test;
            const hasPassed = status === "passed";
            write({
                suite: [file, ...test.ancestorTitles].join(" > "),
                name,
                id: `${file} > ${fullName}`,
                place: { file, names: [...test.ancestorTitles, name] },
                outcome: hasPassed
                    ? invocations > 1
                        ? "flaky"
                        : "passed"
                    : status === "failed"
                      ? status
                      : "skipped",
                duration: test.duration ?? 0,
                attempts: invocations,
                errors: [...retryReasons, ...failureMessages].map(toError),
            });
        }
        if (testExecError || (failureMessage && !testResults.some(({ status }) => status === "failed")))
            write({
                suite: file,
                name: "Outside of the tests",
                outcome: "failed",
                errors: [failureMessage ? toError(failureMessage) : (testExecError ?? {})],
            });
    }
}
