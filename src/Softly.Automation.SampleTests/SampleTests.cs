using NUnit.Framework;

namespace Softly.Automation.SampleTests;

// Run by the tests of Softly.Automation.Execution, which pick the tests they need. Some fail on purpose.
public sealed class SampleTests
{
    [Test]
    public void Passes()
    {
    }

    [Test]
    public void Fails() => Assert.Fail("always fails");

    [Test]
    public void FailsOnce()
    {
        var marker = Environment.GetEnvironmentVariable("SAMPLE_MARKER")!;
        if (!File.Exists(marker))
        {
            File.WriteAllText(marker, "");
            Assert.Fail("failed the first time");
        }
    }

    [TestCase(1, "plain")]
    [TestCase(2, "x|y&(z)=!~\\\"q\"")]
    [TestCase(3, "comma, <é>")]
    public void Row(int number, string text) => Assert.That(text, Is.Not.Empty, $"{number}");

    [Test]
    [Explicit("only by request")]
    public void OnlyByRequest() => Assert.Fail("an explicit test ran");

    [Test]
    [Ignore("not ready")]
    public void Ignored()
    {
    }

    [Test]
    public void Attaches()
    {
        var file = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"note-{Guid.NewGuid():N}.txt");
        File.WriteAllText(file, "attached");
        TestContext.AddTestAttachment(file);
    }

    [Test]
    public void Crashes() => Environment.FailFast("crashed on purpose");

    [Test]
    public void Hangs() => Thread.Sleep(TimeSpan.FromMinutes(5));
}
