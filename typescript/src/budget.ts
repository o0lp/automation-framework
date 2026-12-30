/** Limits for measured numbers. */

import type { TestCaseResult } from "./report.ts";
import { formatNumber } from "./text.ts";

/** A limit for one measured number, such as memory or load time. A number equal to it is within budget. */
export interface Budget {
    readonly name: string;
    readonly limit: number;
    readonly unit?: string | undefined;
    /** Whether the limit is the least allowed, as for frames per second, instead of the most allowed. */
    readonly isMinimum?: boolean | undefined;
}

/** Compares measurements with budgets. A budget without a measurement fails, and is never passed over. */
export function checkBudgets(
    suite: string,
    budgets: Iterable<Budget>,
    measurements: Readonly<Record<string, number | null | undefined>>,
): TestCaseResult[] {
    return Array.from(budgets, ({ name, limit, unit = "", isMinimum = false }) => {
        const format = (value: number) => `${formatNumber(value)} ${unit}`.trimEnd();
        const allowed = `The budget is ${isMinimum ? "at least" : "at most"} ${format(limit)}.`;
        const value: unknown = Object.hasOwn(measurements, name) ? measurements[name] : undefined;
        if (value === undefined || value === null)
            return { suite, name, outcome: "failed", message: `Not measured. ${allowed}` };
        if (typeof value !== "number")
            return { suite, name, outcome: "failed", message: `Not measured as a number. ${allowed}` };
        // A measurement or a limit that is not a number fails, because it compares as false.
        const isWithin = isMinimum ? value >= limit : value <= limit;
        return {
            suite,
            name,
            outcome: isWithin ? "passed" : "failed",
            message: `${format(value)}. ${allowed}`,
        };
    });
}
