package com.o0lp.automation;

import com.google.gson.Gson;
import com.google.gson.JsonParseException;
import com.o0lp.automation.Task.Event;
import com.o0lp.automation.Task.Kind;
import java.io.File;
import java.io.IOException;
import java.net.URISyntaxException;
import java.net.URLClassLoader;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.Duration;
import java.time.Instant;
import java.time.ZoneOffset;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.UUID;
import java.util.function.Consumer;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/** Runs the tests of this project, accounts for every one of them, and runs failed tests again. */
public final class TestRunner {
    private static final DateTimeFormatter TIME =
            DateTimeFormatter.ofPattern("uuuuMMddHHmmss").withZone(ZoneOffset.UTC);
    private static final Gson GSON = new Gson();

    /** What tells a result from all others. Two cases of a test can have the same one. */
    private record Key(String id, String name) {
        static Key of(TestResult result) {
            return new Key(result.id(), result.name());
        }
    }

    private final RunOptions options;
    private final List<String> classpath;
    private final Map<Key, List<String>> places = new HashMap<>();

    private TestRunner(RunOptions options, List<String> classpath) {
        this.options = options;
        this.classpath = classpath;
    }

    /**
     * Runs the tests in a Java process of their own, with the classpath of this program, and returns one result for each.
     *
     * <p>Every test that JUnit finds is accounted for. Only tests that reported a failure run again. One that then passes
     * is flaky. A process that crashes or reaches its time limit is a failure that a retry can't clear.
     *
     * @param resultsDirectory where each run gets a folder of its own
     * @param change picks tests and sets the rest, such as {@code it -> it.packages("shop").retries(1)}
     * @return the results
     * @throws IOException when the process can't be started, or a file can't be written
     * @throws InterruptedException when this thread is interrupted. The tests are stopped then.
     */
    public static List<TestResult> run(Path resultsDirectory, Consumer<RunOptions> change)
            throws IOException, InterruptedException {
        var options = new RunOptions();
        change.accept(options);
        var name = "tests-%s-%s"
                .formatted(
                        TIME.format(Instant.now()), UUID.randomUUID().toString().substring(0, 6));
        var root = resultsDirectory.toAbsolutePath().resolve(name);
        var runner = new TestRunner(options, findClasspath());
        var results = runner.runOnce(root.resolve("run"), List.of());
        for (var retry = 1; retry <= options.retries; retry++) {
            var again = results.stream()
                    .filter(TestRunner::canRunAgain)
                    .flatMap(it -> runner.places.getOrDefault(Key.of(it), List.of()).stream())
                    .distinct()
                    .toList();
            if (again.isEmpty()) break;
            results = mergeRetry(results, runner.runOnce(root.resolve("retry-" + retry), again));
        }
        return results;
    }

    /** Maven can run a program in its own process, with a class loader for it. */
    private static List<String> findClasspath() {
        if (Thread.currentThread().getContextClassLoader() instanceof URLClassLoader loader)
            return Stream.of(loader.getURLs())
                    .map(it -> {
                        try {
                            return Path.of(it.toURI()).toString();
                        } catch (URISyntaxException | IllegalArgumentException error) {
                            throw new IllegalStateException("'%s' is not a file.".formatted(it), error);
                        }
                    })
                    .toList();
        return Stream.of(System.getProperty("java.class.path").split(File.pathSeparator))
                .filter(it -> !it.isEmpty())
                .map(it -> Path.of(it).toAbsolutePath().toString())
                .toList();
    }

    private static boolean canRunAgain(TestResult result) {
        return result.outcome() == Outcome.FAILED && !result.id().isEmpty() && result.attempts() > 0;
    }

    static List<TestResult> mergeRetry(List<TestResult> results, List<TestResult> again) {
        var merged = new ArrayList<TestResult>();
        for (var result : results) {
            var reruns = again.stream()
                    .filter(it -> it.attempts() > 0 && Key.of(it).equals(Key.of(result)))
                    .toList();
            if (!canRunAgain(result) || reruns.isEmpty()) {
                merged.add(result);
                continue;
            }
            // The failed one is only cleared when every rerun with its name passed.
            var hasRecovered = reruns.stream().allMatch(it -> it.outcome() == Outcome.PASSED);
            merged.add(result.withOutcome(hasRecovered ? Outcome.FLAKY : Outcome.FAILED)
                    .withAttempts(result.attempts() + 1));
        }
        // Keep failures of the process itself, such as a crash.
        again.stream()
                .filter(it -> it.outcome() == Outcome.FAILED && it.id().isEmpty())
                .forEach(merged::add);
        return merged;
    }

