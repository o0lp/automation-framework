using Softly.Automation.XUnit;
using Softly.Exceptions;
using Softly.Automation.TestCases;
using Softly.Extensions;
using Softly.Logging;
using Xunit;
using Xunit.Abstractions;

namespace Softly.Automation.XUnit.Tests;

public abstract class TeamTests : SoftlyTest
{
    protected TeamTests(ITestOutputHelper output) : base(output) => "signed in".ContainsText("signed");
}

public sealed class SoftlyTestTests : TeamTests
{
    private readonly ITestOutputHelper _output;

    public SoftlyTestTests(ITestOutputHelper output) : base(output) => _output = output;

    [Fact]
    public void TheLogIsReadyInTheConstructorOfATeamBaseClass() => Logging.PassCount.IsEqualTo(1);

    [Fact]
    public void ATeamBaseClassReportsFailures()
    {
        var outer = TestLogs.Log;
        var inner = new FailingTest(_output);
        inner.RecordFailure();

        Assertions.Throws<SoftlyException>(inner.Dispose, outer, "disposal reports failures");
    }

    [Fact]
    public async Task RequestsAndWaitsBecomeSteps()
    {
        await FailingScenario.SendAsync();
        string.Join("\n", Logging.GetSteps()).IsEqualTo(string.Join("\n", FailingScenario.Steps));
    }

    [Fact]
    public void TheOlderNameIsStillASoftlyTest() => typeof(SoftlyTest).IsAssignableFrom(typeof(AutomationXUnitTests)).IsTrue();

    private sealed class FailingTest(ITestOutputHelper output) : TeamTests(output)
    {
        public void RecordFailure() => "a".IsEqualTo("b", "inner failure");
    }
}
