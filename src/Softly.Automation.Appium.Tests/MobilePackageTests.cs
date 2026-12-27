using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.iOS;
using Softly.Automation.MSTest;
using Softly.Automation.TestCases;
using Softly.Extensions;
using Waitr.Selenium;

namespace Softly.Automation.Appium.Tests;

/// <summary>
/// Uses the real Appium client against a stand-in for the Appium server. This finds a Selenium version that the Appium
/// client does not work with. eng/mobile-check.sh uses a real server, emulator and simulator.
/// </summary>
[TestClass]
public sealed class MobilePackageTests : SoftlyTest
{
    [TestMethod]
    [DataRow("Android")]
    [DataRow("iOS")]
    public async Task AppiumAndApiUseTheSameTestLifecycle(string platform)
    {
        await BrowserApiScenario.RunAsync();
        using var server = new StandInAppiumServer(failedSearches: 2);
        var options = new AppiumOptions { PlatformName = platform, AutomationName = "Stand-in", App = "/apps/shop" };

        using (AppiumDriver driver = platform == "Android"
            ? new AndroidDriver(server.Url, options)
            : new IOSDriver(server.Url, options))
        {
            var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(10));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
            var status = wait.Until(current => current.FindElement(MobileBy.AccessibilityId("order-status")));

            status.Text.IsEqualTo("Shipped");
            driver.GetScreenshot().AsByteArray.Length.IsEqualTo(3);
        }

        server.NewSession.ContainsText($"\"platformName\":\"{platform}\"");
        server.NewSession.ContainsText("\"appium:app\":\"/apps/shop\"");
        server.LastSearch.ContainsText("\"using\":\"accessibility id\"");
        server.Searches.IsEqualTo(3);
        server.SessionEnded.IsTrue();
    }
}
