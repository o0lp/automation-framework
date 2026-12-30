package com.o0lp.automation;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

import com.o0lp.automation.examples.CartExample;
import com.o0lp.automation.examples.TestNgExample;
import com.o0lp.automation.examples.crash.ExitsExample;
import com.o0lp.automation.examples.crash.HaltsExample;
import com.o0lp.automation.examples.crash.HangsExample;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.Duration;
import java.util.List;
import java.util.Map;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.stream.Collectors;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.io.TempDir;
import org.junit.jupiter.api.parallel.Execution;
import org.junit.jupiter.api.parallel.ExecutionMode;

/** Runs the examples in a process of their own, as a project would. */
@Execution(ExecutionMode.CONCURRENT)
class TestRunnerTest {
    private static final String EXAMPLES = "com.o0lp.automation.examples.";

    @TempDir
    Path folder;

    private List<TestResult> run(Consumer<RunOptions> change) throws Exception {
        return TestRunner.run(folder.resolve("results"), it -> {
            it.variable("STATE", folder.toString())
                    .variable(CoverageEvidence.DIRECTORY, evidence().toString());
            // On GitHub, the places in a report would be links.
            it.variable("GITHUB_ACTIONS", null);
            change.accept(it);
        });
    }

    private Path evidence() {
        return folder.resolve("evidence");
    }

    private static Map<String, TestResult> byName(List<TestResult> results) {
        return results.stream().collect(Collectors.toMap(TestResult::name, Function.identity()));
    }

    private static Map<String, String> outcomes(List<TestResult> results) {
        return results.stream()
                .collect(Collectors.toMap(TestResult::name, it -> it.outcome().text() + " " + it.attempts()));
    }

    @Test
    void jUnit() throws Exception {
        CoverageEvidence.clear(evidence());
        var results = run(it -> it.classes(CartExample.class).retries(1));
        assertEquals(
                Map.ofEntries(
                        Map.entry("passes", "passed 1"),
                        Map.entry("fails", "failed 2"),
                        Map.entry("recovers", "flaky 2"),
                        Map.entry("stops", "failed 2"),
                        Map.entry("asserts", "failed 2"),
                        Map.entry("adds [1] 1", "passed 1"),
                        Map.entry("adds [2] 2", "flaky 2"),
                        Map.entry("lines", "passed 1"),
                        Map.entry("lines > one", "passed 1"),
                        Map.entry("lines > two", "failed 2"),
                        Map.entry("later", "skipped 1"),
                        Map.entry("skips", "skipped 1"),
                        Map.entry("isEmpty", "passed 1"),
                        Map.entry("isValid", "skipped 1")),
                outcomes(results));
        var tests = byName(results);
        var failed = tests.get("fails");
        assertEquals(EXAMPLES + "CartExample", failed.suite());
        assertEquals(EXAMPLES + "CartExample.fails", failed.id());
        assertEquals("CartExample.fails: total (expected 108, but was 100)", failed.message());
        assertEquals("", failed.details());
        assertEquals(List.of(folder.resolve("shot 1.txt").toString()), failed.attachments());
        assertTrue(failed.bugReport().contains("1. Send `GET https://shop.test/cart`. The answer is 500"));
        assertTrue(failed.duration().compareTo(Duration.ZERO) > 0);

        var stopped = tests.get("stops");
        assertEquals("CartExample.stops: IllegalStateException: no cart", stopped.message());
        assertTrue(stopped.bugReport().contains("Caused by: IOException: gone"));
        // A test that JUnit makes while it runs has no setup of its own, so nobody writes its report.
        var line = tests.get("lines > two");
        assertEquals("expected: <1> but was: <2>", line.message());
        assertTrue(line.details().contains("at com.o0lp.automation.examples.CartExample.lambda$lines"));
        assertFalse(line.details().contains("org.junit.platform"), line.details());
        assertEquals("not yet", tests.get("later").message());
        assertEquals("no coupons", tests.get("isValid").message());
        assertEquals("Assumption failed: no shop here", tests.get("skips").message());
        assertEquals(EXAMPLES + "CartExample$Empty", tests.get("isEmpty").suite());

        var done = CoverageEvidence.readPassed(evidence(), results);
        assertEquals(List.of("/cart", "/lines", "/slow"), done.names("Pages"));
        var report = new TestReport("Shop", results);
        report.write(folder.resolve("report"));
        assertTrue(Files.readString(folder.resolve("report/summary.md"))
                .contains("[001-shot 1.txt](attachments/001-shot%201.txt)"));
        assertEquals("a picture", Files.readString(folder.resolve("report/attachments/001-shot 1.txt")));
    }

