package com.o0lp.automation;

import java.math.BigDecimal;
import java.math.MathContext;
import java.math.RoundingMode;
import java.time.Duration;
import java.util.Arrays;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/** Writes numbers and texts in the same way as the C# version. */
final class Texts {
    private static final Pattern ANSI_CODE = Pattern.compile("\\x1B\\[[0-?]*[ -/]*[@-~]");
    private static final Pattern NOT_XML =
            Pattern.compile("[^\\t\\n\\r\\x20-\\uD7FF\\uE000-\\uFFFD\\x{10000}-\\x{10FFFF}]");
    private static final Pattern BACKTICKS = Pattern.compile("`{3,}");

    private Texts() {}

    /** Rounded half up, as people do, and without zeros at the end. */
    static String formatNumber(double value) {
        if (Double.isNaN(value) || Double.isInfinite(value)) return Double.toString(value);
        var number = round(value, 3).stripTrailingZeros();
        return number.signum() == 0 ? "0" : number.toPlainString();
    }

    static String formatSeconds(Duration duration) {
        return round(seconds(duration), 1).toPlainString() + " s";
    }

    static double seconds(Duration duration) {
        return duration.toNanos() / 1e9;
    }

    private static BigDecimal round(double value, int digits) {
        // With 15 digits first, because 1.0005 is a little less than that as a number.
        return new BigDecimal(value).round(new MathContext(15)).setScale(digits, RoundingMode.HALF_UP);
    }

    /** Writes a text on one line of Markdown, without a meaning of its own. */
    static String cell(String value) {
        return Arrays.stream(clean(value).split("[\\r\\n]+"))
                .map(String::strip)
                .filter(it -> !it.isEmpty())
                .collect(Collectors.joining(" "))
                .replaceAll("[\\\\|<>*_`\\[\\]]", "\\\\$0");
    }

    /** Removes what XML can't hold, such as the escape codes in colored console output. */
    static String clean(String value) {
        return NOT_XML.matcher(ANSI_CODE.matcher(value).replaceAll("")).replaceAll("");
    }

    /** A fence must be longer than any run of backticks in the text. */
    static String fence(String text) {
        var longest = BACKTICKS
                .matcher(text)
                .results()
                .mapToInt(it -> it.group().length())
                .max();
        return "`".repeat(longest.orElse(2) + 1);
    }

    static String lastPart(String path) {
        return path.replaceFirst("(?s)^.*[\\\\/]", "");
    }

    static String trimLines(String text) {
        return text.replaceAll("\\r\\n?", "\n").strip();
    }

    static String oneLine(String text) {
        return text.replaceAll("[\\r\\n]+", " ");
    }

    static String firstLine(String text) {
        return text.lines().findFirst().orElse("");
    }
}
