using NUnit.Framework;
using QA.Automation.NUnit;
using QA.Automation.TestCases;
using Softly.Extensions;

namespace QA.Automation.NUnit.Tests;

public sealed class AdapterTests : AutomationNUnitTests
{
    [Test]
    public async Task SharedDependenciesWorkWithinTheTestLifecycle()
    {
        await SharedScenario.RunAsync();
        Logging.PassCount.IsEqualTo(1);
    }
}
