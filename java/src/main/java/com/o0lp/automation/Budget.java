package com.o0lp.automation;

import java.util.List;
import java.util.Map;

/**
 * A limit for one measured number, such as memory or load time. A number equal to it is within budget.
 *
 * @param name the name of the measurement
 * @param limit the most or the least that is allowed
 * @param unit such as {@code ms}, or an empty text
 * @param isMinimum whether the limit is the least allowed, as for frames per second
 */
public record Budget(String name, double limit, String unit, boolean isMinimum) {
    /**
     * A number that must not be higher, such as a load time.
     *
     * @param name the name of the measurement
     * @param limit the most that is allowed
     * @param unit such as {@code ms}, or an empty text
     * @return the budget
     */
    public static Budget atMost(String name, double limit, String unit) {
        return new Budget(name, limit, unit, false);
    }

    /**
     * A number that must not be lower, such as frames per second.
     *
     * @param name the name of the measurement
     * @param limit the least that is allowed
     * @param unit such as {@code ms}, or an empty text
     * @return the budget
     */
    public static Budget atLeast(String name, double limit, String unit) {
        return new Budget(name, limit, unit, true);
    }

    /**
     * Compares measurements with budgets. A budget without a measurement fails, and is never passed over.
     *
     * @param suite the group of the results
     * @param budgets the limits
     * @param measurements a number for each name, such as what {@link ProgramResult#readResultFile()} returns
     * @return a result for each budget
     */
    public static List<TestResult> check(String suite, List<Budget> budgets, Map<String, ?> measurements) {
        return budgets.stream()
                .map(it -> it.check(suite, measurements.get(it.name)))
                .toList();
    }

    private TestResult check(String suite, Object measured) {
        var allowed = "The budget is %s %s.".formatted(isMinimum ? "at least" : "at most", format(limit));
        if (measured == null) return TestResult.failed(suite, name, "Not measured. " + allowed);
        if (!(measured instanceof Number number))
            return TestResult.failed(suite, name, "Not measured as a number. " + allowed);
        var value = number.doubleValue();
        // A measurement or a limit that is not a number fails, because it compares as false.
        var isWithin = isMinimum ? value >= limit : value <= limit;
        return TestResult.failed(suite, name, format(value) + ". " + allowed)
                .withOutcome(isWithin ? Outcome.PASSED : Outcome.FAILED);
    }

    private String format(double value) {
        return (Texts.formatNumber(value) + " " + unit).stripTrailing();
    }
}
