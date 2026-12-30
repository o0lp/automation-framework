using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Automation.MSTest;
using Softly.Automation.TestCases;
using Softly.Extensions;

namespace Softly.Automation.MSTest.Tests;

[TestClass]
public abstract class TeamTests : SoftlyTest
{
    protected int PassesInSetup { get; private set; }

    [TestInitialize]
    public void SetUpForTheTeam()
    {
        "signed in".ContainsText("signed");
        PassesInSetup = Logging.PassCount;
    }
}

[TestClass]
public sealed class SoftlyTestTests : TeamTests
{
    [TestMethod]
    public void TheLogIsReadyInTheSetupOfATeamBaseClass() => PassesInSetup.IsEqualTo(1);

    [TestMethod]
    public async Task RequestsAndWaitsBecomeSteps()
    {
        await FailingScenario.SendAsync();
        string.Join("\n", Logging.GetSteps()).IsEqualTo(string.Join("\n", FailingScenario.Steps));
    }

    [TestMethod]
    public void TheOlderNameIsStillASoftlyTest() => typeof(SoftlyTest).IsAssignableFrom(typeof(AutomationMSTests)).IsTrue();
}
