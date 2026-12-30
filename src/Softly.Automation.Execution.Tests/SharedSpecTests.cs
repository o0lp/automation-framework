using NUnit.Framework;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Softly.Automation.Execution.Tests;

/// <summary>Runs the cases in the spec folder, which Softly.Automation of every language must pass.</summary>
public sealed class SharedSpecTests
{
    [TestCaseSource(nameof(Cases), ["reports.json"])]
    public void AReportIsWrittenAsDescribed(JsonElement item)
    {
        var report = new TestReport(item.GetProperty("title").GetString()!, Results(item.GetProperty("results")))
        {
            FailOnFlaky = item.TryGetProperty("fail_on_flaky", out var flaky) && flaky.GetBoolean(),
        };

        var markdown = Regex.Replace(ReportWriter.ToMarkdown(report), @"\*\*Reported:\*\* .*", "**Reported:** {time}");
        markdown = Regex.Replace(markdown, @"(## Environment\n\n)(?:- .*\n?)+", "$1{environment}\n");
        Assert.Multiple(() =>
        {
            Assert.That(report.ExitCode, Is.EqualTo(item.GetProperty("exit_code").GetInt32()));
            Assert.That(markdown, Is.EqualTo(Lines(item.GetProperty("markdown"))));
            Assert.That(JsonSerializer.Serialize(Tree(ReportWriter.ToJUnit(report).Root!)), Is.EqualTo(JsonSerializer.Serialize(item.GetProperty("junit"))));
        });
    }

    [TestCaseSource(nameof(Cases), ["budgets.json"])]
    public void ABudgetIsCheckedAsDescribed(JsonElement item)
    {
        var limit = item.GetProperty("budget");
        var budget = new Budget(limit.GetProperty("name").GetString()!, limit.GetProperty("limit").GetDouble(), Text(limit, "unit") ?? "")
        {
            IsMinimum = limit.TryGetProperty("is_minimum", out _),
        };
        var measured = item.GetProperty("measured");
        var measurements = new Dictionary<string, double>();
        if (measured.ValueKind != JsonValueKind.Null)
        {
            measurements[budget.Name] = measured.ValueKind == JsonValueKind.String ? double.NaN : measured.GetDouble();
        }

        var result = Budget.Check("S", [budget], measurements).Single();

        Assert.That((result.Outcome, result.Message), Is.EqualTo((Outcome(item.GetProperty("outcome")), item.GetProperty("message").GetString())));
    }

    [Test]
    public void CoverageIsCountedAsDescribed()
    {
        var item = Read("coverage.json");
        var directory = Directory.CreateTempSubdirectory("evidence-").FullName;
        try
        {
            var results = new List<TestCaseResult>();
            foreach (var test in item.GetProperty("tests").EnumerateArray())
            {
                var id = test.GetProperty("id").GetString()!;
                var evidence = new CoverageEvidence();
                foreach (var fact in test.GetProperty("facts").EnumerateArray())
                {
                    evidence.Add(fact[0].GetString()!, fact[1].GetString()!);
                }

                evidence.Save(id, directory: directory);
                results.AddRange(test.GetProperty("outcomes").EnumerateArray().Select(outcome => new TestCaseResult("S", "T", Outcome(outcome)) { Id = id }));
            }

            var passed = CoverageEvidence.ReadPassed(directory, results);
            var items = item.GetProperty("wanted").EnumerateArray()
                .SelectMany(wanted => passed.Check(wanted[0].GetString()!, wanted[1].EnumerateArray().Select(name => name.GetString()!))).ToList();
            Assert.Multiple(() =>
            {
                Assert.That(CoverageItem.ToMarkdown(items), Is.EqualTo(Lines(item.GetProperty("markdown"))));
                Assert.That(string.Join('\n', CoverageItem.ToTestResults(items).Select(result => $"{result.Suite}: {result.Name}: {result.Message}")), Is.EqualTo(Lines(item.GetProperty("failures"))));
            });
        } finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [TestCaseSource(nameof(Cases), ["environments.json"])]
    public void ThePipelineIsDescribed(JsonElement item)
    {
        var lines = BugReports.Environments(name => Text(item.GetProperty("variables"), name));

        Assert.That(JsonSerializer.Serialize(lines.SkipLast(2).Select(line => new[] { line.Name, line.Value })), Is.EqualTo(JsonSerializer.Serialize(item.GetProperty("lines"))));
    }

    [TestCaseSource(nameof(Cases), ["retries.json"])]
    public void ARetryIsMergedAsDescribed(JsonElement item)
    {
        var merged = DotNetTestRunner.MergeRetry(Results(item.GetProperty("first")), Results(item.GetProperty("again")));

        var actual = merged.Select(result => new object?[] { result.Name, result.Outcome.ToString().ToLowerInvariant(), result.Attempts, result.Message });
        Assert.That(JsonSerializer.Serialize(actual), Is.EqualTo(JsonSerializer.Serialize(item.GetProperty("merged"))));
    }

    private static IEnumerable<TestCaseData> Cases(string file) => Read(file).EnumerateArray()
        .Select((item, index) => new TestCaseData(item).SetArgDisplayNames(Text(item, "name") ?? index.ToString(CultureInfo.InvariantCulture)));

    private static JsonElement Read(string file)
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var path = Path.Combine(folder.FullName, "spec", file);
            if (File.Exists(path))
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                return document.RootElement.Clone();
            }
        }

        throw new FileNotFoundException($"spec/{file} was not found above {AppContext.BaseDirectory}.");
    }

    private static List<TestCaseResult> Results(JsonElement items) =>
        [.. items.EnumerateArray().Select(item => new TestCaseResult(Text(item, "suite")!, Text(item, "name")!, Outcome(item.GetProperty("outcome")))
        {
            Id = Text(item, "id"),
            Message = Text(item, "message"),
            Details = Text(item, "details"),
            BugReport = Text(item, "bug_report"),
            Duration = TimeSpan.FromSeconds(item.TryGetProperty("duration", out var duration) ? duration.GetDouble() : 0),
            Attempts = item.TryGetProperty("attempts", out var attempts) ? attempts.GetInt32() : 1,
            Attachments = item.TryGetProperty("attachments", out var files) ? [.. files.EnumerateArray().Select(file => file.GetString()!)] : [],
        })];

    private static TestOutcome Outcome(JsonElement value) => Enum.Parse<TestOutcome>(value.GetString()!, ignoreCase: true);

    private static string? Text(JsonElement item, string name) => item.TryGetProperty(name, out var value) ? value.GetString() : null;

    private static string Lines(JsonElement lines) => string.Join('\n', lines.EnumerateArray().Select(line => line.GetString()));

    /// <summary>An element as [name, attributes, text or children].</summary>
    private static object[] Tree(XElement element) =>
    [
        element.Name.LocalName,
        element.Attributes().ToDictionary(attribute => attribute.Name.LocalName, attribute => attribute.Value),
        element.HasElements ? element.Elements().Select(Tree).ToArray() : element.Value,
    ];
}
