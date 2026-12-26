using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Automation.TestCases;
using Softly.Extensions;

namespace Softly.Automation.NUnit.Tests;

public sealed class AdapterTests : AutomationNUnitTests
{
    [Test]
    public async Task SharedDependenciesWorkWithinTheTestLifecycle()
    {
        await SharedScenario.RunAsync();
        Logging.PassCount.IsEqualTo(1);
    }
}
