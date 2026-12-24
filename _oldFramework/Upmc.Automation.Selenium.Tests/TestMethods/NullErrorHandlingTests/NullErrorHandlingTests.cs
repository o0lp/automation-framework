#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Enums;
using Upmc.Automation.Api.Settings;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.NullErrorHandlingTests;

[TestClass]
public class NullErrorHandlingTests : SeleniumBaseTest
{
    [TestInitialize]
    public void TestInitializeSettings()
    {
        // Intentionally initializing all settings with an empty dictionary to simulate a null/missing
        // runsettings configuration. This class exists solely to verify that the framework produces
        // clear, descriptive error messages when expected settings are absent, rather than surfacing
        // a generic NullReferenceException or an unrelated runtime crash.
        var empty = new Dictionary<string, object?>();

        // Each call below mimics what [AssemblyInitialize] does in a real consumer project,
        // but with no values populated — ensuring every downstream settings property defaults to null.
        DomainSettings.SetDomainSettings(empty);
        ApiSettings.SetSharedSettings(empty, settings: ApiSettingsToApply.All);
        SeleniumSettings.SetSeleniumSettings(empty);
        FrameworkTestingSettings.SetFrameworkTestingSettings(empty);
    }

    [TestCleanup]
    public void TestCleanupSettings()
    {
        DomainSettings.SetDomainSettings(TestContext.Properties);
        ApiSettings.SetSharedSettings(TestContext.Properties, settings: ApiSettingsToApply.All);
        SeleniumSettings.SetSeleniumSettings(TestContext);
        FrameworkTestingSettings.SetFrameworkTestingSettings(TestContext.Properties);
    }

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.UI, TestTrait.Selenium, TestTrait.Null, TestTrait.PR, TestTrait.Unit, TestTrait.Error)]
    public void FindDisabledElement_WithNullRunsettings_DoesNotThrow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var by = By.CssSelector("#btn_1");
            var actual = FrameworkTestsView.FindWebElement<Divider>(by).Disabled;

            Sa.ShouldBeTrue(actual, $"because the disabled state of the element located by \"{by.Criteria}\" is {actual} and should be disabled!");
        }
    }
}