package com.o0lp.automation;

import java.util.List;
import java.util.Map;

/**
 * What {@link TestRunner} asks of the process that runs the tests, as a file with JSON.
 *
 * @param uniqueIds the tests to run again. The rest picks tests for the first run.
 */
record Task(
        List<String> packages,
        List<String> classes,
        List<String> tags,
        List<String> folders,
        List<String> uniqueIds,
        Map<String, String> parameters) {
    static final String FILE = "task.json";
    /** What the process writes: a line of JSON for everything that happened. */
    static final String EVENTS = "results.jsonl";

    /**
     * One line of the process.
     *
     * @param kind what happened
     * @param key the unique id of JUnit
     * @param result only for {@link Kind#ENDED}
     * @param suite the class
     * @param name the method and the case
     * @param id both together
     */
    record Event(Kind kind, String key, String suite, String name, String id, Result result) {}

    /** What a test can do. */
    enum Kind {
        /** JUnit found it. */
        LISTED,
        /** It has a result. */
        ENDED,
        /** A group of tests ended, and has no result of its own. */
        CLOSED,
        /** Everything ended. */
        FINISHED
    }

    /** How a test ended. */
    record Result(Outcome outcome, long nanos, String message, String details, String report, List<String> files) {}
}
