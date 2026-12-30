/** Puts the requests and waits of a test in its steps and in its bug report. The texts are in spec/. */

import { type Exchange, recordAll as recordRequests } from "@o0lp/fetchly";
import { currentLog, reportsEnabled, type TestLog } from "@o0lp/softly";
import { recordAll as recordWaits, type WaitReport } from "@o0lp/waitr";

const TITLES = ["Last request and its response", "Second to last request", "Third to last request"];

export const recording: {
    /**
     * Set it to false when response bodies must not be in your test output. When it is undefined, requests and waits
     * are recorded while Softly writes bug reports.
     */
    enabled: boolean | undefined;
} = { enabled: undefined };

const recorders = new WeakMap<TestLog, Recorder>();
let stop: (() => void) | undefined;

/**
 * Records what tests send with Fetchly and wait for with Waitr, until you call the function that it returns.
 *
 * The setups for Vitest, Jest, Playwright and node:test do this. In a test runner of your own, call it once, and run
 * each test in `softScope` or between `startTest` and `end` of Softly.
 */
export function recordTests(): () => void {
    if (!stop) {
        const stops = [
            recordRequests((exchange) => find()?.addExchange(exchange)),
            recordWaits((wait) => find()?.addWait(wait)),
        ];
        stop = () => {
            for (const end of stops) end();
            stop = undefined;
        };
    }
    return stop;
}

function find(): Recorder | undefined {
    if (!(recording.enabled ?? reportsEnabled())) return undefined;
    let log: TestLog | undefined;
    try {
        log = currentLog();
    } catch {
        // Tests run at the same time, and nobody can say which of them this belongs to.
    }
    if (!log) return undefined;
    const recorder = recorders.get(log) ?? new Recorder(log);
    recorders.set(log, recorder);
    return recorder;
}

class Recorder {
    readonly #log: TestLog;
    readonly #exchanges: Exchange[] = [];
    readonly #failedWaits: WaitReport[] = [];

    constructor(log: TestLog) {
        this.#log = log;
        log.addReportSection("Waits that failed", () => this.#failedWaits.join("\n\n"));
        for (const [index, title] of TITLES.entries()) {
            log.addReportSection(title, () => this.#exchanges.at(-1 - index)?.toString());
            if (!index)
                log.addReportSection("Command that repeats the last request", () =>
                    this.#exchanges.at(-1)?.toCurl(),
                );
        }
    }

    addExchange(exchange: Exchange): void {
        // A test that polls sends the same request again and again. Only the last one is worth a place.
        const last = this.#exchanges.at(-1);
        if (last && keyOf(last) === keyOf(exchange)) this.#exchanges.pop();
        this.#exchanges.push(exchange);
        if (this.#exchanges.length > TITLES.length) this.#exchanges.shift();
        this.#step(`Send \`${exchange.method} ${exchange.address}\`. The answer is ${exchange.outcome}.`);
    }

    addWait(wait: WaitReport): void {
        if (!wait.succeeded) this.#failedWaits.push(wait);
        if (this.#failedWaits.length > TITLES.length) this.#failedWaits.shift();
        const end = wait.succeeded ? "succeeds" : wait.timedOut ? "times out" : "stops with an error";
        this.#step(`Wait for ${wait.description}. This ${end}.`);
    }

    #step(step: string): void {
        // Repeated steps would only fill the output of a test that polls.
        if (this.#log.steps.at(-1) !== step) this.#log.step(step);
    }
}

function keyOf({ method, address, outcome }: Exchange): string {
    return `${method} ${address} ${outcome}`;
}
