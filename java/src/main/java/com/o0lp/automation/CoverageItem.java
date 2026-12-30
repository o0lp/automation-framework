package com.o0lp.automation;

import java.util.LinkedHashMap;
import java.util.List;
import java.util.stream.Collectors;

/**
 * One thing that should be tested, and whether a passing test did.
 *
 * @param kind such as {@code Pages}
 * @param name such as {@code /checkout}
 * @param isCovered whether a passing test did it
 */
public record CoverageItem(String kind, String name, boolean isCovered) {
    /**
     * Turns what is not covered into failures, so that a gap shows in the report and in the exit code.
     *
     * @param items what {@link CoverageEvidence#check} returned
     * @return a failure for each gap
     */
    public static List<TestResult> toResults(List<CoverageItem> items) {
        return items.stream()
                .filter(it -> !it.isCovered)
                .map(it -> TestResult.failed("Coverage", it.kind + ": " + it.name, "No passing test covers this."))
                .toList();
    }

    /**
     * Formats the items as a table with a line for each kind, and below it what is not covered.
     *
     * @param items what {@link CoverageEvidence#check} returned
     * @return the Markdown
     */
    public static String toMarkdown(List<CoverageItem> items) {
        var kinds = items.stream()
                .collect(Collectors.groupingBy(CoverageItem::kind, LinkedHashMap::new, Collectors.toList()));
        var text = new StringBuilder("## Coverage\n\n| | Covered | Of | |\n|---|---:|---:|---:|\n");
        kinds.forEach((kind, all) -> {
            var covered = all.stream().filter(CoverageItem::isCovered).count();
            // Rounded down, so that 99.9% never looks like 100%.
            var share = Texts.formatNumber(1000 * covered / all.size() / 10.0);
            text.append("| %s | %d | %d | %s%% |\n".formatted(Texts.cell(kind), covered, all.size(), share));
        });
        kinds.forEach((kind, all) -> {
            var missing = all.stream()
                    .filter(it -> !it.isCovered)
                    .map(it -> "- " + Texts.cell(it.name) + "\n")
                    .collect(Collectors.joining());
            if (!missing.isEmpty())
                text.append("\n### %s without a passing test\n\n%s".formatted(Texts.cell(kind), missing));
        });
        return text.toString();
    }
}
