package com.o0lp.automation;

import com.o0lp.softly.EndedTest;
import com.o0lp.softly.Softly;
import com.o0lp.softly.TestLog;
import java.nio.file.Path;
import java.util.Collections;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.Set;
import java.util.WeakHashMap;

/** What the running test has besides its checks: files, and evidence of what it did. */
public final class CurrentTest {
    private static final Map<TestLog, Extras> EXTRAS = Collections.synchronizedMap(new WeakHashMap<>());
    private static final ThreadLocal<Note> LAST = new ThreadLocal<>();
    private static boolean isSetUp;

    private record Extras(CoverageEvidence evidence, Set<String> attachments) {}

    /** What a test left behind when it ended. */
    record Note(String id, String report, List<String> attachments) {}

    private CurrentTest() {}

    /**
     * Notes what this test did, for example {@code evidence("Pages", "/cart")}. It is saved at the end of the test.
     *
     * @param kind such as {@code Pages}
     * @param name such as {@code /cart}
     */
    public static void evidence(String kind, String name) {
        find("evidence").evidence.add(kind, name);
    }

    /**
     * Adds a file to the result of this test, such as a screenshot.
     *
     * @param file the file, which has to be there until the report is written
     */
    public static void attach(Path file) {
        find("attach").attachments.add(file.toAbsolutePath().toString());
    }

    private static Extras find(String what) {
        var log = Softly.currentLog()
                .orElseThrow(() -> new IllegalStateException(
                        "Use %s in a test, with the setup of Softly for your test framework. No test is running."
                                .formatted(what)));
        return EXTRAS.computeIfAbsent(
                log, it -> new Extras(new CoverageEvidence(), Collections.synchronizedSet(new LinkedHashSet<>())));
    }

    /** What the listener of every test framework does, once in a process. */
    static synchronized void setUp() {
        if (isSetUp) return;
        isSetUp = true;
        Recording.start();
        Softly.onTestEnd(CurrentTest::end);
    }

    private static void end(EndedTest test) {
        var extras = EXTRAS.remove(test.log());
        var directory = System.getenv(CoverageEvidence.DIRECTORY);
        if (extras != null && directory != null && !directory.isBlank())
            extras.evidence.save(test.name(), Path.of(directory.strip()));
        var report = test.report().flatMap(BugReports::find).orElse("");
        LAST.set(new Note(test.name(), report, extras == null ? List.of() : List.copyOf(extras.attachments)));
    }

    /** The test that ended last in this thread. The test framework says a moment later how it ended. */
    static Optional<Note> takeLast() {
        var note = LAST.get();
        LAST.remove();
        return Optional.ofNullable(note);
    }
}