    private List<TestResult> runOnce(Path folder, List<String> uniqueIds) throws IOException, InterruptedException {
        Files.createDirectories(folder);
        var folders =
                classpath.stream().filter(it -> Files.isDirectory(Path.of(it))).toList();
        var task = new Task(options.packages, options.classes, options.tags, folders, uniqueIds, options.parameters);
        Files.writeString(folder.resolve(Task.FILE), GSON.toJson(task));
        var arguments = new ArrayList<>(options.javaArguments);
        arguments.addAll(
                List.of("-cp", String.join(File.pathSeparator, classpath), Worker.class.getName(), folder.toString()));
        // In a file, because a classpath can be too long for a command line.
        var file = folder.resolve("arguments.txt");
        Files.writeString(
                file,
                arguments.stream()
                        .map(it -> '"' + it.replace("\\", "\\\\").replace("\"", "\\\"") + '"')
                        .collect(Collectors.joining("\n")),
                Charset.forName(System.getProperty("native.encoding", "UTF-8")));
        var java = Path.of(System.getProperty("java.home"), "bin", "java").toString();
        var program = Program.run(List.of(java, "@" + file), it -> {
            it.timeout(options.timeout).directory(options.directory);
            options.variables.forEach(it::variable);
        });
        Files.writeString(folder.resolve("output.txt"), program.output() + program.error());
        return collect(folder, program);
    }

    private List<TestResult> collect(Path folder, ProgramResult program) throws IOException {
        var events = readEvents(folder.resolve(Task.EVENTS));
        var results = new ArrayList<TestResult>();
        var done = new HashSet<String>();
        for (var event : events) {
            if (event.kind() == Kind.CLOSED) done.add(event.key());
            if (event.kind() != Kind.ENDED || !done.add(event.key())) continue;
            results.add(toResult(event));
        }
        var isFinished = events.stream().anyMatch(it -> it.kind() == Kind.FINISHED);
        // A test can end the process with any code, also 0.
        var isBroken = !isFinished || !program.succeeded();
        if (isBroken)
            results.add(program.toTestResult("Tests", folder.getFileName().toString())
                    .withOutcome(Outcome.FAILED)
                    .withMessage("The test process %s.".formatted(program.describe())
                            + (program.succeeded() ? " A test or the code that it tests called System.exit." : ""))
                    .withAttachments(List.of(folder.resolve("output.txt").toString())));
        for (var event : events) {
            if (event.kind() != Kind.LISTED) continue;
            var key = new Key(event.id(), event.name());
            var known = places.computeIfAbsent(key, it -> new ArrayList<>());
            if (!known.contains(event.key())) known.add(event.key());
            if (done.contains(event.key())) continue;
            var result = isBroken
                    ? TestResult.failed(
                            event.suite(), event.name(), "No result, because the test process stopped early.")
                    : TestResult.skipped(event.suite(), event.name(), "The test runner did not run this test.");
            results.add(result.withId(event.id()).withAttempts(0));
        }
        return results;
    }

    private TestResult toResult(Event event) {
        var ended = event.result();
        // Softly can have another name for a test than JUnit, such as one with the values of TestNG.
        var places = this.places.computeIfAbsent(new Key(event.id(), event.name()), it -> new ArrayList<>());
        if (!event.id().isEmpty() && !places.contains(event.key())) places.add(event.key());
        return new TestResult(
                event.suite(),
                event.name(),
                ended.outcome(),
                event.id(),
                Duration.ofNanos(ended.nanos()),
                ended.outcome() == Outcome.FAILED && ended.message().isEmpty() ? "The test failed." : ended.message(),
                ended.details(),
                List.copyOf(new LinkedHashSet<>(ended.files())),
                1,
                ended.report());
    }

    /** Reads what the test process noted. A line that a crash cut off is no result. */
    private static List<Event> readEvents(Path file) throws IOException {
        if (!Files.exists(file)) return List.of();
        return new String(Files.readAllBytes(file), StandardCharsets.UTF_8)
                .lines()
                .map(line -> {
                    try {
                        return GSON.fromJson(line, Event.class);
                    } catch (JsonParseException error) {
                        return null;
                    }
                })
                .filter(Objects::nonNull)
                .toList();
    }
}
