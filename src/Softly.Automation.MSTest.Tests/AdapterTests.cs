using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Automation.MSTest;
using Softly.Automation.TestCases;
using Softly;
using Softly.Exceptions;
using Softly.Extensions;
using Softly.Logging;
using System.Net;

namespace Softly.Automation.MSTest.Tests;

[TestClass]
public sealed class AdapterTests : AutomationMSTests
{
    [TestMethod]
    public async Task SharedDependenciesWorkWithinTheTestLifecycle()
    {
        await SharedScenario.RunAsync();
        Logging.PassCount.IsEqualTo(1);
    }

    [TestMethod]
    public void NamedHttpStatusAssertionsRecordPassesAndFailures()
    {
        int passed;
        int failed;
        using (var scope = TestLogs.BeginScope())
        {
            HttpStatusCode.OK.IsOk();
            HttpStatusCode.Created.IsCreated();
            HttpStatusCode.NotFound.IsNotFound();
            HttpStatusCode.Created.IsOk("expected OK");

            passed = scope.Log.PassCount;
            failed = scope.Log.AssertionFailCount;
            Assertions.Throws<SoftlyException>(scope.Log.ThrowIfFailed, Logging, "unexpected status fails the test");
        }

        passed.IsEqualTo(3);
        failed.IsEqualTo(1);
    }
}
