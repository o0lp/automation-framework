/** Starts programs, waits for them with a time limit, and keeps what they write. */

import { type ChildProcess, spawn, spawnSync } from "node:child_process";
import { existsSync, mkdirSync, readFileSync, rmSync } from "node:fs";
import { dirname, resolve } from "node:path";
import type { Readable } from "node:stream";
import { setTimeout as delay } from "node:timers/promises";
import type { TestCaseResult } from "./report.ts";
import { formatNumber } from "./text.ts";

const OUTPUT_GRACE = 2000;
const MAX_TIMER = 2 ** 31 - 1;

export interface ProgramOptions {
    /** In milliseconds. The default is five minutes. */
    readonly timeout?: number | undefined;
    readonly cwd?: string | undefined;
    /** Adds variables, and removes one whose value is undefined. */
    readonly env?: Readonly<Record<string, string | undefined>> | undefined;
    /**
     * A JSON file that the program writes, relative to `cwd`.
     *
     * It is deleted first, so that the file of an earlier run is never read as the result of this one.
     */
    readonly resultFile?: string | undefined;
    /** The encoding of the output, such as `windows-1252`. The default is `utf-8`. */
    readonly encoding?: string | undefined;
    /** When a program writes more than this, the end is kept. The default is a million. */
    readonly maxOutputCharacters?: number | undefined;
}

export interface ProgramDetails {
    readonly exitCode: number | null;
    readonly signal: NodeJS.Signals | null;
    readonly timedOut: boolean;
    readonly output: string;
    readonly error: string;
    readonly duration: number;
    readonly resultFile?: string | undefined;
}

/** What happened when a program ran. */
export class ProgramResult implements ProgramDetails {
    /** Null when a signal ended the program, or when it was stopped at its time limit. */
    declare readonly exitCode: number | null;
    /** The signal that ended the program, such as `SIGSEGV`. */
    declare readonly signal: NodeJS.Signals | null;
    declare readonly timedOut: boolean;
    declare readonly output: string;
    declare readonly error: string;
    /** In milliseconds. */
    declare readonly duration: number;
    declare readonly resultFile: string | undefined;

    constructor(details: ProgramDetails) {
        Object.assign(this, details);
    }

    /** Whether the program finished in time with exit code 0. */
    get succeeded(): boolean {
        return this.exitCode === 0;
    }

    /** Reads the JSON file that the program wrote. A missing or damaged file is an error. */
    readResultFile<T = any>(): T {
        const file = this.resultFile;
        if (!file) throw new TypeError("Pass resultFile to runProgram to read a result file.");
        if (!existsSync(file))
            throw new Error(`The program did not write its result file '${file}' (${this.describe()}).`);
        try {
            return JSON.parse(readFileSync(file, "utf8").replace(/^\uFEFF/, ""));
        } catch (error) {
            const message = `The result file '${file}' is not valid (${this.describe()}): ${error}`;
            throw new Error(message, { cause: error });
        }
    }

    /** Turns the run into a result, which passes only when the program finished in time with code 0. */
    toTestResult(suite: string, name: string): TestCaseResult {
        const { duration } = this;
        if (this.succeeded) return { suite, name, outcome: "passed", duration };
        const message = `The program ${this.describe()}.`;
        return { suite, name, outcome: "failed", duration, message, details: this.outputTail() };
    }

    /** @internal */
    describe(): string {
        if (this.timedOut)
            return `was stopped at its time limit after ${formatNumber(this.duration / 1000, 1)} s`;
        return this.signal ? `was ended by ${this.signal}` : `exited with code ${this.exitCode}`;
    }

    /** @internal */
    outputTail(): string {
        const text = [this.output.trim(), this.error.trim()].filter(Boolean).join("\n");
        return text.length <= 4000 ? text : `...${text.slice(-4000)}`;
    }
}

/**
 * Runs a program until it exits or reaches its time limit.
 *
 * A failed or stopped program is a result, not an error. Only a program that can't be started is one. At the time
 * limit, the program and the processes it started are stopped, and no other copy of it.
 */
