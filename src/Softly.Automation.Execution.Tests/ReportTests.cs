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
