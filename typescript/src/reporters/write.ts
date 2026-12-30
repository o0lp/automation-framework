import { appendFileSync } from "node:fs";
import { join, relative } from "node:path";
import { type Ended, type Listed, RESULTS, TASK } from "../task.ts";

/** Writes at once, so that a crash loses nothing. */
export function write(line: Ended | Listed): void {
    const folder = process.env[TASK];
    if (folder) appendFileSync(join(folder, RESULTS), `${JSON.stringify(line)}\n`);
}

/** As the setups of Softly write it, so that a result finds its report. */
export function relativePath(file: string): string {
    return relative(process.cwd(), file).replaceAll("\\", "/");
}
