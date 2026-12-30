package com.o0lp.automation;

import java.io.IOException;
import java.io.UncheckedIOException;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.StandardCopyOption;
import java.time.Duration;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * Results merged from any number of test runs, programs and budgets. The texts are in spec/.
 *
 * @param title the title of the report
 * @param results every result
 * @param failOnFlaky whether a flaky test makes the whole report fail. Flaky tests are listed either way.
 */
public record TestReport(String title, List<TestResult> results, boolean failOnFlaky) {
    private static final List<Outcome> ORDER = List.of(Outcome.PASSED, Outcome.FAILED, Outcome.FLAKY, Outcome.SKIPPED);

    /** Copies the list. */
    public TestReport {
        results = List.copyOf(results);
    }

    /**
     * Makes a report in which a flaky test doesn't fail.
     *
     * @param title the title of the report
     * @param results every result
     */
    public TestReport(String title, List<TestResult> results) {
        this(title, results, false);
    }

    /**
     * How many results ended in one way.
     *
     * @param outcome the way
     * @return the number
     */
    public int count(Outcome outcome) {
        return of(outcome).size();
    }

    private List<TestResult> of(Outcome outcome) {
        return results.stream().filter(it -> it.outcome() == outcome).toList();
    }

    /**
     * Whether something ran and nothing failed. A report in which no test ran is not a success.
     *
     * @return true for a success
     */
    public boolean succeeded() {
        return count(Outcome.FAILED) == 0
                && !(failOnFlaky && count(Outcome.FLAKY) > 0)
                && count(Outcome.SKIPPED) < results.size();
    }

    /**
     * The code for {@code System.exit}.
     *
     * @return 0 for success, otherwise 1
     */
    public int exitCode() {
        return succeeded() ? 0 : 1;
    }

    /**
     * Writes {@code summary.md} and {@code junit.xml}, and copies attachments to an {@code attachments} folder.
     *
     * @param directory the folder
     */
    public void write(Path directory) {
        try {
            Files.createDirectories(directory);
            var copied = new TestReport(title, copyAttachments(directory), failOnFlaky);
            Files.writeString(directory.resolve("summary.md"), copied.toMarkdown());
            Files.writeString(directory.resolve("junit.xml"), copied.toJUnit());
        } catch (IOException error) {
            throw new UncheckedIOException(error);
        }
    }

    private List<TestResult> copyAttachments(Path folder) throws IOException {
        var count = 0;
        var copied = new ArrayList<TestResult>();
        for (var result : results) {
            var files = new ArrayList<String>();
            for (var source : result.attachments()) {
                var name = "%03d-%s".formatted(++count, Texts.lastPart(source));
                if (!Files.isRegularFile(Path.of(source))) {
                    files.add("missing: " + Texts.lastPart(source));
                    continue;
                }
                Files.createDirectories(folder.resolve("attachments"));
                Files.copy(
                        Path.of(source),
                        folder.resolve("attachments").resolve(name),
                        StandardCopyOption.REPLACE_EXISTING);
                files.add("attachments/" + name);
            }
            copied.add(result.withAttachments(files));
        }
        return copied;
    }

    /**
     * Formats the report for a pull request or {@code GITHUB_STEP_SUMMARY}.
     *
     * @return the Markdown
     */
    public String toMarkdown() {
        var counts = ORDER.stream().map(it -> count(it) + " " + it.text()).collect(Collectors.joining(", "));
        var text = new StringBuilder(
                "# %s\n\n**%s.** %s.\n".formatted(Texts.cell(title), succeeded() ? "Passed" : "Failed", counts));
        if (count(Outcome.SKIPPED) == results.size()) text.append("\nNo test ran.\n");
        addProblems(text, Outcome.FAILED, "Failed");
        addProblems(text, Outcome.FLAKY, "Flaky (failed, then passed when run again)");
        text.append("\n## Suites\n\n| Suite | Passed | Failed | Flaky | Skipped | Time |\n");
        text.append("|---|---:|---:|---:|---:|---:|\n");
        suites().forEach((name, suite) -> {
            var part = new TestReport(name, suite);
            var numbers = ORDER.stream().map(it -> part.count(it) + " | ").collect(Collectors.joining());
            text.append("| %s | %s%s |\n".formatted(Texts.cell(name), numbers, Texts.formatSeconds(part.totalTime())));
        });
        var skipped = of(Outcome.SKIPPED);
        if (!skipped.isEmpty()) {
            text.append("\n## Skipped\n\n");
            for (var result : skipped) {
                var reason = Texts.cell(result.message());
                text.append("- %s%s\n".formatted(fullName(result), reason.isEmpty() ? "" : " (" + reason + ")"));
            }
        }
        var notes = of(Outcome.PASSED).stream()
                .filter(it -> !it.message().isEmpty() || !it.attachments().isEmpty())
                .toList();
        if (!notes.isEmpty()) {
            text.append("\n## Details of passed checks\n\n");
            for (var result : notes) {
                var message = result.message().isEmpty() ? "" : ": " + Texts.cell(result.message());
                text.append("- %s%s%s\n".formatted(fullName(result), message, links(result, " ")));
            }
        }
        return text.toString();
    }

