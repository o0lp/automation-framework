using Softly.Automation.TestCases;
using Softly.Automation.XUnit;
using Softly;
using Softly.Exceptions;
using Softly.Extensions;
using Softly.Logging;
using Xunit;
using Xunit.Abstractions;

namespace Softly.Automation.XUnit.Tests;

public sealed class AdapterTests : AutomationXUnitTests
{
    private readonly ITestOutputHelper _output;

    public AdapterTests(ITestOutputHelper output) : base(output) => _output = output;

    [Fact]
    public async Task SharedDependenciesWorkWithinTheTestLifecycle()
    {
        await SharedScenario.RunAsync();
        Logging.PassCount.IsEqualTo(1);
    }

    [Fact]
    public void DisposalReportsFailuresAndRestoresThePreviousScope()
    {
        var outer = TestLogs.Log;
        var inner = new FailingTest(_output);
        inner.RecordFailure();

        var exception = Assertions.Throws<SoftlyException>(inner.Dispose, outer, "disposal reports failures");

        exception?.Message.ContainsText("inner failure");
        TestLogs.Log.IsSameAs(outer);
    }

    private sealed class FailingTest(ITestOutputHelper output) : AutomationXUnitTests(output)
    {
        public void RecordFailure() => "a".IsEqualTo("b", "inner failure");
    }
}
