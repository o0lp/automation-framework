package com.o0lp.automation;

import static org.junit.platform.engine.discovery.DiscoverySelectors.selectClass;
import static org.junit.platform.engine.discovery.DiscoverySelectors.selectClasspathRoots;
import static org.junit.platform.engine.discovery.DiscoverySelectors.selectPackage;
import static org.junit.platform.engine.discovery.DiscoverySelectors.selectUniqueId;

import com.google.gson.Gson;
import com.o0lp.automation.Task.Event;
import com.o0lp.automation.Task.Kind;
import com.o0lp.automation.Task.Result;
import com.o0lp.softly.SoftlyError;
import java.io.IOException;
import java.io.UncheckedIOException;
import java.io.Writer;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.concurrent.ConcurrentHashMap;
import java.util.regex.Pattern;
import java.util.stream.Collectors;
import org.junit.platform.engine.DiscoverySelector;
import org.junit.platform.engine.TestExecutionResult;
import org.junit.platform.engine.TestExecutionResult.Status;
import org.junit.platform.engine.support.descriptor.ClassSource;
import org.junit.platform.engine.support.descriptor.MethodSource;
import org.junit.platform.launcher.LauncherDiscoveryRequest;
import org.junit.platform.launcher.TagFilter;
import org.junit.platform.launcher.TestExecutionListener;
import org.junit.platform.launcher.TestIdentifier;
import org.junit.platform.launcher.TestPlan;
import org.junit.platform.launcher.core.LauncherDiscoveryRequestBuilder;
import org.junit.platform.launcher.core.LauncherFactory;

/** The process that runs the tests. A crash of a test ends only this one. */
final class Worker implements TestExecutionListener {
    /** Below these, a test has no calls of its own. */
    private static final Pattern RUNNER =
            Pattern.compile("org\\.(?:junit\\.(?:platform|jupiter\\.engine)|testng\\.internal)\\.");

    private static final Gson GSON = new Gson();

    private final Writer events;
    private final Map<String, Long> starts = new ConcurrentHashMap<>();
    private TestPlan plan;

    private Worker(Writer events) {
        this.events = events;
    }

    public static void main(String[] args) throws IOException {
        var folder = Path.of(args[0]);
        var task = GSON.fromJson(Files.readString(folder.resolve(Task.FILE)), Task.class);
        try (var events = Files.newBufferedWriter(folder.resolve(Task.EVENTS))) {
            var worker = new Worker(events);
            LauncherFactory.create().execute(toRequest(task), worker);
            worker.write(new Event(Kind.FINISHED, "", "", "", "", null));
        }
        // A thread that a test left behind would keep the process alive.
        System.exit(0);
    }

    private static LauncherDiscoveryRequest toRequest(Task task) {
        var request = LauncherDiscoveryRequestBuilder.request().configurationParameters(task.parameters());
        List<DiscoverySelector> selectors = new ArrayList<>();
        task.uniqueIds().forEach(it -> selectors.add(selectUniqueId(it)));
        if (selectors.isEmpty()) {
            task.packages().forEach(it -> selectors.add(selectPackage(it)));
            task.classes().forEach(it -> selectors.add(selectClass(it)));
            if (selectors.isEmpty())
                selectors.addAll(selectClasspathRoots(
                        task.folders().stream().map(Path::of).collect(Collectors.toSet())));
            if (!task.tags().isEmpty()) request.filters(TagFilter.includeTags(task.tags()));
        }
        return request.selectors(selectors).build();
    }

    @Override
    public void testPlanExecutionStarted(TestPlan testPlan) {
        plan = testPlan;
        for (var root : plan.getRoots()) plan.getDescendants(root).forEach(this::list);
    }

    @Override
    public void dynamicTestRegistered(TestIdentifier test) {
        list(test);
    }

    private void list(TestIdentifier test) {
        // A method that is a group, such as one with parameters, only says later which tests it has.
        if (test.isTest() || isMethod(test)) write(toEvent(Kind.LISTED, test, idOf(test), null));
    }

    @Override
    public void executionStarted(TestIdentifier test) {
        starts.put(test.getUniqueId(), System.nanoTime());
        CurrentTest.takeLast();
    }

    @Override
    public void executionSkipped(TestIdentifier test, String reason) {
        if (test.isTest() || isMethod(test)) skip(test, reason);
        for (var child : plan.getDescendants(test)) if (child.isTest() || isMethod(child)) skip(child, reason);
    }

    private void skip(TestIdentifier test, String reason) {
        var result = new Result(Outcome.SKIPPED, 0, reason, "", "", List.of());
        write(toEvent(Kind.ENDED, test, idOf(test), result));
    }