    private Map<String, List<TestResult>> suites() {
        return results.stream()
                .collect(Collectors.groupingBy(TestResult::suite, LinkedHashMap::new, Collectors.toList()));
    }

    private Duration totalTime() {
        return results.stream().map(TestResult::duration).reduce(Duration.ZERO, Duration::plus);
    }

    private void addProblems(StringBuilder text, Outcome outcome, String heading) {
        var problems = of(outcome);
        if (!problems.isEmpty()) text.append("\n## ").append(heading).append('\n');
        for (var result : problems) {
            text.append("\n### ").append(fullName(result)).append("\n\n");
            if (result.attempts() > 1) text.append("Ran %d times.\n\n".formatted(result.attempts()));
            // A page that shows Markdown, such as the job summary of GitHub, puts a copy button on this block.
            var body = Texts.clean(BugReports.of(result));
            var fence = Texts.fence(body);
            text.append(fence)
                    .append("markdown\n")
                    .append(body)
                    .append('\n')
                    .append(fence)
                    .append('\n');
            text.append(links(result, "\n"));
            if (!result.attachments().isEmpty()) text.append('\n');
        }
    }

    private static String fullName(TestResult result) {
        return Texts.cell(result.suite() + ": " + result.name());
    }

    private static String links(TestResult result, String before) {
        return result.attachments().stream()
                .map(it -> it.replace('\\', '/').split("/"))
                .map(parts -> "%s[%s](%s)"
                        .formatted(
                                before,
                                Texts.cell(parts[parts.length - 1]),
                                Arrays.stream(parts).map(TestReport::encode).collect(Collectors.joining("/"))))
                .collect(Collectors.joining());
    }

    private static String encode(String part) {
        return URLEncoder.encode(part, StandardCharsets.UTF_8)
                .replace("+", "%20")
                .replace("*", "%2A")
                .replace("%7E", "~");
    }

    /**
     * Formats the report as JUnit XML, which most CI systems can read.
     *
     * @return the XML
     */
    public String toJUnit() {
        return "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + toElement().write() + "\n";
    }

    /** An element has a text or children, never both. */
    record Element(String name, Map<String, String> attributes, String text, List<Element> children) {
        String write() {
            var tag = new StringBuilder(name);
            attributes.forEach((key, value) -> tag.append(' ')
                    .append(key)
                    .append("=\"")
                    // A reader of XML would make spaces of the line ends in an attribute.
                    .append(escape(value).replace("\n", "&#10;").replace("\t", "&#9;"))
                    .append('"'));
            var inside = escape(text) + children.stream().map(Element::write).collect(Collectors.joining());
            return inside.isEmpty() ? "<" + tag + " />" : "<%s>%s</%s>".formatted(tag, inside, name);
        }

        private static String escape(String text) {
            return text.replace("&", "&amp;")
                    .replace("<", "&lt;")
                    .replace(">", "&gt;")
                    .replace("\"", "&quot;")
                    .replace("\r", "&#13;");
        }
    }

    Element toElement() {
        var suites = new ArrayList<Element>();
        suites().forEach((name, suite) -> {
            var cases = suite.stream().map(TestReport::toTestCase).toList();
            suites.add(new Element("testsuite", new TestReport(name, suite).totals(), "", cases));
        });
        return new Element("testsuites", totals(), "", suites);
    }

    private Map<String, String> totals() {
        var totals = new LinkedHashMap<String, String>();
        totals.put("name", Texts.clean(title));
        totals.put("tests", String.valueOf(results.size()));
        totals.put("failures", String.valueOf(count(Outcome.FAILED)));
        totals.put("skipped", String.valueOf(count(Outcome.SKIPPED)));
        totals.put("time", Texts.formatNumber(Texts.seconds(totalTime())));
        return totals;
    }

    private static Element toTestCase(TestResult result) {
        var children = new ArrayList<Element>();
        var tag = switch (result.outcome()) {
            case FAILED -> "failure";
            case FLAKY -> "flakyFailure";
            case SKIPPED -> "skipped";
            case PASSED -> "";
        };
        if (!tag.isEmpty())
            children.add(new Element(
                    tag, Map.of("message", Texts.clean(result.message())), Texts.clean(result.details()), List.of()));
        if (!result.attachments().isEmpty()) {
            var files = result.attachments().stream()
                    .map(it -> "[[ATTACHMENT|%s]]".formatted(it))
                    .collect(Collectors.joining("\n"));
            children.add(new Element("system-out", Map.of(), Texts.clean(files), List.of()));
        }
        var about = new LinkedHashMap<String, String>();
        about.put("classname", Texts.clean(result.suite()));
        about.put("name", Texts.clean(result.name()));
        about.put("time", Texts.formatNumber(Texts.seconds(result.duration())));
        return new Element("testcase", about, "", children);
    }
}
