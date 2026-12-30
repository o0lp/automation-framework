using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace Softly.Automation.Execution;

/// <summary>Writes a <see cref="TestReport"/> as Markdown and JUnit XML, with its attachments beside them.</summary>
public static partial class ReportWriter
{
    /// <summary>The name of the Markdown summary.</summary>
    public const string SummaryFileName = "summary.md";

    /// <summary>The name of the JUnit file.</summary>
    public const string JUnitFileName = "junit.xml";

    /// <summary>Writes the summary and the JUnit file, and copies attachments to an <c>attachments</c> folder.</summary>
    /// <param name="report">The report to write.</param>
    /// <param name="directory">The folder to write to. It is created if needed, and files of the same names are replaced.</param>
    public static void Write(TestReport report, string directory)
    {
        ArgumentNullException.ThrowIfNull(report);
        Directory.CreateDirectory(directory);
        var copied = report with { Results = CopyAttachments(report.Results, directory) };
        File.WriteAllText(Path.Combine(directory, SummaryFileName), ToMarkdown(copied));
        ToJUnit(copied).Save(Path.Combine(directory, JUnitFileName));
    }

    /// <summary>Formats a report as Markdown, for example for a pull request or <c>GITHUB_STEP_SUMMARY</c>.</summary>
    /// <param name="report">The report to format.</param>
    /// <returns>The Markdown text.</returns>
    public static string ToMarkdown(TestReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var text = new StringBuilder();
        text.Append("# ").Append(Cell(report.Title)).Append("\n\n");
        text.Append(report.Succeeded ? "**Passed.** " : "**Failed.** ");
        text.Append(CultureInfo.InvariantCulture, $"{report.Count(TestOutcome.Passed)} passed, {report.Count(TestOutcome.Failed)} failed, ");
        text.Append(CultureInfo.InvariantCulture, $"{report.Count(TestOutcome.Flaky)} flaky, {report.Count(TestOutcome.Skipped)} skipped.\n");
        if (report.Results.All(result => result.Outcome == TestOutcome.Skipped))
        {
            text.Append("\nNo test ran.\n");
        }

        AppendProblems(text, report, TestOutcome.Failed, "Failed");
        AppendProblems(text, report, TestOutcome.Flaky, "Flaky (failed, then passed when run again)");

        text.Append("\n## Suites\n\n| Suite | Passed | Failed | Flaky | Skipped | Time |\n|---|---:|---:|---:|---:|---:|\n");
        foreach (var suite in report.Results.GroupBy(result => result.Suite))
        {
            int Count(TestOutcome outcome) => suite.Count(result => result.Outcome == outcome);
            text.Append(CultureInfo.InvariantCulture, $"| {Cell(suite.Key)} | {Count(TestOutcome.Passed)} | {Count(TestOutcome.Failed)} | ");
            text.Append(CultureInfo.InvariantCulture, $"{Count(TestOutcome.Flaky)} | {Count(TestOutcome.Skipped)} | {suite.Sum(result => result.Duration.TotalSeconds):0.0} s |\n");
        }

        var skipped = report.Results.Where(result => result.Outcome == TestOutcome.Skipped).ToList();
        if (skipped.Count > 0)
        {
            text.Append("\n## Skipped\n\n");
            foreach (var result in skipped)
            {
                text.Append("- ").Append(Cell($"{result.Suite}: {result.Name}"));
                text.Append(string.IsNullOrWhiteSpace(result.Message) ? "" : $" ({Cell(result.Message)})").Append('\n');
            }
        }

        var notes = report.Results.Where(result => result.Outcome == TestOutcome.Passed && (result.Message is not null || result.Attachments.Count > 0)).ToList();
        if (notes.Count > 0)
        {
            text.Append("\n## Details of passed checks\n\n");
            foreach (var result in notes)
            {
                text.Append("- ").Append(Cell($"{result.Suite}: {result.Name}"));
                text.Append(result.Message is null ? "" : $": {Cell(result.Message)}");
                AppendLinks(text, result, " ");
                text.Append('\n');
            }
        }

        return text.ToString();
    }

    /// <summary>Formats a report as JUnit XML, which most CI systems can read.</summary>
    /// <param name="report">The report to format.</param>
    /// <returns>The JUnit document.</returns>
    public static XDocument ToJUnit(TestReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var suites = report.Results.GroupBy(result => result.Suite).Select(suite => new XElement(
            "testsuite",
            new XAttribute("name", Clean(suite.Key)),
            Totals([.. suite]),
            suite.Select(TestCase)));
        return new XDocument(new XElement(
            "testsuites", new XAttribute("name", Clean(report.Title)), Totals(report.Results), suites));
    }

