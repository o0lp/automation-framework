/** Notes the results of node:test for `runTests`, and shows them in a short form. */

import type { TestEvent } from "node:test/reporters";
import type { Found } from "../task.ts";
import { relativePath, write } from "./write.ts";

const MAX_OUTPUT = 4000;

export default async function* (events: AsyncIterable<TestEvent>): AsyncGenerator<string> {
    /** The names of the groups and tests around the current one. */
    const names: string[] = [];
    /** What each file wrote to its error output, which is the only place for why it can't be loaded. */
    const outputs = new Map<string, string>();
    for await (const { type, data } of events) {
        if (type === "test:stdout" || type === "test:stderr") yield data.message;
        if (type === "test:stderr") {
            const file = relativePath(data.file);
            const output = (outputs.get(file) ?? "") + data.message;
            outputs.set(file, output.slice(-MAX_OUTPUT));
        }
        if (type === "test:start") names.splice(data.nesting, Infinity, data.name);
        if (type !== "test:pass" && type !== "test:fail") continue;
        const titles = [...names.slice(0, data.nesting), data.name];
        const error = type === "test:fail" ? (data.details.error as NodeTestError) : undefined;
        const isGroup = data.details.type === "suite";
        // The error of a group is only its own when it isn't about the tests in it.
        if (error?.failureType === "subtestsFailed" && isGroup) continue;
        if (isGroup && !error) continue;
        const file = relativePath(data.file ?? "");
        // A file that couldn't be loaded, or one without tests, is a test with the name of the file.
        const isFile = !data.nesting && relativePath(data.name) === file;
        const suite = [file, ...titles.slice(0, -1)].join(" > ");
        const { name } = data;
        const found: Found = {
            suite,
            name,
            id: isFile ? file : [file, ...titles].join(" > "),
            place: { file, names: titles },
        };
        const isEmptyFile = isFile && !error && data.skip === undefined && data.todo === undefined;
        const isSkipped = data.skip !== undefined || data.todo !== undefined || isEmptyFile;
        const outcome = isSkipped ? "skipped" : error ? "failed" : "passed";
        const reason =
            [data.skip, data.todo].find((it) => typeof it === "string") ??
            (isEmptyFile ? "The file has no tests." : undefined);
        // The test runner packs the error of a test into one of its own.
        const cause = error?.cause instanceof Error ? error.cause : error;
        const errors = cause ? [{ message: cause.message, stack: cause.stack }] : [];
        const output = isFile && error && outputs.get(file)?.trim();
        if (output) errors.push({ message: output, stack: undefined });
        write({
            ...(isGroup || isFile ? { suite, name } : found),
            outcome,
            reason,
            errors,
            duration: data.details.duration_ms,
        });
        yield `${outcome}: ${found.id}\n`;
    }
}

type NodeTestError = Error & { failureType?: string };
