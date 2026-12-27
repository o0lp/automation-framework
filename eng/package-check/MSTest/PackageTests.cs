using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium;
using Softly.Automation.MSTest;
using Softly.Extensions;
using Waitr.Playwright;
using Waitr.Selenium;

namespace PackageCheck;

[TestClass]
public sealed class PackageTests : SoftlyTest
{
    [TestMethod]
    public void ProvidesTheAdapterAndTheBrowserAndMobilePackages()
    {
        typeof(SeleniumWait).Assembly.GetName().Name.IsEqualTo("Waitr.Selenium");
        typeof(PlaywrightWait).Assembly.GetName().Name.IsEqualTo("Waitr.Playwright");
        typeof(AppiumDriver).Assembly.GetName().Name.IsEqualTo("Appium.Net");
        Logging.PassCount.IsEqualTo(3);
    }
}
