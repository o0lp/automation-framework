package com.o0lp.automation;

import java.nio.file.Files;
import java.nio.file.Path;
import java.time.Instant;
import java.time.ZoneOffset;
import java.time.format.DateTimeFormatter;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Optional;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/** Finds the bug report that a test wrote, or makes one, so that every failure can be pasted as it is. */
final class BugReports {
    /** The lines that Softly puts around a report. */
    static final String START = "===== BUG REPORT: copy everything below this line =====";

    static final String END = "===== END OF BUG REPORT =====";

    private static final int MAX_TITLE_LENGTH = 150;
    private static final DateTimeFormatter TIME =
            DateTimeFormatter.ofPattern("uuuu-MM-dd HH:mm:ss").withZone(ZoneOffset.UTC);

    private BugReports() {}

    /** Finds a report between its lines. Without the last one, the output was cut, so it is no report. */
    static Optional<String> find(String text) {
        var start = text.indexOf(START);
        var end = start < 0 ? -1 : text.indexOf(END, start);
        if (end < 0) return Optional.empty();
        return Optional.of(Texts.trimLines(text.substring(start + START.length(), end)))
                .filter(it -> !it.isEmpty());
    }

    static String of(TestResult result) {
        if (!result.bugReport().isBlank()) return Texts.trimLines(result.bugReport());
        var id = result.id();
        var message = Texts.trimLines(Texts.clean(result.message()));
        var details = Texts.clean(result.details()).replace("\r\n", "\n").stripTrailing();
        var root = findRoot(Path.of("").toAbsolutePath());
        // A full path says nothing to somebody else, and can hold the name of a person.
        if (root.isPresent()) details = details.replace(root.get(), "");
        var title = Texts.oneLine("%s: %s: %s"
                .formatted(
                        shortName(result.suite()),
                        Texts.clean(result.name()),
                        message.isEmpty() ? "failed without a message" : Texts.firstLine(message)));
        if (title.length() > MAX_TITLE_LENGTH)
            title = title.substring(0, MAX_TITLE_LENGTH).stripTrailing() + "...";
        var body = Stream.of(message, details).filter(it -> !it.isEmpty()).collect(Collectors.joining("\n\n"));
        var fence = Texts.fence(body);
        var text = new StringBuilder("# ").append(title);
        text.append("\n\n- **Test:** ").append(code(id.isEmpty() ? result.suite() + ": " + result.name() : id));
        text.append("\n- **Reported:** ").append(TIME.format(Instant.now())).append(" UTC");
        if (result.outcome() == Outcome.FLAKY)
            text.append("\n- **Flaky:** the test failed, and passed when it was run again");
        text.append("\n\n## Steps to reproduce\n\n1. Run ")
                .append(code(id.isEmpty() ? result.name() : id))
                .append(". It took ")
                .append(Texts.formatSeconds(result.duration()))
                .append(".\n\n## Expected result\n\nIt passes.\n\n## Actual result\n\n");
        if (body.isEmpty()) text.append("It failed without a message.");
        else text.append(fence).append("text\n").append(body).append('\n').append(fence);
        text.append("\n\n## Environment\n\n");
        text.append(describeEnvironment(System.getenv()).entrySet().stream()
                .map(it -> "- **%s:** %s".formatted(it.getKey(), it.getValue()))
                .collect(Collectors.joining("\n")));
        if (!result.attachments().isEmpty())
            text.append("\n\n## Files attached to the test result\n\n")
                    .append(result.attachments().stream()
                            .map(it -> "- " + code(Texts.lastPart(it)))
                            .collect(Collectors.joining("\n")));
        return text.toString();
    }

    /** Where the run took place, from the variables that each CI system documents. */
    static Map<String, String> describeEnvironment(Map<String, String> variables) {
        var lines = new LinkedHashMap<String, String>();
        lines.put("Repository", first(variables, "GITHUB_REPOSITORY", "BUILD_REPOSITORY_NAME", "CI_PROJECT_PATH"));
        lines.put(
                "Branch",
                first(
                        variables,
                        "GITHUB_HEAD_REF",
                        "GITHUB_REF_NAME",
                        "BUILD_SOURCEBRANCHNAME",
                        "CI_COMMIT_REF_NAME",
                        "BRANCH_NAME"));
        lines.put("Commit", first(variables, "GITHUB_SHA", "BUILD_SOURCEVERSION", "CI_COMMIT_SHA", "GIT_COMMIT"));
        lines.put("Build", describeBuild(variables));
        lines.put(
                "System",
                "%s %s, %s"
                        .formatted(
                                System.getProperty("os.name"),
                                System.getProperty("os.version"),
                                System.getProperty("os.arch")));
        lines.put("Runtime", "Java " + System.getProperty("java.version"));
        lines.values().removeIf(String::isEmpty);
        return lines;
    }

    private static String describeBuild(Map<String, String> variables) {
        var github = Stream.of("GITHUB_SERVER_URL", "GITHUB_REPOSITORY", "GITHUB_RUN_ID")
                .map(it -> first(variables, it))
                .toList();
        if (!github.contains("")) return "%s/%s/actions/runs/%s".formatted(github.toArray());
        var azure = Stream.of("SYSTEM_COLLECTIONURI", "SYSTEM_TEAMPROJECT", "BUILD_BUILDID")
                .map(it -> first(variables, it).replace(" ", "%20"))
                .toList();
        if (!azure.contains("")) return "%s%s/_build/results?buildId=%s".formatted(azure.toArray());
        return first(variables, "CI_JOB_URL", "BUILD_URL");
    }

    private static String first(Map<String, String> variables, String... names) {
        return Stream.of(names)
                .map(it -> variables.getOrDefault(it, "").strip())
                .filter(it -> !it.isEmpty())
                .findFirst()
                .orElse("");
    }

    /** The folder of the repository, with the separator at its end. In a worktree, .git is a file. */
    static Optional<String> findRoot(Path folder) {
        for (var parent = folder; parent != null; parent = parent.getParent()) {
            if (!Files.exists(parent.resolve(".git"))) continue;
            var separator = parent.getFileSystem().getSeparator();
            return Optional.of(parent.toString().endsWith(separator) ? parent.toString() : parent + separator);
        }
        return Optional.empty();
    }

    /** Keeps the last part of "shop.CartTest". */
    private static String shortName(String suite) {
        return suite.contains(" ") ? suite : suite.substring(suite.lastIndexOf('.') + 1);
    }

    private static String code(String value) {
        return "`" + Texts.oneLine(Texts.clean(value)).replace("`", "'") + "`";
    }
}
