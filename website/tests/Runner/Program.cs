using Softly.Automation.Execution;
using WebsiteTests.Suites.Support;

// Runs one of the two suites, and fails when a test fails or a part of the website has no test.
if (args is not [var suite] || suite is not ("smoke" or "regression"))
{
    await Console.Error.WriteLineAsync("Usage: dotnet run --project Runner -- smoke|regression");
    return 2;
}

var results = Path.GetFullPath(Path.Combine("results", suite));
var evidence = Path.Combine(results, "evidence");
CoverageEvidence.Clear(evidence);

IReadOnlyList<string> pages;
try
{
    pages = await Site.PagesAsync();
} catch (Exception problem) when (problem is HttpRequestException or TaskCanceledException)
{
    await Console.Error.WriteLineAsync($"{Site.BaseUrl} doesn't answer: {problem.Message}");
    return 2;
}

// Both projects build into bin/<configuration>/<framework>.
var output = new DirectoryInfo(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory));
var suites = Path.Combine(output.Parent!.Parent!.Parent!.Parent!.FullName, "Suites", "bin", output.Parent.Name, output.Name, "WebsiteTests.Suites.dll");

Console.WriteLine($"Running {suite} against {Site.BaseUrl}");
var cases = await DotNetTestRunner.RunAsync(new(suites, results)
{
    Retries = 1,
    Timeout = TimeSpan.FromMinutes(15),
    Select = name => suite == "regression" || name.StartsWith("WebsiteTests.Suites.Smoke.", StringComparison.Ordinal),
    Environment = new Dictionary<string, string?> { [CoverageEvidence.DirectoryVariable] = evidence },
});

var covered = CoverageEvidence.ReadPassed(evidence, cases);
List<CoverageItem> items = [.. covered.Check("Pages", pages)];
if (suite == "regression")
{
    // A test reads the controls from each page. The pages above prove that it ran.
    items.AddRange(covered.Check("Controls", covered.Names("Controls on the pages")));
}

var report = new TestReport($"Website {suite}", [.. cases, .. CoverageItem.ToTestResults(items)]);
ReportWriter.Write(report, results);
var coverage = CoverageItem.ToMarkdown(items);
await File.WriteAllTextAsync(Path.Combine(results, "coverage.md"), coverage);

Console.WriteLine(ReportWriter.ToMarkdown(report));
Console.WriteLine(coverage);
return report.ExitCode;
