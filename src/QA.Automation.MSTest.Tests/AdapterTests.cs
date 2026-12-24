using Microsoft.VisualStudio.TestTools.UnitTesting;
using QA.Automation.MSTest;
using QA.Automation.TestCases;
using Softly.Extensions;

namespace QA.Automation.MSTest.Tests;

[TestClass]
public sealed class AdapterTests : AutomationMSTests
{
    [TestMethod]
    public async Task SharedDependenciesWorkWithinTheTestLifecycle()
    {
        await SharedScenario.RunAsync();
        Logging.PassCount.IsEqualTo(1);
    }
}
