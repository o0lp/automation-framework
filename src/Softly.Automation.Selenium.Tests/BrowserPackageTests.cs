using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using Softly.Automation.MSTest;
using Softly.Automation.TestCases;
using Softly.Extensions;
using System.Reflection;
using Waitr.Selenium;

namespace Softly.Automation.Selenium.Tests;

[TestClass]
public sealed class BrowserPackageTests : AutomationMSTests
{
    [TestMethod]
    public async Task SeleniumAndApiUseTheSameTestLifecycle()
    {
        await BrowserApiScenario.RunAsync();
        var driver = DispatchProxy.Create<IWebDriver, DriverProxy>();
        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(10));

        wait.Until(current => ReferenceEquals(current, driver)).IsTrue();
    }

    public class DriverProxy : DispatchProxy
    {
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            throw new InvalidOperationException($"Unexpected driver call: {targetMethod?.Name}");
    }
}
