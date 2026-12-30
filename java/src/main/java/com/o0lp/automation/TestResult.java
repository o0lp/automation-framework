package com.o0lp.automation;

import java.time.Duration;
import java.util.List;

/**
 * The result of one test or check. A text that there isn't is empty.
 *
 * <p>Start with {@link #passed}, {@link #failed} or {@link #skipped}, and add the rest with the {@code with} methods.
 *
 * @param suite usually the class of the test
 * @param name the name in the suite
 * @param outcome how it ended
 * @param id what tells this test from all others: its class, method and case. Without one, it can't run again.
 * @param duration how long it took
 * @param message why it failed or was skipped. For a flaky test, why it failed the first time.
 * @param details more about the failure, such as the calls
 * @param attachments full paths of files such as screenshots and logs
 * @param attempts how often it ran
 * @param bugReport the report that the test wrote about its failure. Without one, the summary makes one.
 */
public record TestResult(
        String suite,
        String name,
        Outcome outcome,
        String id,
        Duration duration,
        String message,
        String details,
        List<String> attachments,
        int attempts,
        String bugReport) {

    /** Copies the list. */
    public TestResult {
        attachments = List.copyOf(attachments);
    }

    private static TestResult of(String suite, String name, Outcome outcome, String message) {
        return new TestResult(suite, name, outcome, "", Duration.ZERO, message, "", List.of(), 1, "");
    }

    /**
     * A test or check that passed.
     *
     * @param suite the group that it belongs to
     * @param name its name
     * @return the result
     */
    public static TestResult passed(String suite, String name) {
        return of(suite, name, Outcome.PASSED, "");
    }

    /**
     * A test or check that failed.
     *
     * @param suite the group that it belongs to
     * @param name its name
     * @param message why
     * @return the result
     */
    public static TestResult failed(String suite, String name, String message) {
        return of(suite, name, Outcome.FAILED, message);
    }

    /**
     * A test or check that didn't run.
     *
     * @param suite the group that it belongs to
     * @param name its name
     * @param reason why
     * @return the result
     */
    public static TestResult skipped(String suite, String name, String reason) {
        return of(suite, name, Outcome.SKIPPED, reason);
    }

    /**
     * The same result with something else here.
     *
     * @param outcome how it ended
     * @return a new result
     */
    public TestResult withOutcome(Outcome outcome) {
        return new TestResult(suite, name, outcome, id, duration, message, details, attachments, attempts, bugReport);
    }

    /**
     * The same result with something else here.
     *
     * @param id what tells the test from all others
     * @return a new result
     */
    public TestResult withId(String id) {
        return new TestResult(suite, name, outcome, id, duration, message, details, attachments, attempts, bugReport);
    }

    /**
     * The same result with something else here.
     *
     * @param duration how long it took
     * @return a new result
     */
    public TestResult withDuration(Duration duration) {
        return new TestResult(suite, name, outcome, id, duration, message, details, attachments, attempts, bugReport);
    }

    /**
     * The same result with something else here.
     *
     * @param message why it failed or was skipped, or what was measured
     * @return a new result
     */
    public TestResult withMessage(String message) {
        return new TestResult(suite, name, outcome, id, duration, message, details, attachments, attempts, bugReport);
    }

    /**
     * The same result with something else here.
     *
     * @param details more about the failure
     * @return a new result
     */
    public TestResult withDetails(String details) {
        return new TestResult(suite, name, outcome, id, duration, message, details, attachments, attempts, bugReport);
    }

    /**
     * The same result with something else here.
     *
     * @param attachments the files
     * @return a new result
     */
    public TestResult withAttachments(List<String> attachments) {
        return new TestResult(suite, name, outcome, id, duration, message, details, attachments, attempts, bugReport);
    }

    /**
     * The same result with something else here.
     *
     * @param attempts how often it ran
     * @return a new result
     */
    public TestResult withAttempts(int attempts) {
        return new TestResult(suite, name, outcome, id, duration, message, details, attachments, attempts, bugReport);
    }

    /**
     * The same result with something else here.
     *
     * @param bugReport the report that the test wrote
     * @return a new result
     */
    public TestResult withBugReport(String bugReport) {
        return new TestResult(suite, name, outcome, id, duration, message, details, attachments, attempts, bugReport);
    }
}