    @Test
    void aSetupThatFails() throws Exception {
        var results = run(it -> it.classes(CartExample.Broken.class).retries(2));
        assertEquals(2, results.size());
        assertEquals(Outcome.FAILED, results.get(0).outcome());
        assertEquals("", results.get(0).id());
        assertEquals(EXAMPLES + "CartExample$Broken", results.get(0).suite());
        assertEquals("IllegalStateException: no shop", results.get(0).message());
        assertEquals(Outcome.SKIPPED, results.get(1).outcome());
        assertEquals("The test runner did not run this test.", results.get(1).message());
    }

    @Test
    void testNg() throws Exception {
        CoverageEvidence.clear(evidence());
        var results = run(it -> it.classes(TestNgExample.class).retries(1));
        assertEquals(
                Map.of("passes", "passed 1", "fails", "failed 2", "adds(1.5)", "flaky 2", "adds(2.0)", "passed 1"),
                outcomes(results));
        assertEquals(
                "TestNgExample.fails: total (expected 108, but was 100)",
                byName(results).get("fails").message());
        assertEquals(
                List.of("/ng"), CoverageEvidence.readPassed(evidence(), results).names("Pages"));
    }

    @Test
    void aCrash() throws Exception {
        var results = run(it -> it.classes(HaltsExample.class).retries(1));
        var tests = byName(results);
        assertEquals("passed 1", outcomes(results).get("passes"));
        assertEquals(
                "No result, because the test process stopped early.",
                tests.get("stops").message());
        assertEquals("failed 0", outcomes(results).get("neverRuns"));
        var run = tests.get("run");
        assertEquals("Tests", run.suite());
        assertEquals(
                Program.IS_WINDOWS
                        ? "The test process exited with code 134."
                        : "The test process was ended by SIGABRT.",
                run.message());
        assertTrue(run.details().contains("before the end"));
        assertTrue(Files.readString(Path.of(run.attachments().get(0))).contains("before the end"));
        assertEquals(4, results.size());
    }

    @Test
    void aTestThatEndsTheProcessWithZero() throws Exception {
        var results = byName(run(it -> it.classes(ExitsExample.class)));
        assertEquals(
                "The test process exited with code 0. A test or the code that it tests called System.exit.",
                results.get("run").message());
        assertEquals(Outcome.FAILED, results.get("run").outcome());
        assertEquals(Outcome.FAILED, results.get("neverRuns").outcome());
    }

    @Test
    void aTestThatHangs() throws Exception {
        var results = byName(run(it -> it.classes(HangsExample.class).timeout(Duration.ofSeconds(4))));
        assertTrue(
                results.get("run").message().startsWith("The test process was stopped at its time limit after 4"),
                results.get("run").message());
        assertEquals(Outcome.PASSED, results.get("passes").outcome());
        assertEquals(Outcome.FAILED, results.get("stops").outcome());
    }

    @Test
    void picksTests() throws Exception {
        var results = run(it -> it.packages("com.o0lp.automation.examples")
                .tags("smoke")
                .javaArguments("-Dquote=\"a\\b\" c")
                .parameter("junit.jupiter.execution.parallel.enabled", "true"));
        assertEquals(Map.of("passes", "passed 1"), outcomes(results));
        // Everything in the project, of which nothing has this tag.
        assertEquals(List.of(), run(it -> it.tags("nobody")));
        assertThrows(IllegalArgumentException.class, () -> run(it -> it.retries(-1)));
        assertThrows(IllegalArgumentException.class, () -> run(it -> it.timeout(Duration.ZERO)));
    }
}
