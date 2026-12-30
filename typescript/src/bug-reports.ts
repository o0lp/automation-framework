/** Finds the bug report that a test wrote, or makes one, so that every failure can be pasted as it is. */

import { existsSync } from "node:fs";
import os from "node:os";
import { dirname, join, sep } from "node:path";
import type { TestCaseResult } from "./report.ts";
import { clean, fence, formatSeconds, lastPart } from "./text.ts";

/** The lines that Softly puts around a report. */
export const START = "===== BUG REPORT: copy everything below this line =====";
export const END = "===== END OF BUG REPORT =====";

const MAX_TITLE_LENGTH = 150;

/** Finds a report between its lines. Without the last one, the output was cut, so it is no report. */
export function findReport(text: string | undefined): string | undefined {
    const [, rest] = split(text ?? "", START);
    const [report, end] = split(rest ?? "", END);
    return end === undefined ? undefined : trimLines(report) || undefined;
}

export function reportFor(result: TestCaseResult): string {
    if (result.bugReport?.trim()) return trimLines(result.bugReport);
    const { suite, name, id, attachments = [] } = result;
    const message = trimLines(clean(result.message ?? ""));
    const details = shortenPaths(
        clean(result.details ?? "")
            .replaceAll("\r\n", "\n")
            .trimEnd(),
        findRoot(process.cwd()),
    );
    let title = `${shortName(suite)}: ${clean(name)}: ${message.split("\n")[0] || "failed without a message"}`;
    title = oneLine(title);
    if (title.length > MAX_TITLE_LENGTH) title = `${title.slice(0, MAX_TITLE_LENGTH).trimEnd()}...`;
    const about = [
        `- **Test:** ${code(id ?? `${suite}: ${name}`)}`,
        `- **Reported:** ${new Date().toISOString().slice(0, 19).replace("T", " ")} UTC`,
    ];
    if (result.outcome === "flaky")
        about.push("- **Flaky:** the test failed, and passed when it was run again");
    const body = [message, details].filter(Boolean).join("\n\n");
    const marks = fence(body);
    const parts = [
        `# ${title}`,
        about.join("\n"),
        "## Steps to reproduce",
        `1. Run ${code(id ?? name)}. It took ${formatSeconds(result.duration ?? 0)}.`,
        "## Expected result",
        "It passes.",
        "## Actual result",
        body ? `${marks}text\n${body}\n${marks}` : "It failed without a message.",
        "## Environment",
        describeEnvironment(process.env)
            .map(([key, value]) => `- **${key}:** ${value}`)
            .join("\n"),
    ];
    if (attachments.length)
        parts.push(
            "## Files attached to the test result",
            attachments.map((file) => `- ${code(lastPart(file))}`).join("\n"),
        );
    return parts.join("\n\n");
}

/** Where the run took place, from the variables that each CI system documents. */
export function describeEnvironment(variables: NodeJS.ProcessEnv): [string, string][] {
    const first = (...names: string[]) => names.map((name) => variables[name]?.trim()).find(Boolean);
    const join = (...parts: (string | undefined)[]) =>
        parts.includes(undefined) ? undefined : parts.join("");
    const lines: [string, string | undefined][] = [
        ["Repository", first("GITHUB_REPOSITORY", "BUILD_REPOSITORY_NAME", "CI_PROJECT_PATH")],
        [
            "Branch",
            first(
                "GITHUB_HEAD_REF",
                "GITHUB_REF_NAME",
                "BUILD_SOURCEBRANCHNAME",
                "CI_COMMIT_REF_NAME",
                "BRANCH_NAME",
            ),
        ],
        ["Commit", first("GITHUB_SHA", "BUILD_SOURCEVERSION", "CI_COMMIT_SHA", "GIT_COMMIT")],
        [
            "Build",
            join(
                first("GITHUB_SERVER_URL"),
                "/",
                first("GITHUB_REPOSITORY"),
                "/actions/runs/",
                first("GITHUB_RUN_ID"),
            ) ??
                join(
                    first("SYSTEM_COLLECTIONURI"),
                    first("SYSTEM_TEAMPROJECT")?.replaceAll(" ", "%20"),
                    "/_build/results?buildId=",
                    first("BUILD_BUILDID"),
                ) ??
                first("CI_JOB_URL", "BUILD_URL"),
        ],
        ["System", `${os.type()} ${os.release()}, ${os.machine()}`],
        ["Runtime", `Node.js ${process.versions.node}`],
    ];
    return lines.filter((line): line is [string, string] => Boolean(line[1]));
}

/** A full path says nothing to somebody else, and can hold the name of a person. */
export function shortenPaths(text: string, root: string | undefined): string {
    return root ? text.replaceAll(root, "") : text;
}

const roots = new Map<string, string | undefined>();

/** The folder of the repository, with the separator at its end. In a worktree, .git is a file. */
export function findRoot(folder: string): string | undefined {
    if (!roots.has(folder)) {
        let parent = folder;
        while (!existsSync(join(parent, ".git")) && parent !== dirname(parent)) parent = dirname(parent);
        const found = existsSync(join(parent, ".git"));
        roots.set(folder, found ? (parent.endsWith(sep) ? parent : parent + sep) : undefined);
    }
    return roots.get(folder);
}

const TEST_FILE = /(\.(test|spec))?\.[cm]?[jt]sx?$/;

/** Keeps the last part of "Shop.CartTests", and "cart > totals" of "tests/cart.test.ts > totals". */
function shortName(suite: string): string {
    const [file = "", ...groups] = suite.split(" > ");
    if (groups.length || TEST_FILE.test(file))
        return [lastPart(file).replace(TEST_FILE, ""), ...groups].join(" > ");
    return suite.includes(" ") ? suite : suite.slice(suite.lastIndexOf(".") + 1);
}

function split(text: string, mark: string): [string, string | undefined] {
    const start = text.indexOf(mark);
    return start < 0 ? [text, undefined] : [text.slice(0, start), text.slice(start + mark.length)];
}

function trimLines(text: string): string {
    return text.replace(/\r\n?/g, "\n").trim();
}

function oneLine(text: string): string {
    return text.split(/[\r\n]+/).join(" ");
}

function code(value: string): string {
    return `\`${oneLine(clean(value)).replaceAll("`", "'")}\``;
}