    @Override
    public void executionFinished(TestIdentifier test, TestExecutionResult result) {
        var nanos = System.nanoTime() - starts.getOrDefault(test.getUniqueId(), System.nanoTime());
        var status = result.getStatus();
        var id = idOf(test);
        // Without this check, it could be the one of a method that cleans up after another test.
        var note = CurrentTest.takeLast()
                .filter(it -> isMethod(test) && !isDynamic(test) && it.id().startsWith(methodOf(test)));
        var isFactory = !test.isTest() && note.filter(it -> it.id().equals(id)).isPresent();
        if (!test.isTest() && !isFactory && status != Status.FAILED) {
            if (status == Status.ABORTED) {
                var reason = result.getThrowable().map(Throwable::getMessage).orElse("");
                for (var child : plan.getDescendants(test)) if (child.isTest() || isMethod(child)) skip(child, reason);
            }
            if (isMethod(test)) write(toEvent(Kind.CLOSED, test, id, null));
            return;
        }
        var outcome = switch (status) {
            case SUCCESSFUL -> Outcome.PASSED;
            case ABORTED -> Outcome.SKIPPED;
            case FAILED -> Outcome.FAILED;
        };
        var error = result.getThrowable();
        var report = note.map(CurrentTest.Note::report).orElse("");
        var isReported = outcome == Outcome.FAILED && !report.isEmpty();
        var message = isReported
                // The report has everything, and its title says it in one line.
                ? Texts.firstLine(report).replaceFirst("^#+ ", "")
                : error.map(it -> messageOf(it, outcome)).orElse("");
        var details = isReported || outcome != Outcome.FAILED
                ? ""
                : error.map(Worker::callsOf).orElse("");
        var files = note.map(CurrentTest.Note::attachments).orElse(List.of());
        var ended = new Result(outcome, nanos, message, details, isReported ? report : "", files);
        write(toEvent(Kind.ENDED, test, note.map(CurrentTest.Note::id).orElse(id), ended));
    }

    private Event toEvent(Kind kind, TestIdentifier test, String id, Result result) {
        var suite = classOf(test);
        // What fails outside of a test has no id, because running it alone says nothing about its tests.
        if (id.isEmpty()) return new Event(kind, test.getUniqueId(), suite, test.getDisplayName(), "", result);
        return new Event(kind, test.getUniqueId(), suite, id.substring(suite.length() + 1), id, result);
    }

    private static boolean isMethod(TestIdentifier test) {
        return test.getSource().filter(MethodSource.class::isInstance).isPresent();
    }

    private static boolean isDynamic(TestIdentifier test) {
        return test.getUniqueId().contains("[dynamic-");
    }

    private static String classOf(TestIdentifier test) {
        return test.getSource()
                .flatMap(it -> it instanceof MethodSource method
                        ? Optional.of(method.getClassName())
                        : it instanceof ClassSource type ? Optional.of(type.getClassName()) : Optional.empty())
                .orElseGet(test::getDisplayName);
    }

    private static String methodOf(TestIdentifier test) {
        return test.getSource()
                .map(it ->
                        it instanceof MethodSource method ? method.getClassName() + "." + method.getMethodName() : "")
                .orElse("");
    }

    /** The same id that Softly gives to a test, or an empty text for what isn't in a method. */
    private String idOf(TestIdentifier test) {
        var method = methodOf(test);
        if (isDynamic(test)) {
            // A test that is made while the tests run can have another source, or none.
            var parent = plan.getParent(test);
            return parent.map(this::idOf).orElse("") + " > " + test.getDisplayName();
        }
        if (method.isEmpty()) return "";
        var isRound = test.getUniqueId().matches(".*\\[(?:test-template-invocation|invoc):[^\\]]*\\]");
        if (!isRound) return method;
        var name = test.getDisplayName();
        return method + (name.startsWith("[") ? " " + name : " (" + name + ")");
    }

    private static String messageOf(Throwable error, Outcome outcome) {
        var message = Texts.clean(String.valueOf(error.getMessage() == null ? "" : error.getMessage()))
                .strip();
        if (outcome == Outcome.SKIPPED) return message;
        // The name says nothing for a failed check, and a lot for everything else.
        if (error instanceof AssertionError && !message.isEmpty()) return message;
        return error.getClass().getSimpleName() + (message.isEmpty() ? "" : ": " + message);
    }

    private static String callsOf(Throwable error) {
        var text = new StringBuilder(framesOf(error));
        var cause = error.getCause();
        for (var count = 0; cause != null && count < 5; count++, cause = cause.getCause())
            text.append("\nCaused by: ").append(cause).append('\n').append(framesOf(cause));
        for (var other : error.getSuppressed())
            if (other instanceof SoftlyError) text.append("\n\n").append(other.getMessage());
        return Texts.clean(text.toString());
    }

    private static String framesOf(Throwable error) {
        return Arrays.stream(error.getStackTrace())
                .takeWhile(it -> !RUNNER.matcher(it.getClassName()).lookingAt())
                .map(it -> "    at " + it)
                .collect(Collectors.joining("\n"));
    }

    private void write(Event event) {
        try {
            synchronized (events) {
                events.write(GSON.toJson(event) + "\n");
                // At once, because the next test can end the process.
                events.flush();
            }
        } catch (IOException error) {
            throw new UncheckedIOException(error);
        }
    }
}
