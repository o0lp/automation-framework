/** Notes the results of Playwright for `runTests`. */

import { copyFileSync, existsSync, mkdirSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import type { Reporter, Suite, TestCase, TestError, TestResult } from "@playwright/test/reporter";
import { findReport } from "../bug-reports.ts";
import { type Found, TASK } from "../task.ts";
import { lastPart } from "../text.ts";
import { relativePath, write } from "./write.ts";

function find(test: TestCase): Found {
    const [, project = "", , ...titles] = test.titlePath();
    const file = relativePath(test.location.file);
    const suite = [file, ...titles.slice(0, -1)].join(" > ");
    return {
        suite,
        name: project ? `${test.title} (${project})` : test.title,
        id: [file, ...titles].join(" > "),
        place: { file, names: titles, line: test.location.line, project },
    };
}

/** An attachment is bytes, or a file that Playwright deletes when it starts again. */
function save({ name, path, body }: TestResult["attachments"][number]): string | undefined {
    const folder = process.env[TASK];
    if (!folder || (path ? !existsSync(path) : !body)) return path;
    const files = join(folder, "attachments");
    mkdirSync(files, { recursive: true });
    const file = join(files, `${++saved}-${lastPart(path ?? name).replace(/[^\w.-]/g, "_")}`);
    if (path) copyFileSync(path, file);
    else writeFileSync(file, body ?? "");
    return file;
}

let saved = 0;

export default class implements Reporter {
    onBegin(_: unknown, suite: Suite): void {
        write({ listed: suite.allTests().map(find) });
    }

    onTestEnd(test: TestCase, { status, duration, errors, attachments }: TestResult): void {
        const reports = attachments.filter(({ name }) => name === "bug-report.md");
        write({
            ...find(test),
            key: test.id,
            outcome: status === "skipped" ? status : status === test.expectedStatus ? "passed" : "failed",
            duration,
            errors: errors.map(({ message, value, stack }) => ({ message: message ?? value, stack })),
            reason: test.annotations.find(({ type }) => type === "skip" || type === "fixme")?.description,
            report: findReport(reports[0]?.body?.toString()),
            attachments: attachments.filter((it) => !reports.includes(it)).flatMap((it) => save(it) ?? []),
        });
    }

    onError({ message, value, stack }: TestError): void {
        const errors = [{ message: message ?? value, stack }];
        write({ suite: "playwright", name: "Outside of the tests", outcome: "failed", errors });
    }

    printsToStdio(): boolean {
        return false;
    }
}