export async function runProgram(
    command: readonly string[],
    options: ProgramOptions = {},
): Promise<ProgramResult> {
    const { timeout = 300_000, cwd, env, encoding = "utf-8", maxOutputCharacters = 1_000_000 } = options;
    const [program, ...args] = command;
    if (!program) throw new TypeError("Give the program to run.");
    if (!(timeout > 0)) throw new RangeError(`The timeout has to be more than 0, not ${timeout}.`);
    if (!(maxOutputCharacters >= 1)) throw new RangeError("Keep at least one character of the output.");
    const tails = [new Tail(encoding, maxOutputCharacters), new Tail(encoding, maxOutputCharacters)] as const;
    const resultFile = options.resultFile && resolve(cwd ?? ".", options.resultFile);
    if (resultFile) {
        mkdirSync(dirname(resultFile), { recursive: true });
        rmSync(resultFile, { force: true });
    }
    const start = performance.now();
    const child = spawn(program, args, {
        cwd,
        env: { ...process.env, ...env },
        stdio: ["ignore", "pipe", "pipe"],
        windowsHide: true,
        // A group of its own, so that everything it starts can be stopped with it.
        detached: process.platform !== "win32",
    });
    tails[0].read(child.stdout);
    tails[1].read(child.stderr);
    const closed = new Promise<void>((done) => child.once("close", () => done()));
    let timedOut = false;
    const timer = setTimeout(
        () => {
            timedOut = true;
            stop(child);
        },
        Math.min(timeout, MAX_TIMER),
    );
    const release = stopWithThisProcess(child);
    try {
        const [exitCode, signal] = await new Promise<[number | null, NodeJS.Signals | null]>((done, fail) => {
            child.once("error", fail);
            child.once("exit", (...end) => done(end));
        });
        const duration = performance.now() - start;
        // A process that the program left behind can hold the output open for ever, so don't wait for its end.
        const waiting = new AbortController();
        await Promise.race([closed, delay(OUTPUT_GRACE, undefined, waiting).catch(() => {})]);
        waiting.abort();
        child.stdout.destroy();
        child.stderr.destroy();
        const [output, error] = [tails[0].end(), tails[1].end()];
        const end = timedOut ? { exitCode: null, signal: null } : { exitCode, signal };
        return new ProgramResult({ ...end, timedOut, output, error, duration, resultFile });
    } finally {
        clearTimeout(timer);
        release();
    }
}

function stop(child: ChildProcess): void {
    if (child.pid === undefined) return;
    if (process.platform === "win32") {
        spawnSync("taskkill", ["/T", "/F", "/PID", String(child.pid)], { windowsHide: true });
        child.kill("SIGKILL"); // Does nothing when it has ended.
        return;
    }
    try {
        process.kill(-child.pid, "SIGKILL");
    } catch {
        // It ended on its own in the meantime.
    }
}

/** A program with a group of its own doesn't get the Ctrl+C of the terminal, so pass it on. */
function stopWithThisProcess(child: ChildProcess): () => void {
    const signals = ["SIGINT", "SIGTERM"] as const;
    const onExit = () => stop(child);
    const onSignal = (signal: NodeJS.Signals) => {
        stop(child);
        release();
        // When nobody else handles the signal, it ends this process as if this listener had not been here.
        if (!process.listenerCount(signal)) process.kill(process.pid, signal);
    };
    const release = () => {
        process.off("exit", onExit);
        for (const signal of signals) process.off(signal, onSignal);
    };
    process.once("exit", onExit);
    for (const signal of signals) process.once(signal, onSignal);
    return release;
}

/** Keeps the end of a stream. */
class Tail {
    #text = "";
    readonly #decoder: TextDecoder;
    readonly #limit: number;

    constructor(encoding: string, limit: number) {
        this.#decoder = new TextDecoder(encoding);
        this.#limit = limit;
    }

    read(stream: Readable): void {
        stream.on("data", (data: Buffer) => this.#add(this.#decoder.decode(data, { stream: true })));
        stream.on("error", () => {}); // The rest is lost, and the exit code still says how it ended.
    }

    end(): string {
        this.#add(this.#decoder.decode());
        return this.#text;
    }

    #add(text: string): void {
        this.#text = (this.#text + text).slice(-this.#limit);
    }
}
