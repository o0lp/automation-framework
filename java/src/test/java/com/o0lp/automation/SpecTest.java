package com.o0lp.automation;

import static org.junit.jupiter.api.Assertions.assertEquals;

import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonObject;
import com.google.gson.JsonParser;
import com.o0lp.fetchly.Client;
import com.o0lp.fetchly.Reply;
import com.o0lp.softly.Softly;
import com.o0lp.softly.TestLog;
import com.o0lp.waitr.Waiter;
import java.io.IOException;
import java.io.UncheckedIOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.Duration;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Locale;
import java.util.stream.Stream;
import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.DynamicTest;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.TestFactory;
import org.junit.jupiter.api.io.TempDir;

/** Runs the cases of the spec folder, which every language must pass. */
class SpecTest {
    @AfterEach
    void reset() {
        Recording.reset();
    }

    private static JsonElement read(String name) {
        try {
            return JsonParser.parseString(Files.readString(Path.of("../spec", name + ".json")));
        } catch (IOException error) {
            throw new UncheckedIOException(error);
        }
    }

    private static Stream<JsonObject> cases(String name) {
        return read(name).getAsJsonArray().asList().stream().map(JsonElement::getAsJsonObject);
    }

    private static List<String> texts(JsonElement list) {
        return list.getAsJsonArray().asList().stream()
                .map(it -> it.isJsonNull() ? null : it.getAsString())
                .toList();
    }

    private static String text(JsonObject item, String name) {
        return item.has(name) ? item.get(name).getAsString() : "";
    }

    private static List<TestResult> toResults(JsonElement items) {
        var results = new ArrayList<TestResult>();
        for (var element : items.getAsJsonArray()) {
            var item = element.getAsJsonObject();
            var seconds = item.has("duration") ? item.get("duration").getAsDouble() : 0;
            results.add(new TestResult(
                    text(item, "suite"),
                    text(item, "name"),
                    outcomeOf(text(item, "outcome")),
                    text(item, "id"),
                    Duration.ofNanos(Math.round(seconds * 1e9)),
                    text(item, "message"),
                    text(item, "details"),
                    item.has("attachments") ? texts(item.get("attachments")) : List.of(),
                    item.has("attempts") ? item.get("attempts").getAsInt() : 1,
                    text(item, "bug_report")));
        }
        return results;
    }

    private static Outcome outcomeOf(String name) {
        return Outcome.valueOf(name.toUpperCase(Locale.ROOT));
    }

    @TestFactory
    Stream<DynamicTest> reports() {
        return cases("reports")
                .map(item -> DynamicTest.dynamicTest(text(item, "name"), () -> {
                    var isStrict = item.has("fail_on_flaky")
                            && item.get("fail_on_flaky").getAsBoolean();
                    var report = new TestReport(text(item, "title"), toResults(item.get("results")), isStrict);
                    assertEquals(item.get("exit_code").getAsInt(), report.exitCode());
                    var markdown = report.toMarkdown()
                            .replaceAll("\\*\\*Reported:\\*\\* .*", "**Reported:** {time}")
                            .replaceAll("(## Environment\n\n)(?:- .*\n?)+", "$1{environment}\n");
                    assertEquals(String.join("\n", texts(item.get("markdown"))), markdown);
                    assertEquals(item.get("junit"), toJson(report.toElement()));
                }));
    }

    private static JsonArray toJson(TestReport.Element element) {
        var array = new JsonArray();
        array.add(element.name());
        var attributes = new JsonObject();
        element.attributes().forEach(attributes::addProperty);
        array.add(attributes);
        if (element.children().isEmpty()) {
            array.add(element.text());
            return array;
        }
        var children = new JsonArray();
        element.children().forEach(it -> children.add(toJson(it)));
        array.add(children);
        return array;
    }

    @TestFactory
    Stream<DynamicTest> budgets() {
        return cases("budgets")
                .map(item -> DynamicTest.dynamicTest(text(item, "message"), () -> {
                    var given = item.getAsJsonObject("budget");
                    var limit = given.get("limit").getAsDouble();
                    var isMinimum =
                            given.has("is_minimum") && given.get("is_minimum").getAsBoolean();
                    var budget = new Budget(text(given, "name"), limit, text(given, "unit"), isMinimum);
                    var measured = item.get("measured").isJsonNull()
                            ? null
                            : Double.valueOf(item.get("measured").getAsString());
                    var result = Budget.check("S", List.of(budget), Collections.singletonMap(budget.name(), measured))
                            .get(0);
                    assertEquals(outcomeOf(text(item, "outcome")), result.outcome());
                    assertEquals(text(item, "message"), result.message());
                }));
    }

