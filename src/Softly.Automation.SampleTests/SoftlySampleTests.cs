using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Automation.TestCases;

namespace Softly.Automation.SampleTests;

// Fail on purpose, with a bug report from Softly.
public sealed class SoftlySampleTests : SoftlyTest
{
    [Test]
    public Task FailsWithABugReport() => FailingScenario.RunAsync();

    [Test]
    public async Task ThrowsWithABugReport()
    {
        await FailingScenario.SendAsync();
        throw new InvalidOperationException("the cart is empty");
    }
}
