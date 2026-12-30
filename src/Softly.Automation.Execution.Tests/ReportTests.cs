using NUnit.Framework;
using System.Xml.Linq;

namespace Softly.Automation.Execution.Tests;

public sealed class ReportTests
{
    private string _folder = "";

    [SetUp]
    public void CreateFolder()
    {
        _folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "runs", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_folder);
    }

    [TestCase(TestOutcome.Passed, false, 0)]
    [TestCase(TestOutcome.Failed, false, 1)]
    [TestCase(TestOutcome.Flaky, false, 0)]
    [TestCase(TestOutcome.Flaky, true, 1)]
    [TestCase(TestOutcome.Skipped, false, 1)]
    public void ExitCodeFollowsTheOutcome(TestOutcome outcome, bool failOnFlaky, int expected) =>
        Assert.That(new TestReport("R", [new("S", "T", outcome)]) { FailOnFlaky = failOnFlaky }.ExitCode, Is.EqualTo(expected));

    [Test]
    public void AnEmptyReportIsAFailure() => Assert.That(new TestReport("R", []).ExitCode, Is.EqualTo(1));

    [Test]
    public void ListsSkippedTestsAndSaysWhenNothingRan()
    {
        var markdown = ReportWriter.ToMarkdown(new("R", [new("S", "Later", TestOutcome.Skipped) { Message = "not yet" }]));

        Assert.That(markdown, Does.Contain("No test ran.").And.Contain("- S: Later (not yet)"));
    }

    [Test]
    public void WritesTheSummaryJUnitAndAttachments()
    {
        var shot = Path.Combine(_folder, "hole 1.png");
        File.WriteAllText(shot, "image");
        var report = new TestReport("Nightly", [
            new("Holes", "Loads|1", TestOutcome.Failed)
            {
                Message = "\u001b[31mred\u001b[0m \u0001 <b> 😀 ```",
                Details = "at X",
                Attachments = [shot, Path.Combine(_folder, "gone.log")],
            },
            new("Holes", "Sometimes", TestOutcome.Flaky) { Message = "first failure", Attempts = 2 },
            new("Speed", "Memory", TestOutcome.Passed) { Message = "800 MB. The budget is at most 900 MB.", Duration = TimeSpan.FromSeconds(1.5) },
        ]);

        ReportWriter.Write(report, Path.Combine(_folder, "out"));

        var markdown = File.ReadAllText(Path.Combine(_folder, "out", ReportWriter.SummaryFileName));
        var junit = XDocument.Load(Path.Combine(_folder, "out", ReportWriter.JUnitFileName)).Root!;
        var cases = junit.Descendants("testcase").ToList();
        Assert.Multiple(() =>
        {
            Assert.That(markdown, Does.Contain("**Failed.** 1 passed, 1 failed, 1 flaky, 0 skipped."));
            Assert.That(markdown, Does.Contain("### Holes: Loads\\|1"));
            Assert.That(markdown, Does.Contain("````text\nred  <b> 😀 ```\n\nat X\n````"));
            Assert.That(markdown, Does.Contain("(attachments/001-hole%201.png)"));
            Assert.That(markdown, Does.Contain("missing: gone.log"));
            Assert.That(markdown, Does.Contain("first failure"));
            Assert.That(markdown, Does.Contain("800 MB. The budget is at most 900 MB."));
            Assert.That(File.ReadAllText(Path.Combine(_folder, "out", "attachments", "001-hole 1.png")), Is.EqualTo("image"));
            Assert.That(junit.Attribute("tests")!.Value, Is.EqualTo("3"));
            Assert.That(junit.Attribute("failures")!.Value, Is.EqualTo("1"));
            Assert.That(cases[0].Element("failure")!.Attribute("message")!.Value, Is.EqualTo("red  <b> 😀 ```"));
            Assert.That(cases[1].Element("flakyFailure"), Is.Not.Null);
            Assert.That(cases[2].Attribute("time")!.Value, Is.EqualTo("1.5"));
        });
    }

    [Test]
    public void AFailureWithoutABugReportGetsOne()
    {
        var report = BugReports.For(new("Shop.CartTests", "Adds(1)", TestOutcome.Flaky)
        {
            Id = "Shop.CartTests.Adds",
            Message = "Expected 2\r\nbut was 3",
            Details = "at Adds",
            Duration = TimeSpan.FromSeconds(1.25),
            Attachments = ["/tmp/a b.png"],
        });
        var empty = BugReports.For(new("Speed", new string('x', 200), TestOutcome.Failed));

        Assert.Multiple(() =>
        {
            Assert.That(report, Does.StartWith("# CartTests: Adds(1): Expected 2\n\n- **Test:** `Shop.CartTests.Adds`\n- **Reported:** "));
            Assert.That(report, Does.Contain("- **Flaky:** "));
            Assert.That(report, Does.Contain("1. Run `Shop.CartTests.Adds`. It took 1."));
            Assert.That(report, Does.Contain("## Actual result\n\n```text\nExpected 2\nbut was 3\n\nat Adds\n```\n"));
            Assert.That(report, Does.Contain("- **Runtime:** .NET "));
            Assert.That(report, Does.EndWith("- `a b.png`"));
            Assert.That(empty.Split('\n')[0], Has.Length.LessThan(160).And.EndsWith("..."));
            Assert.That(empty, Does.Contain("It failed without a message."));
        });
    }

    [Test]
    public void PathsInAStackTraceStartInTheRepository()
    {
        var inside = Path.Combine(_folder, "src", "Shop");
        Directory.CreateDirectory(inside);
        File.WriteAllText(Path.Combine(_folder, ".git"), "gitdir: elsewhere");

        var root = BugReports.FindRoot(inside);

        Assert.Multiple(() =>
        {
            Assert.That(root, Is.EqualTo(_folder + Path.DirectorySeparatorChar));
            Assert.That(BugReports.ShortenPaths($"at A() in {Path.Combine(_folder, "src", "A.cs")}:line 3", root), Is.EqualTo($"at A() in {Path.Combine("src", "A.cs")}:line 3"));
            Assert.That(BugReports.ShortenPaths("at A()", null), Is.EqualTo("at A()"));
            Assert.That(BugReports.FindRoot(Path.GetPathRoot(_folder)!), Is.Null);
        });
    }

    [Test]
    public void ReadsABugReportFromAMessageAndFromTheOutput()
    {
        var results = Read($"""
            <test-run result="Failed(Child)"><test-suite type="TestFixture">
              <test-case name="A" classname="S" result="Failed"><failure><message>1 failed.
            {BugReports.StartMarker}

            # A is broken

            {BugReports.EndMarker}</message></failure></test-case>
              <test-case name="B" classname="S" result="Failed"><output>log {BugReports.StartMarker} # B {BugReports.EndMarker} more</output></test-case>
              <test-case name="Cut" classname="S" result="Failed"><output>{BugReports.StartMarker} # half</output></test-case>
              <test-case name="Passed" classname="S" result="Passed"><output>{BugReports.StartMarker} # C {BugReports.EndMarker}</output></test-case>
            </test-suite></test-run>
            """);

        Assert.That(results.Select(result => result.BugReport), Is.EqualTo(new[] { "# A is broken", "# B", null, null }));
    }

    [Test]
    public void TheEnvironmentComesFromEachPipeline()
    {
        static string Lines(params (string Name, string Value)[] variables) => string.Join('\n', BugReports
            .Environments(name => variables.FirstOrDefault(variable => variable.Name == name).Value)
            .SkipLast(2).Select(line => $"{line.Name}={line.Value}"));

        Assert.Multiple(() =>
        {
            Assert.That(Lines(), Is.Empty);
            Assert.That(Lines(("GITHUB_REPOSITORY", "acme/shop"), ("GITHUB_REF_NAME", "main"), ("GITHUB_SHA", "0123"), ("GITHUB_SERVER_URL", "https://github.com"), ("GITHUB_RUN_ID", "42"), ("GITHUB_HEAD_REF", "")),
                Is.EqualTo("Repository=acme/shop\nBranch=main\nCommit=0123\nBuild=https://github.com/acme/shop/actions/runs/42"));
            Assert.That(Lines(("SYSTEM_COLLECTIONURI", "https://dev.azure.com/acme/"), ("SYSTEM_TEAMPROJECT", "My Shop"), ("BUILD_BUILDID", "7")),
                Is.EqualTo("Build=https://dev.azure.com/acme/My%20Shop/_build/results?buildId=7"));
            Assert.That(Lines(("CI_PROJECT_PATH", "acme/shop"), ("CI_JOB_URL", "https://gitlab.com/acme/shop/-/jobs/1")), Is.EqualTo("Repository=acme/shop\nBuild=https://gitlab.com/acme/shop/-/jobs/1"));
            Assert.That(Lines(("BRANCH_NAME", "main"), ("BUILD_URL", "https://jenkins.test/job/1/")), Is.EqualTo("Branch=main\nBuild=https://jenkins.test/job/1/"));
        });
    }

    [Test]
    public void ReadsUnityTestResults()
    {
        var results = Read("""
            <test-run result="Failed(Child)"><test-suite type="TestFixture">
              <test-case name="Round(1)" fullname="Game.RoundTests.Round(1)" classname="Game.RoundTests" result="Passed" duration="1.25" />
              <test-case name="Resume" fullname="Game.RoundTests.Resume" classname="Game.RoundTests" result="Failed" duration="0.5">
                <failure><message><![CDATA[Expected 3]]></message><stack-trace><![CDATA[at Resume]]></stack-trace></failure>
                <attachments><attachment><filePath>shots/a.png</filePath></attachment></attachments>
              </test-case>
              <test-case name="Later" fullname="Game.RoundTests.Later" classname="Game.RoundTests" result="Skipped"><reason><message>not yet</message></reason></test-case>
            </test-suite></test-run>
            """);

        Assert.Multiple(() =>
        {
            Assert.That(results.Select(result => result.Outcome), Is.EqualTo(new[] { TestOutcome.Passed, TestOutcome.Failed, TestOutcome.Skipped }));
            Assert.That(results[0].Duration, Is.EqualTo(TimeSpan.FromSeconds(1.25)));
            Assert.That(results[1].Message, Is.EqualTo("Expected 3"));
            Assert.That(results[1].Attachments.Single(), Is.EqualTo(Path.Combine(_folder, "shots", "a.png")));
            Assert.That(results[2].Message, Is.EqualTo("not yet"));
        });
    }

    [Test]
    public void AFailedTeardownFailsAUnityRunWhoseTestsPassed()
    {
        var results = Read("""
            <test-run result="Failed"><test-suite result="Failed" site="TearDown"><failure><message>teardown broke</message></failure>
              <test-case name="A" fullname="G.A" classname="G" result="Passed" /></test-suite></test-run>
            """);

        Assert.That(results.Single(result => result.Outcome == TestOutcome.Failed).Message, Is.EqualTo("teardown broke"));
    }

    [Test]
    public void ReadsDataRowsAndAttachmentsFromTrx()
    {
        var results = ReadTrx("""
            <UnitTestResult testId="1" testName="Rows" outcome="Failed"><InnerResults>
              <UnitTestResult testId="1" testName="Rows (1)" outcome="Passed" duration="00:00:01.5" />
              <UnitTestResult testId="1" testName="Rows (2)" outcome="Failed" relativeResultsDirectory="r">
                <Output><ErrorInfo><Message>broke</Message><StackTrace>at Rows</StackTrace></ErrorInfo></Output>
                <ResultFiles><ResultFile path="a.png" /></ResultFiles>
              </UnitTestResult>
            </InnerResults></UnitTestResult>
            """, "Failed");

        Assert.Multiple(() =>
        {
            Assert.That(results.Select(result => (result.Name, result.Outcome)), Is.EqualTo(new[] { ("Rows (1)", TestOutcome.Passed), ("Rows (2)", TestOutcome.Failed) }));
            Assert.That(results.Select(result => result.Id), Is.All.EqualTo("G.T.Rows"));
            Assert.That(results[0].Duration, Is.EqualTo(TimeSpan.FromSeconds(1.5)));
            Assert.That((results[1].Message, results[1].Details), Is.EqualTo(("broke", "at Rows")));
            Assert.That(results[1].Attachments.Single(), Is.EqualTo(Path.Combine(_folder, "In", "r", "a.png")));
        });
    }

    [TestCase("[xUnit.net 00:00:00.29]     G.T.Rows [FAIL]", 1)]
    [TestCase("[xUnit.net 00:00:00.29]     G.T.Other [FAIL]", 2)]
    [TestCase("[xUnit.net 00:00:00.29]     [Test Class Cleanup Failure (G.T)] System.Exception", 2)]
    [TestCase("The active test run was aborted.", 2)]
    public void OnlyTheXUnitLineOfAReportedFailureIsNotAFailureOfTheRun(string error, int failures)
    {
        var results = ReadTrx("""<UnitTestResult testId="1" testName="G.T.Rows" outcome="Failed" />""", "Failed", error);

        Assert.That(results.Count(result => result.Outcome == TestOutcome.Failed), Is.EqualTo(failures));
    }

    [Test]
    public void AFailedTrxRunWithoutAFailedTestIsAFailure()
    {
        var results = ReadTrx("""<UnitTestResult testId="1" testName="Rows" outcome="Passed" />""", "Failed");

        Assert.That(results.Select(result => result.Outcome), Is.EqualTo(new[] { TestOutcome.Passed, TestOutcome.Failed }));
    }

    [TestCase("<test-run>")]
    [TestCase("<other />")]
    public void AnUnreadableFileIsAnError(string content) => Assert.That(() => Read(content), Throws.TypeOf<InvalidDataException>());

    private IReadOnlyList<TestCaseResult> ReadTrx(string results, string outcome, string? error = null)
    {
        var info = error is null ? "" : $"""<RunInfos><RunInfo outcome="Error"><Text>{error}</Text></RunInfo></RunInfos>""";
        var path = Path.Combine(_folder, "results.trx");
        File.WriteAllText(path, $"""
            <TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010"><Results>{results}</Results>
              <TestDefinitions><UnitTest id="1"><TestMethod className="G.T" name="Rows" /></UnitTest></TestDefinitions>
              <ResultSummary outcome="{outcome}">{info}</ResultSummary></TestRun>
            """);
        return TestResultFiles.ReadTrx(path);
    }

    private IReadOnlyList<TestCaseResult> Read(string content)
    {
        var path = Path.Combine(_folder, "results.xml");
        File.WriteAllText(path, content);
        return TestResultFiles.ReadNUnitXml(path);
    }
}
