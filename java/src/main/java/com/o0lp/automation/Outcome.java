package com.o0lp.automation;

/** How a test ended. */
public enum Outcome {
    /** It passed. */
    PASSED,
    /** It failed, or it has no result because its process stopped. */
    FAILED,
    /** It failed, and passed when it was run again. */
    FLAKY,
    /** It didn't run. */
    SKIPPED;

    String text() {
        return name().toLowerCase(java.util.Locale.ROOT);
    }
}
