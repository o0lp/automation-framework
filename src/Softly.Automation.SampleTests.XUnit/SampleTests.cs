using Xunit;

namespace Softly.Automation.SampleTests.XUnit;

// Run by the tests of Softly.Automation.Execution, which pick the tests they need. Some fail on purpose.
public sealed class SampleTests
{
    [Fact]
    public void Passes()
    {
    }

    [Fact]
    public void Fails() => Assert.Fail("always fails");

    [Fact(DisplayName = "Fails once (named)")]
    public void FailsOnce()
    {
        var marker = Environment.GetEnvironmentVariable("SAMPLE_MARKER")!;
        if (!File.Exists(marker))
        {
            File.WriteAllText(marker, "");
            Assert.Fail("failed the first time");
        }
    }

    [Theory]
    [InlineData(1, "a.b")]
    [InlineData(2, "line\nbreak, <é>")]
    public void Row(int number, string text) => Assert.False(string.IsNullOrEmpty(text), $"{number}");

    [Fact(Skip = "not ready")]
    public void Skipped()
    {
    }
}

public sealed class BrokenFixture : IDisposable
{
    public void Dispose() => throw new InvalidOperationException("the fixture broke");
}

public sealed class CleanupTests : IClassFixture<BrokenFixture>
{
    [Fact]
    public void PassesBeforeTheCleanupFails()
    {
    }
}
