using NUnit.Framework;

namespace Softly.Automation.Execution.Tests;

// Each test starts real test processes on the sample tests, so these are slower than the rest.
[Parallelizable(ParallelScope.Children)]
public sealed class DotNetTestRunnerTests
{
    [Test]
    public async Task RunsEveryTestOnceAcrossProcesses()
    {
        var results = await RunAsync(name => name.StartsWith(Suite, StringComparison.Ordinal) && !Named(name, "Crashes", "Hangs", "Fails", "FailsOnce"), processes: 3);

        Assert.Multiple(() =>
        {
            Assert.That(results.Select(result => result.Id), Is.Unique);
            Assert.That(results.Count(result => result.Outcome == TestOutcome.Passed), Is.EqualTo(5));
            Assert.That(results.Where(result => result.Outcome == TestOutcome.Skipped).Select(result => result.Id!.Split('.')[^1]),
                Is.EquivalentTo(new[] { "OnlyByRequest", "Ignored" }));
            var file = results.Single(result => result.Name == "Attaches").Attachments.Single();
            Assert.That(File.ReadAllText(file), Is.EqualTo("attached"));
        });
    }

    [Test]
    public async Task RunsAnExplicitTestWhenOnlyThatIsSelected()
    {
        var results = await RunAsync(name => Named(name, "OnlyByRequest"));

        Assert.That(results.Single().Message, Does.Contain("an explicit test ran"));
    }

    [Test]
    public async Task RunsOnlyFailedTestsAgainAndReportsFlakyOnes()
    {
        var results = await RunAsync(name => Named(name, "Passes", "Fails", "FailsOnce"), retries: 2);

        var byName = results.ToDictionary(result => result.Name);
        Assert.Multiple(() =>
        {
            Assert.That(results, Has.Count.EqualTo(3));
            Assert.That((byName["Passes"].Outcome, byName["Passes"].Attempts), Is.EqualTo((TestOutcome.Passed, 1)));
            Assert.That((byName["Fails"].Outcome, byName["Fails"].Attempts), Is.EqualTo((TestOutcome.Failed, 3)));
            Assert.That((byName["FailsOnce"].Outcome, byName["FailsOnce"].Attempts), Is.EqualTo((TestOutcome.Flaky, 2)));
            Assert.That(byName["FailsOnce"].Message, Does.Contain("failed the first time"));
        });
    }

    [Test]
    public async Task TheReportShowsTheBugReportOfEachFailure()
    {
        var results = await RunAsync(name => Named(name, "Fails") || name.EndsWith("WithABugReport", StringComparison.Ordinal));

        var markdown = ReportWriter.ToMarkdown(new("R", results));
        var byName = results.ToDictionary(result => result.Name);
        var failed = byName["FailsWithABugReport"].BugReport;
        Assert.Multiple(() =>
        {
            Assert.That(failed, Does.StartWith("# SoftlySampleTests.FailsWithABugReport: the order is accepted (expected "));
            Assert.That(failed, Does.Contain("2. Wait for order 42 to ship. This times out.\n"));
            Assert.That(failed, Does.Contain("Last value: {\"status\":\"Packed\"}"));
            Assert.That(failed, Does.Contain("curl 'https://shop.test/orders'"));
            Assert.That(failed, Does.Contain("{\"error\":\"no stock\"}"));
            Assert.That(failed, Does.Not.Contain("hidden-"));
            Assert.That(byName["ThrowsWithABugReport"].BugReport, Does.Contain("InvalidOperationException : the cart is empty"));
            Assert.That(byName["Fails"].BugReport, Is.Null);
            Assert.That(markdown, Does.Contain("```markdown\n" + failed + "\n````"));
            Assert.That(markdown, Does.Contain("# SampleTests: Fails: always fails\n"));
        });
    }

    [TestCase("MSTest")]
    [TestCase("XUnit")]
    public async Task OtherFrameworksReportTheSameOutcomes(string framework)
    {
        var suite = $"Softly.Automation.SampleTests.{framework}.SampleTests";
        var results = await RunAsync(name => name.StartsWith(suite + ".", StringComparison.Ordinal), processes: 2, retries: 1, project: $"Softly.Automation.SampleTests.{framework}");

        Assert.Multiple(() =>
        {
            // A failure without an id would mean that a failed test was also counted as a failure of the run.
            Assert.That(results.Where(result => result.Id is null).Select(result => result.Message), Is.Empty);
            Assert.That(results.Select(result => (result.Id![(suite.Length + 1)..], result.Outcome)), Is.EquivalentTo(new[]
            {
                ("Passes", TestOutcome.Passed),
                ("Fails", TestOutcome.Failed),
                ("FailsOnce", TestOutcome.Flaky),
                ("Row", TestOutcome.Passed),
                ("Row", TestOutcome.Passed),
                ("Skipped", TestOutcome.Skipped),
            }));
        });
    }