    private static XAttribute[] Totals(IReadOnlyList<TestCaseResult> results) =>
    [
        new("tests", results.Count),
        new("failures", results.Count(result => result.Outcome == TestOutcome.Failed)),
        new("skipped", results.Count(result => result.Outcome == TestOutcome.Skipped)),
        new("time", Seconds(results.Sum(result => result.Duration.TotalSeconds))),
    ];

    private static XElement TestCase(TestCaseResult result)
    {
        var element = new XElement(
            "testcase",
            new XAttribute("classname", Clean(result.Suite)),
            new XAttribute("name", Clean(result.Name)),
            new XAttribute("time", Seconds(result.Duration.TotalSeconds)));
        var child = result.Outcome switch
        {
            TestOutcome.Failed => "failure",
            TestOutcome.Flaky => "flakyFailure",
            TestOutcome.Skipped => "skipped",
            _ => null,
        };
        if (child is not null)
        {
            element.Add(new XElement(child, new XAttribute("message", Clean(result.Message ?? "")), Clean(result.Details ?? "")));
        }

        if (result.Attachments.Count > 0)
        {
            element.Add(new XElement("system-out", Clean(string.Join('\n', result.Attachments.Select(file => $"[[ATTACHMENT|{file}]]")))));
        }

        return element;
    }

    private static void AppendProblems(StringBuilder text, TestReport report, TestOutcome outcome, string heading)
    {
        var results = report.Results.Where(result => result.Outcome == outcome).ToList();
        if (results.Count == 0)
        {
            return;
        }

        text.Append("\n## ").Append(heading).Append('\n');
        foreach (var result in results)
        {
            text.Append("\n### ").Append(Cell($"{result.Suite}: {result.Name}")).Append("\n\n");
            if (result.Attempts > 1)
            {
                text.Append(CultureInfo.InvariantCulture, $"Ran {result.Attempts} times.\n\n");
            }

            // A page that shows Markdown, such as the job summary of GitHub, puts a copy button on this block.
            var body = Clean(BugReports.For(result));
            var fence = Fence(body);
            text.Append(fence).Append("markdown\n").Append(body).Append('\n').Append(fence).Append('\n');

            AppendLinks(text, result, "\n");
            text.Append(result.Attachments.Count > 0 ? "\n" : "");
        }
    }

    private static void AppendLinks(StringBuilder text, TestCaseResult result, string before)
    {
        foreach (var file in result.Attachments)
        {
            var target = string.Join('/', file.Replace('\\', '/').Split('/').Select(Uri.EscapeDataString));
            text.Append(before).Append('[').Append(Cell(Path.GetFileName(file))).Append("](").Append(target).Append(')');
        }
    }

    private static List<TestCaseResult> CopyAttachments(IReadOnlyList<TestCaseResult> results, string directory)
    {
        var number = 0;
        return [.. results.Select(result => result.Attachments.Count == 0 ? result : result with { Attachments = [.. result.Attachments.Select(Copy)] })];

        string Copy(string source)
        {
            number++;
            if (!File.Exists(source))
            {
                return $"missing: {Path.GetFileName(source)}";
            }

            var name = string.Create(CultureInfo.InvariantCulture, $"attachments/{number:000}-{Path.GetFileName(source)}");
            Directory.CreateDirectory(Path.Combine(directory, "attachments"));
            File.Copy(source, Path.Combine(directory, name), overwrite: true);
            return name;
        }
    }

    /// <summary>A fence must be longer than any run of backticks in the text.</summary>
    internal static string Fence(string text) => new('`', Math.Max(3, Backticks().Matches(text).Select(match => match.Length + 1).DefaultIfEmpty().Max()));

    private static string Seconds(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    internal static string Cell(string value) => MarkdownSpecial().Replace(LineBreaks().Replace(Clean(value).Trim(), " "), @"\$0");

    /// <summary>Removes characters that XML cannot hold, such as the escape codes in coloured console output.</summary>
    internal static string Clean(string value)
    {
        value = AnsiCodes().Replace(value, "");
        var text = new StringBuilder(value.Length);
        for (var index = 0; index < value.Length; index++)
        {
            if (XmlConvert.IsXmlChar(value[index]))
            {
                text.Append(value[index]);
            } else if (index + 1 < value.Length && XmlConvert.IsXmlSurrogatePair(value[index + 1], value[index]))
            {
                text.Append(value, index++, 2);
            }
        }

        return text.ToString();
    }

    [GeneratedRegex("`{3,}")]
    private static partial Regex Backticks();

    [GeneratedRegex(@"\s*[\r\n]+\s*")]
    private static partial Regex LineBreaks();

    [GeneratedRegex(@"[\\|<>*_`\[\]]")]
    private static partial Regex MarkdownSpecial();

    [GeneratedRegex(@"\x1B\[[0-?]*[ -/]*[@-~]")]
    private static partial Regex AnsiCodes();
}
