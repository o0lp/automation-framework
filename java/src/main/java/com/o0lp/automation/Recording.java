package com.o0lp.automation;

import com.o0lp.fetchly.Exchange;
import com.o0lp.fetchly.ExchangeRecorder;
import com.o0lp.softly.Softly;
import com.o0lp.softly.TestLog;
import com.o0lp.waitr.WaitRecorder;
import com.o0lp.waitr.WaitReport;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Deque;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.WeakHashMap;
import java.util.function.Consumer;
import java.util.stream.Collectors;

/** Puts the requests and waits of a test in its steps and in its bug report. The texts are in spec/. */
public final class Recording {
    private static final List<String> TITLES =
            List.of("Last request and its response", "Second to last request", "Third to last request");
    private static final Map<TestLog, Recorder> RECORDERS = Collections.synchronizedMap(new WeakHashMap<>());
    private static volatile Boolean enabled;

    private Recording() {}

    /**
     * Turns it off when response bodies must not be in your test output. Without a call, requests and waits are recorded
     * while Softly writes bug reports.
     *
     * @param isEnabled true or false
     */
    public static void setEnabled(boolean isEnabled) {
        enabled = isEnabled;
    }

    static void reset() {
        enabled = null;
    }

    /**
     * Records what tests send with Fetchly and wait for with Waitr.
     *
     * <p>With JUnit and TestNG, that happens by itself. With a test framework of your own, call it once, and run each test
     * in {@link Softly#softScope} or between {@link Softly#startTest} and its end.
     *
     * @return stops it
     */
    public static Runnable start() {
        var requests = ExchangeRecorder.recordAll(it -> record(recorder -> recorder.add(it)));
        var waits = WaitRecorder.recordAll(it -> record(recorder -> recorder.add(it)));
        return () -> {
            requests.run();
            waits.run();
        };
    }

    private static void record(Consumer<Recorder> add) {
        var isOn = enabled;
        if (isOn == null ? Softly.reportsEnabled() : isOn)
            currentLog().ifPresent(log -> add.accept(RECORDERS.computeIfAbsent(log, Recorder::start)));
    }

    /** Nothing when tests run at the same time, and nobody can say to which of them this thread belongs. */
    static Optional<TestLog> currentLog() {
        try {
            return Softly.currentLog();
        } catch (IllegalStateException error) {
            return Optional.empty();
        }
    }

    /** It must not know the log, which would then stay in the map for ever. */
    private static final class Recorder {
        private final List<Exchange> exchanges = new ArrayList<>();
        private final Deque<WaitReport> failedWaits = new ArrayDeque<>();

        static Recorder start(TestLog log) {
            var recorder = new Recorder();
            log.addReportSection("Waits that failed", recorder::describeWaits);
            for (var index = 0; index < TITLES.size(); index++) {
                var position = index;
                log.addReportSection(
                        TITLES.get(index),
                        () -> recorder.last(position).map(Exchange::toString).orElse(""));
                if (index == 0)
                    log.addReportSection(
                            "Command that repeats the last request",
                            () -> recorder.last(0).map(Exchange::toCurl).orElse(""));
            }
            return recorder;
        }

        private synchronized String describeWaits() {
            return failedWaits.stream().map(WaitReport::toString).collect(Collectors.joining("\n\n"));
        }

        private synchronized Optional<Exchange> last(int position) {
            var index = exchanges.size() - 1 - position;
            return index < 0 ? Optional.empty() : Optional.of(exchanges.get(index));
        }

        synchronized void add(Exchange exchange) {
            // A test that polls sends the same request again and again. Only the last one is worth a place.
            last(0).filter(it -> keyOf(it).equals(keyOf(exchange))).ifPresent(exchanges::remove);
            exchanges.add(exchange);
            if (exchanges.size() > TITLES.size()) exchanges.remove(0);
            step("Send `%s %s`. The answer is %s."
                    .formatted(exchange.method(), exchange.address(), exchange.outcome()));
        }

        synchronized void add(WaitReport wait) {
            if (!wait.succeeded()) failedWaits.add(wait);
            if (failedWaits.size() > TITLES.size()) failedWaits.remove();
            var end = wait.succeeded() ? "succeeds" : wait.timedOut() ? "times out" : "stops with an error";
            step("Wait for %s. This %s.".formatted(wait.description(), end));
        }

        private static void step(String step) {
            // Repeated steps would only fill the output of a test that polls.
            currentLog().filter(it -> !isLast(it.steps(), step)).ifPresent(it -> it.step(step));
        }

        private static boolean isLast(List<String> steps, String step) {
            return !steps.isEmpty() && steps.get(steps.size() - 1).equals(step);
        }

        private static String keyOf(Exchange exchange) {
            return "%s %s %s".formatted(exchange.method(), exchange.address(), exchange.outcome());
        }
    }
}