    [Test]
    public async Task AFailedXUnitFixtureCleanupFailsARunWhoseTestsPassed()
    {
        var results = await RunAsync(name => name.Contains("CleanupTests", StringComparison.Ordinal), project: "Softly.Automation.SampleTests.XUnit");

        Assert.That(results.Single(result => result.Outcome == TestOutcome.Failed).Message, Does.Contain("Cleanup Failure"));
    }

    [Test]
    public async Task ACrashFailsAndNamesTheTestsWithoutAResult()
    {
        var results = await RunAsync(name => Named(name, "Crashes"), retries: 1);

        Assert.Multiple(() =>
        {
            Assert.That(results.Any(result => result is { Id: null, Outcome: TestOutcome.Failed }), Is.True);
            Assert.That(results.Any(result => result is { Id: Suite + "Crashes", Outcome: TestOutcome.Failed }), Is.True);
            Assert.That(results.Any(result => result.Outcome == TestOutcome.Flaky), Is.False);
        });
    }

    [Test]
    public async Task AHangFailsAtTheTimeLimit()
    {
        // The limit also covers listing the tests, which can take many seconds on a busy build machine.
        var results = await RunAsync(name => Named(name, "Hangs"), timeout: TimeSpan.FromSeconds(30));

        Assert.That(results.Single(result => result.Id is null).Message, Does.Contain("time limit"));
    }

    [Test]
    public void AMissingAssemblyIsAnError() => Assert.That(
        async () => await DotNetTestRunner.RunAsync(new("no-such-tests.dll", TestContext.CurrentContext.WorkDirectory)),
        Throws.TypeOf<FileNotFoundException>());

    [Test]
    public async Task ARunSettingsFileWithAFilterIsAnError()
    {
        var settings = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"{Guid.NewGuid():N}.runsettings");
        await File.WriteAllTextAsync(settings, "<RunSettings><RunConfiguration><TestCaseFilter>Name=A</TestCaseFilter></RunConfiguration></RunSettings>");

        Assert.That(async () => await RunAsync(name => Named(name, "Passes"), settings: settings), Throws.ArgumentException);
    }

    [Test]
    public void SplitsWithoutLosingOrRepeatingTests()
    {
        var items = Enumerable.Range(0, 10).Select(number => $"{number}").ToList();

        Assert.Multiple(() =>
        {
            Assert.That(DotNetTestRunner.Split(items, 3).Select(group => group.Count), Is.EqualTo(new[] { 4, 3, 3 }));
            Assert.That(DotNetTestRunner.Split(items, 3).SelectMany(group => group), Is.EquivalentTo(items));
            Assert.That(DotNetTestRunner.Split(items, 50), Has.Count.EqualTo(10));
            Assert.That(DotNetTestRunner.Split([], 4), Is.Empty);
        });
    }

    private const string Suite = "Softly.Automation.SampleTests.SampleTests.";

    private static bool Named(string id, params string[] names) => names.Any(name => id == Suite + name);

    private static Task<IReadOnlyList<TestCaseResult>> RunAsync(Func<string, bool> select, int processes = 1, int retries = 0, TimeSpan? timeout = null, string project = "Softly.Automation.SampleTests", string? settings = null)
    {
        var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "runs", Guid.NewGuid().ToString("N"));
        var assembly = Path.Combine(AppContext.BaseDirectory, "../../../..", project, "bin", Configuration, "net8.0", $"{project}.dll");
        return DotNetTestRunner.RunAsync(new(assembly, folder)
        {
            Processes = processes,
            Retries = retries,
            Timeout = timeout ?? TimeSpan.FromMinutes(3),
            Select = select,
            RunSettingsPath = settings,
            Environment = new Dictionary<string, string?> { ["SAMPLE_MARKER"] = Path.Combine(folder, "marker") },
        });
    }

#if DEBUG
    private const string Configuration = "Debug";
#else
    private const string Configuration = "Release";
#endif
}
