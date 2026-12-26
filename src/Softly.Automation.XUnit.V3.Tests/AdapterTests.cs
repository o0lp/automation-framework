using Softly.Automation.TestCases;
using Softly.Automation.XUnit.V3;
using Softly;
using Softly.Exceptions;
using Softly.Extensions;
using Softly.Logging;
using Xunit;

namespace Softly.Automation.XUnit.V3.Tests;

public sealed class AdapterTests : AutomationXUnitV3Tests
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
    public async Task AsyncDisposalReportsFailuresAndRestoresThePreviousScope()
    {
        var outer = TestLogs.Log;
        var inner = new FailingTest(_output);
        inner.RecordFailure();

        var disposal = inner.DisposeAsync();

        TestLogs.Log.IsSameAs(outer);
        var exception = await Assertions.ThrowsAsync<SoftlyException>(async () => await disposal, outer, "disposal reports failures");
        exception?.Message.ContainsText("inner failure");
        TestLogs.Log.IsSameAs(outer);
    }

    private sealed class FailingTest(ITestOutputHelper output) : AutomationXUnitV3Tests(output)
    {
        public void RecordFailure() => "a".IsEqualTo("b", "inner failure");
    }
}
