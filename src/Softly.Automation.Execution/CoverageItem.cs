using System.Globalization;
using System.Text;

namespace Softly.Automation.Execution;

/// <summary>One thing that should be tested, and whether a passing test did.</summary>
/// <param name="Kind">The kind of thing, such as <c>Pages</c>.</param>
/// <param name="Name">Which one, such as <c>/checkout</c>.</param>
/// <param name="IsCovered">Whether a passing test covers it.</param>
public sealed record CoverageItem(string Kind, string Name, bool IsCovered)
{
    /// <summary>Turns what is not covered into failures, so that a gap shows in the report and in the exit code.</summary>
    /// <param name="items">The items to look at.</param>
    /// <returns>One failed result for each item that is not covered.</returns>
    public static IReadOnlyList<TestCaseResult> ToTestResults(IEnumerable<CoverageItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        return [.. items.Where(item => !item.IsCovered).Select(item => new TestCaseResult("Coverage", $"{item.Kind}: {item.Name}", TestOutcome.Failed) { Message = "No passing test covers this." })];
    }

    /// <summary>Formats the items as Markdown: a table with a line for each kind, and below it what is not covered.</summary>
    /// <param name="items">The items to format.</param>
    /// <returns>The Markdown text.</returns>
    public static string ToMarkdown(IEnumerable<CoverageItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var kinds = items.GroupBy(item => item.Kind).ToList();
        var text = new StringBuilder("## Coverage\n\n| | Covered | Of | |\n|---|---:|---:|---:|\n");
        foreach (var kind in kinds)
        {
            var (covered, all) = (kind.Count(item => item.IsCovered), kind.Count());
            // Rounded down, so that 99.9% never looks like 100%.
            text.Append(CultureInfo.InvariantCulture, $"| {ReportWriter.Cell(kind.Key)} | {covered} | {all} | {Math.Floor(1000m * covered / all) / 10}% |\n");
        }

        foreach (var kind in kinds.Where(kind => kind.Any(item => !item.IsCovered)))
        {
            text.Append("\n### ").Append(ReportWriter.Cell(kind.Key)).Append(" without a passing test\n\n");
            foreach (var item in kind.Where(item => !item.IsCovered))
            {
                text.Append("- ").Append(ReportWriter.Cell(item.Name)).Append('\n');
            }
        }

        return text.ToString();
    }
}
