/** Writes numbers and texts in the same way as the C# version. */

/** Rounded half up, as people do, and without zeros at the end. */
export function formatNumber(value: number, digits = 3, minimumFractionDigits = 0): string {
    if (Number.isNaN(value)) return "NaN";
    if (!Number.isFinite(value)) return value > 0 ? "Infinity" : "-Infinity";
    const format = new Intl.NumberFormat("en", {
        useGrouping: false,
        minimumFractionDigits,
        maximumFractionDigits: digits,
        signDisplay: "negative",
    });
    // As text, because 1.0005 is a little less than that as a number.
    return format.format(value.toPrecision(15) as Intl.StringNumericLiteral);
}

/** Writes milliseconds as seconds with one digit. */
export function formatSeconds(duration: number): string {
    return `${formatNumber(duration / 1000, 1, 1)} s`;
}

/** Writes a text on one line of Markdown, without a meaning of its own. */
export function cell(value: string): string {
    const lines = clean(value)
        .split(/[\r\n]+/)
        .map((line) => line.trim());
    return lines
        .filter(Boolean)
        .join(" ")
        .replace(/[\\|<>*_`[\]]/g, "\\$&");
}

const ANSI_CODE = /\x1B\[[0-?]*[ -/]*[@-~]/g;
const NOT_XML = /[^\t\n\r\x20-\uD7FF\uE000-\uFFFD\u{10000}-\u{10FFFF}]/gu;

/** Removes what XML cannot hold, such as the escape codes in colored console output. */
export function clean(value: string): string {
    return value.replace(ANSI_CODE, "").replace(NOT_XML, "");
}

/** A fence must be longer than any run of backticks in the text. */
export function fence(text: string): string {
    const longest = Math.max(2, ...(text.match(/`{3,}/g) ?? []).map((run) => run.length));
    return "`".repeat(longest + 1);
}

export function lastPart(path: string): string {
    return path.replace(/^.*[\\/]/s, "");
}

export function groupBy<T>(items: Iterable<T>, key: (item: T) => string): Map<string, T[]> {
    return Map.groupBy(items, key);
}
