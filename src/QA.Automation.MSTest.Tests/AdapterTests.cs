using Microsoft.VisualStudio.TestTools.UnitTesting;
using QA.Automation.MSTest;
using QA.Automation.TestCases;

namespace QA.Automation.MSTest.Tests;

[TestClass]
public sealed class AdapterTests : AutomationMSTests
{
    [TestMethod]
    public async Task SharedDependenciesWorkWithinTheTestLifecycle()
    {
        await SharedScenario.RunAsync();
        Assert.AreEqual(1, Logging.PassCount);
    }
}
