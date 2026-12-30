using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Automation.TestCases;
using Softly.Extensions;

namespace Softly.Automation.NUnit.Tests;

public abstract class TeamTests : SoftlyTest
{
    protected int PassesInSetup { get; private set; }

    [SetUp]
    public void SetUpForTheTeam()
    {
        "signed in".ContainsText("signed");
        PassesInSetup = Logging.PassCount;
    }
}

public sealed class SoftlyTestTests : TeamTests
{
    [Test]
    public void TheLogIsReadyInTheSetupOfATeamBaseClass() => PassesInSetup.IsEqualTo(1);

    [Test]
    public async Task RequestsAndWaitsBecomeSteps()
    {
        await FailingScenario.SendAsync();
        string.Join("\n", Logging.GetSteps()).IsEqualTo(string.Join("\n", FailingScenario.Steps));
    }

    [Test]
    public void TheOlderNameIsStillASoftlyTest() => typeof(SoftlyTest).IsAssignableFrom(typeof(AutomationNUnitTests)).IsTrue();
}
