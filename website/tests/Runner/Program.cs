using Softly.Automation.Execution;
using WebsiteTests.Suites.Support;

// Runs one of the two suites in one browser, and fails when a test fails or a part of the website has no test.
var browser = args.ElementAtOrDefault(1) ?? "chromium";
if (args is not [var suite, .. { Length: <= 1 }] || suite is not ("smoke" or "regression") || browser is not ("chromium" or "firefox" or "webkit"))
{
    await Console.Error.WriteLineAsync("Usage: dotnet run --project Runner -- smoke|regression [chromium|firefox|webkit]");
    return 2;
}

var results = Path.GetFullPath(Path.Combine("results", browser, suite));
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

Console.WriteLine($"Running {suite} in {browser} against {Site.BaseUrl}");
var cases = await DotNetTestRunner.RunAsync(new(suites, results)
{
    Retries = 1,
    Timeout = TimeSpan.FromMinutes(15),
    Select = name => suite == "regression" || name.StartsWith("WebsiteTests.Suites.Smoke.", StringComparison.Ordinal),
    Environment = new Dictionary<string, string?> { [CoverageEvidence.DirectoryVariable] = evidence, ["SITE_BROWSER"] = browser },
});

var covered = CoverageEvidence.ReadPassed(evidence, cases);
List<CoverageItem> items = [.. covered.Check("Pages", pages)];
if (suite == "regression")
{
    // A test reads the controls from each page. The pages above prove that it ran.
    items.AddRange(covered.Check("Controls", covered.Names("Controls on the pages")));
}

var report = new TestReport($"Website {suite} in {browser}", [.. cases, .. CoverageItem.ToTestResults(items)]);
ReportWriter.Write(report, results);
var coverage = CoverageItem.ToMarkdown(items);
await File.WriteAllTextAsync(Path.Combine(results, "coverage.md"), coverage);

Console.WriteLine(ReportWriter.ToMarkdown(report));
Console.WriteLine(coverage);
return report.ExitCode;
