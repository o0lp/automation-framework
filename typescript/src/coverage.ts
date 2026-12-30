/** What the tests really did, compared with everything that should be tested. */

import { createHash } from "node:crypto";
import { existsSync, mkdirSync, readdirSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import type { TestCaseResult } from "./report.ts";
import { cell, groupBy } from "./text.ts";

/** The environment variable that tells the tests where to save their evidence. */
export const EVIDENCE_DIRECTORY = "SOFTLY_EVIDENCE_DIRECTORY";

const EXTENSION = ".evidence.json";

/** One thing that should be tested, and whether a passing test did. */
export interface CoverageItem {
    /** Such as `Pages`. */
    readonly kind: string;
    /** Such as `/checkout`. */
    readonly name: string;
    readonly isCovered: boolean;
}

/**
 * What a test did, such as the pages it opened.
 *
 * In a test, `evidence` has one for each test and saves it at the end. The program that ran the tests then compares
 * what the passing tests did with everything that should be tested.
 */
export class CoverageEvidence {
    readonly #facts = new Map<string, Set<string>>();

    /** Notes one thing that the test did. Noting it again changes nothing. */
    add(kind: string, name: string): void {
        if (!kind.trim() || !name.trim()) throw new TypeError("Give the kind of thing and its name.");
        const names = this.#facts.get(kind) ?? new Set();
        this.#facts.set(kind, names.add(name));
    }

    has(kind: string, name: string): boolean {
        return this.#facts.get(kind)?.has(name) ?? false;
    }

    /** Everything of one kind that was noted, in alphabetical order. */
    names(kind: string): string[] {
        return [...(this.#facts.get(kind) ?? [])].sort();
    }

    /** Compares the things of one kind that should be tested with what was noted. */
    check(kind: string, names: Iterable<string>): CoverageItem[] {
        return Array.from(new Set(names), (name) => ({ kind, name, isCovered: this.has(kind, name) }));
    }

    /**
     * Saves what was noted, for a test runner of your own. Without a directory, nothing is saved.
     *
     * Call it when a test ends, also when it failed: `readPassed` leaves it out then. When a test runs again, its
     * new file replaces the old one.
     */
    save(testId: string, directory = process.env[EVIDENCE_DIRECTORY]?.trim()): void {
        if (!directory) return;
        mkdirSync(directory, { recursive: true });
        // The name of a test can be too long for a file name, or hold characters that a file name can't.
        const file = createHash("sha256").update(testId).digest("hex").slice(0, 32) + EXTENSION;
        const facts = Object.fromEntries([...this.#facts.keys()].map((kind) => [kind, this.names(kind)]));
        writeFileSync(join(directory, file), JSON.stringify({ Test: testId, Facts: facts }));
    }

    /** Creates the folder and removes evidence of earlier runs from it. Other files in it are kept. */
    static clear(directory: string): void {
        mkdirSync(directory, { recursive: true });
        for (const file of listEvidence(directory)) rmSync(file);
    }

    /** Adds up the evidence of the tests that passed. A test without a result proves nothing. */
    static readPassed(directory: string, results: Iterable<TestCaseResult>): CoverageEvidence {
        const cases = groupBy(results, ({ id }) => id ?? "");
        const evidence = new CoverageEvidence();
        for (const file of listEvidence(directory)) {
            const { test, facts } = readEvidence(file);
            const same = (test && cases.get(test)) || [];
            const hasPassed = same.every(({ outcome }) => outcome === "passed" || outcome === "flaky");
            if (same.length && hasPassed) for (const [kind, name] of facts) evidence.add(kind, name);
        }
        return evidence;
    }
}

function listEvidence(directory: string): string[] {
    if (!existsSync(directory)) return [];
    const files = readdirSync(directory).filter((file) => file.endsWith(EXTENSION));
    return files.sort().map((file) => join(directory, file));
}

function readEvidence(file: string): { test: string; facts: [string, string][] } {
    try {
        const saved = JSON.parse(readFileSync(file, "utf8"));
        const facts = Object.entries(saved.Facts as Record<string, string[]>);
        if (typeof saved.Test !== "string") throw new TypeError("It has no test.");
        return {
            test: saved.Test,
            facts: facts.flatMap(([kind, names]) => names.map((name): [string, string] => [kind, name])),
        };
    } catch (error) {
        throw new Error(`The evidence file '${file}' is not valid.`, { cause: error });
    }
}

/** Turns what is not covered into failures, so that a gap shows in the report and in the exit code. */
export function coverageToResults(items: Iterable<CoverageItem>): TestCaseResult[] {
    return [...items]
        .filter(({ isCovered }) => !isCovered)
        .map(({ kind, name }) => ({
            suite: "Coverage",
            name: `${kind}: ${name}`,
            outcome: "failed",
            message: "No passing test covers this.",
        }));
}

/** Formats the items as a table with a line for each kind, and below it what is not covered. */
export function coverageToMarkdown(items: Iterable<CoverageItem>): string {
    const kinds = groupBy(items, ({ kind }) => kind);
    let text = "## Coverage\n\n| | Covered | Of | |\n|---|---:|---:|---:|\n";
    for (const [kind, all] of kinds) {
        const covered = all.filter(({ isCovered }) => isCovered).length;
        // Rounded down, so that 99.9% never looks like 100%.
        const share = Math.floor((1000 * covered) / all.length) / 10;
        text += `| ${cell(kind)} | ${covered} | ${all.length} | ${share}% |\n`;
    }
    for (const [kind, all] of kinds) {
        const missing = all.filter(({ isCovered }) => !isCovered).map(({ name }) => `- ${cell(name)}\n`);
        if (missing.length) text += `\n### ${cell(kind)} without a passing test\n\n${missing.join("")}`;
    }
    return text;
}
