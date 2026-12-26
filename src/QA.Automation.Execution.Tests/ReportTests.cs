using NUnit.Framework;
using System.Xml.Linq;

namespace QA.Automation.Execution.Tests;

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

    [TestCase("<test-run>")]
    [TestCase("<other />")]
    public void AnUnreadableFileIsAnError(string content) => Assert.That(() => Read(content), Throws.TypeOf<InvalidDataException>());

    private IReadOnlyList<TestCaseResult> Read(string content)
    {
        var path = Path.Combine(_folder, "results.xml");
        File.WriteAllText(path, content);
        return TestResultFiles.ReadNUnitXml(path);
    }
}
