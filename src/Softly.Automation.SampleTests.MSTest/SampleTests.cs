namespace Softly.Automation.SampleTests.MSTest;

// Run by the tests of Softly.Automation.Execution, which pick the tests they need. Some fail on purpose.
[TestClass]
public sealed class SampleTests
{
    [TestMethod]
    public void Passes()
    {
    }

    [TestMethod]
    public void Fails() => Assert.Fail("always fails");

    [TestMethod(DisplayName = "Fails once (named)")]
    public void FailsOnce()
    {
        var marker = Environment.GetEnvironmentVariable("SAMPLE_MARKER")!;
        if (!File.Exists(marker))
        {
            File.WriteAllText(marker, "");
            Assert.Fail("failed the first time");
        }
    }

    [TestMethod]
    [DataRow(1, "a.b")]
    [DataRow(2, "comma, <é>")]
    public void Row(int number, string text) => Assert.IsFalse(string.IsNullOrEmpty(text), $"{number}");

    [TestMethod]
    [Ignore("not ready")]
    public void Skipped()
    {
    }
}
