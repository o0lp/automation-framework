using NUnit.Framework;

namespace Softly.Automation.Execution.Tests;

public sealed class CoverageTests
{
    private string _directory = null!;

    [SetUp]
    public void CreateDirectory() => _directory = Directory.CreateTempSubdirectory("evidence-").FullName;

    [TearDown]
    public void DeleteDirectory() => Directory.Delete(_directory, recursive: true);

    [Test]
    public void CountsOnlyTestsThatPassed()
    {
        foreach (var name in new[] { "Passed", "Flaky", "Failed", "Skipped", "Missing" })
        {
            Save(name, "Pages", $"/{name}");
        }

        var evidence = CoverageEvidence.ReadPassed(
            _directory,
            [Result("Passed", TestOutcome.Passed), Result("Flaky", TestOutcome.Flaky), Result("Failed", TestOutcome.Failed), Result("Skipped", TestOutcome.Skipped)]);

        Assert.That(evidence.Names("Pages"), Is.EqualTo(new[] { "/Flaky", "/Passed" }));
    }

    [Test]
    public void KeepsEveryCaseOfATestAndNeedsAllOfThemToPass()
    {
        Save("Data", "Pages", "/one", "1");
        Save("Data", "Pages", "/two", "2");

        var passed = CoverageEvidence.ReadPassed(_directory, [Result("Data", TestOutcome.Passed), Result("Data", TestOutcome.Passed)]);
        var failed = CoverageEvidence.ReadPassed(_directory, [Result("Data", TestOutcome.Passed), Result("Data", TestOutcome.Failed)]);

        Assert.Multiple(() =>
        {
            Assert.That(passed.Names("Pages"), Is.EqualTo(new[] { "/one", "/two" }));
            Assert.That(failed.Names("Pages"), Is.Empty);
        });
    }

    [Test]
    public void ARetryReplacesTheEvidenceOfTheFirstAttempt()
    {
        Save("Test", "Pages", "/first");
        Save("Test", "Pages", "/second");

        var evidence = CoverageEvidence.ReadPassed(_directory, [Result("Test", TestOutcome.Flaky)]);

        Assert.That(evidence.Names("Pages"), Is.EqualTo(new[] { "/second" }));
    }

    [Test]
    public void ClearRemovesOnlyEvidence()
    {
        Save("Old", "Pages", "/old");
        var other = Path.Combine(_directory, "summary.md");
        File.WriteAllText(other, "");

        CoverageEvidence.Clear(_directory);

        Assert.That(Directory.GetFiles(_directory), Is.EqualTo(new[] { other }));
    }

    [Test]
    public void SavesNothingWithoutADirectory()
    {
        var evidence = new CoverageEvidence();
        evidence.Add("Pages", "/");

        Assert.That(() => evidence.Save("Test"), Throws.Nothing);
        Assert.That(Directory.GetFiles(_directory), Is.Empty);
    }

    [TestCase("not json")]
    [TestCase("{}")]
    public void RefusesAFileThatItCannotRead(string content)
    {
        File.WriteAllText(Path.Combine(_directory, "1.evidence.json"), content);

        Assert.That(() => CoverageEvidence.ReadPassed(_directory, []), Throws.TypeOf<InvalidDataException>());
    }

    [Test]
    public void ReportsWhatIsMissing()
    {
        var evidence = new CoverageEvidence();
        evidence.Add("Pages", "/");
        var items = evidence.Check("Pages", ["/", "/cart", "/cart"]).Concat(evidence.Check("API | v1", ["GET /items"])).ToList();

        var markdown = CoverageItem.ToMarkdown(items);
        var results = CoverageItem.ToTestResults(items);

        Assert.Multiple(() =>
        {
            Assert.That(markdown, Does.Contain("| Pages | 1 | 2 | 50% |\n"));
            Assert.That(markdown, Does.Contain("| API \\| v1 | 0 | 1 | 0% |\n"));
            Assert.That(markdown, Does.Contain("### Pages without a passing test\n\n- /cart\n"));
            Assert.That(results.Select(result => result.Name), Is.EqualTo(new[] { "Pages: /cart", "API | v1: GET /items" }));
            Assert.That(new TestReport("Checks", [Result("Test", TestOutcome.Passed), .. results]).ExitCode, Is.EqualTo(1));
        });
    }

    [Test]
    public void NeverRoundsUpToFullCoverage()
    {
        var items = Enumerable.Range(0, 3000).Select(number => new CoverageItem("Pages", $"/{number}", number > 0));

        Assert.That(CoverageItem.ToMarkdown(items), Does.Contain("| Pages | 2999 | 3000 | 99.9% |\n"));
    }

    private void Save(string test, string kind, string name, string? caseName = null)
    {
        var evidence = new CoverageEvidence();
        evidence.Add(kind, name);
        evidence.Save(test, caseName, _directory);
    }

    private static TestCaseResult Result(string id, TestOutcome outcome) => new("Suite", id, outcome) { Id = id };
}
