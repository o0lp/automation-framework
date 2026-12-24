using QA.Automation.TestCases;
using QA.Automation.XUnit;
using Softly.Exceptions;
using Softly.Extensions;
using Softly.Logging;
using Xunit;
using Xunit.Abstractions;

namespace QA.Automation.XUnit.Tests;

public sealed class AdapterTests : AutomationXUnitTests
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
    public void DisposalReportsFailuresAndRestoresThePreviousScope()
    {
        var outer = TestLogs.Log;
        var inner = new FailingTest(_output);
        inner.RecordFailure();

        var exception = Assert.Throws<SoftlyException>(inner.Dispose);

        Assert.Contains("inner failure", exception.Message);
        Assert.Same(outer, TestLogs.Log);
    }

    private sealed class FailingTest(ITestOutputHelper output) : AutomationXUnitTests(output)
    {
        public void RecordFailure() => "a".IsEqualTo("b", "inner failure");
    }
}
