using QA.Automation.TestCases;
using QA.Automation.XUnit.V3;
using Softly.Exceptions;
using Softly.Extensions;
using Softly.Logging;
using Xunit;

namespace QA.Automation.XUnit.V3.Tests;

public sealed class AdapterTests : AutomationXUnitV3Tests
{
    private readonly ITestOutputHelper _output;

    public AdapterTests(ITestOutputHelper output) : base(output) => _output = output;

    [Fact]
    public async Task SharedDependenciesWorkWithinTheTestLifecycle()
    {
        await SharedScenario.RunAsync();
        Assert.Equal(1, Logging.PassCount);
    }

    [Fact]
    public async Task AsyncDisposalReportsFailuresAndRestoresThePreviousScope()
    {
        var outer = TestLogs.Log;
        var inner = new FailingTest(_output);
        inner.RecordFailure();

        var disposal = inner.DisposeAsync();

        Assert.Same(outer, TestLogs.Log);
        var exception = await Assert.ThrowsAsync<SoftlyException>(async () => await disposal);
        Assert.Contains("inner failure", exception.Message);
        Assert.Same(outer, TestLogs.Log);
    }

    private sealed class FailingTest(ITestOutputHelper output) : AutomationXUnitV3Tests(output)
    {
        public void RecordFailure() => "a".IsEqualTo("b", "inner failure");
    }
}
