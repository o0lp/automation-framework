using NUnit.Framework;

namespace QA.Automation.Execution.Tests;

// Each test starts real test processes on the sample tests, so these are slower than the rest.
[Parallelizable(ParallelScope.Children)]
public sealed class DotNetTestRunnerTests
{
    [Test]
    public async Task RunsEveryTestOnceAcrossProcesses()
    {
        var results = await RunAsync(name => !Named(name, "Crashes", "Hangs", "Fails", "FailsOnce"), processes: 3);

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
        var results = await RunAsync(name => Named(name, "Hangs"), timeout: TimeSpan.FromSeconds(20));

        Assert.That(results.Single(result => result.Id is null).Message, Does.Contain("time limit"));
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

    private const string Suite = "QA.Automation.SampleTests.SampleTests.";

    private static bool Named(string id, params string[] names) => names.Any(name => id == Suite + name);

    private static Task<IReadOnlyList<TestCaseResult>> RunAsync(Func<string, bool> select, int processes = 1, int retries = 0, TimeSpan? timeout = null)
    {
        var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "runs", Guid.NewGuid().ToString("N"));
        var assembly = Path.Combine(AppContext.BaseDirectory, "../../../../QA.Automation.SampleTests/bin", Configuration, "net8.0/QA.Automation.SampleTests.dll");
        return DotNetTestRunner.RunAsync(new(assembly, folder)
        {
            Processes = processes,
            Retries = retries,
            Timeout = timeout ?? TimeSpan.FromMinutes(3),
            Select = select,
            Environment = new Dictionary<string, string?> { ["SAMPLE_MARKER"] = Path.Combine(folder, "marker") },
        });
    }

#if DEBUG
    private const string Configuration = "Debug";
#else
    private const string Configuration = "Release";
#endif
}
