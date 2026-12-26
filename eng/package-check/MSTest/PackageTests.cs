using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Automation.MSTest;
using Softly.Extensions;
using Waitr.Playwright;
using Waitr.Selenium;

namespace PackageCheck;

[TestClass]
public sealed class PackageTests : AutomationMSTests
{
    [TestMethod]
    public void ProvidesTheAdapterAndBothBrowserPackages()
    {
        typeof(SeleniumWait).Assembly.GetName().Name.IsEqualTo("Waitr.Selenium");
        typeof(PlaywrightWait).Assembly.GetName().Name.IsEqualTo("Waitr.Playwright");
        Logging.PassCount.IsEqualTo(2);
    }
}
