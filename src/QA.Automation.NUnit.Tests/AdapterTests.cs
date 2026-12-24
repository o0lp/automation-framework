using NUnit.Framework;
using QA.Automation.NUnit;
using QA.Automation.TestCases;

namespace QA.Automation.NUnit.Tests;

public sealed class AdapterTests : AutomationNUnitTests
{
    [Test]
    public async Task SharedDependenciesWorkWithinTheTestLifecycle()
    {
        await SharedScenario.RunAsync();
        Assert.That(Logging.PassCount, Is.EqualTo(1));
    }
}