    @TestFactory
    Stream<DynamicTest> retries() {
        return cases("retries")
                .map(item -> DynamicTest.dynamicTest(text(item, "name"), () -> {
                    var merged =
                            TestRunner.mergeRetry(toResults(item.get("first")), toResults(item.get("again"))).stream()
                                    .map(it -> Arrays.asList(
                                            it.name(),
                                            it.outcome().text(),
                                            String.valueOf(it.attempts()),
                                            it.message().isEmpty() ? null : it.message()))
                                    .toList();
                    assertEquals(
                            item.getAsJsonArray("merged").asList().stream()
                                    .map(SpecTest::texts)
                                    .toList(),
                            merged);
                }));
    }

    @TestFactory
    Stream<DynamicTest> environments() {
        return cases("environments")
                .map(item -> DynamicTest.dynamicTest(item.toString(), () -> {
                    var variables = new HashMap<String, String>();
                    item.getAsJsonObject("variables")
                            .entrySet()
                            .forEach(it ->
                                    variables.put(it.getKey(), it.getValue().getAsString()));
                    var found = BugReports.describeEnvironment(variables).entrySet().stream()
                            .map(it -> List.of(it.getKey(), it.getValue()))
                            .toList();
                    var end = found.size() - 2;
                    assertEquals(
                            item.getAsJsonArray("lines").asList().stream()
                                    .map(SpecTest::texts)
                                    .toList(),
                            found.subList(0, end));
                    assertEquals(
                            List.of("System", "Runtime"),
                            found.subList(end, end + 2).stream()
                                    .map(it -> it.get(0))
                                    .toList());
                }));
    }

    @Test
    void coverage(@TempDir Path folder) {
        var spec = read("coverage").getAsJsonObject();
        var results = new ArrayList<TestResult>();
        for (var element : spec.getAsJsonArray("tests")) {
            var test = element.getAsJsonObject();
            var evidence = new CoverageEvidence();
            for (var fact : test.getAsJsonArray("facts"))
                evidence.add(texts(fact).get(0), texts(fact).get(1));
            evidence.save(text(test, "id"), folder);
            for (var outcome : texts(test.get("outcomes")))
                results.add(TestResult.passed("S", "T").withId(text(test, "id")).withOutcome(outcomeOf(outcome)));
        }
        var passed = CoverageEvidence.readPassed(folder, results);
        var items = new ArrayList<CoverageItem>();
        for (var wanted : spec.getAsJsonArray("wanted")) {
            var pair = wanted.getAsJsonArray();
            items.addAll(passed.check(pair.get(0).getAsString(), texts(pair.get(1))));
        }
        assertEquals(String.join("\n", texts(spec.get("markdown"))), CoverageItem.toMarkdown(items));
        assertEquals(
                texts(spec.get("failures")),
                CoverageItem.toResults(items).stream()
                        .map(it -> "%s: %s: %s".formatted(it.suite(), it.name(), it.message()))
                        .toList());
    }

    @Test
    void recording() {
        var spec = read("recording").getAsJsonObject();
        var log = new TestLog[1];
        // The listener of this process has started the recording.
        Recording.setEnabled(true);
        Softly.softScope(() -> {
            log[0] = Softly.currentLog().orElseThrow();
            for (var element : spec.getAsJsonArray("actions")) {
                var action = element.getAsJsonObject();
                var times = action.has("times") ? action.get("times").getAsInt() : 1;
                for (var time = 0; time < times; time++) act(action);
            }
            Recording.setEnabled(false);
            act(spec.getAsJsonArray("actions").get(0).getAsJsonObject());
        });
        assertEquals(texts(spec.get("steps")), log[0].steps());
        var report = log[0].bugReport("", "", null);
        var sections = report.substring(report.indexOf("## Waits that failed"), report.indexOf("## Environment"))
                .replaceAll("after [\\d.]+ m?s", "after {time}")
                .replace("IllegalStateException:", "{type}:")
                .strip();
        assertEquals(String.join("\n", texts(spec.get("sections"))), sections);
    }

    private static void act(JsonObject action) {
        if (action.has("send")) {
            var send = action.getAsJsonObject("send");
            var answer = send.getAsJsonObject("answer");
            var body = text(answer, "json").getBytes(StandardCharsets.UTF_8);
            var reply = Reply.of(answer.get("status").getAsInt(), body)
                    .header("Content-Type", "application/json")
                    .header("Content-Length", String.valueOf(body.length));
            new Client("https://shop.test/", it -> it.transport(request -> reply))
                    .request(text(send, "method"), text(send, "path"), it -> {
                        if (send.has("token")) it.header("Authorization", "Bearer " + text(send, "token"));
                    });
            return;
        }
        var end = text(action, "ends");
        var waiter = Waiter.upTo(Duration.ZERO).describedAs(text(action, "wait"));
        try {
            waiter.until(
                    () -> {
                        if (end.equals("stops with an error")) throw new IllegalStateException("broken");
                        return text(action, "value");
                    },
                    value -> end.equals("succeeds"));
        } catch (RuntimeException error) {
            // In the report.
        }
    }
}
