# Softly.Automation.Selenium

Selenium browser testing for [Softly.Automation](https://www.nuget.org/packages/Softly.Automation), a QA automation testing framework for .NET. It adds Selenium and [Waitr](https://github.com/o0lp/waitr)'s waits for page conditions, so UI tests do not need fixed delays.

You use the Selenium API directly. The package does not wrap it, and your tests create and close the browser.

## Install

Add it next to the package for your test runner:

```shell
dotnet add package Softly.Automation.NUnit   # or .MSTest, .XUnit, .XUnit.V3
dotnet add package Softly.Automation.Selenium
```

Selenium also needs a browser on the machine that runs the tests.

## Write a test

```csharp
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Softly.Automation.NUnit;
using Softly.Extensions;
using Waitr.Selenium;

public sealed class OrderPageTests : SoftlyTest
{
    [Test]
    public void ShowsTheOrder()
    {
        using var driver = new ChromeDriver();
        driver.Navigate().GoToUrl("https://example.test/orders/42");

        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(100));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        var order = wait.Until(d => d.FindElement(By.Id("order")));

        driver.Title.ContainsText("Order");
        order.Text.ContainsText("42");
    }
}
```

Replace the example URL with one of your own. The [browser testing guide](https://automation-framework.o0lp.com/docs/browser-testing.html#screenshots-of-failed-tests) shows how to share the browser setup and keep a screenshot when a test fails. To see your site as a phone shows it, [emulate a phone](https://automation-framework.o0lp.com/docs/mobile-testing.html#test-a-website-on-an-emulated-phone).

## More

- [Getting started](https://automation-framework.o0lp.com/docs/getting-started.html)
- [Shared setup for a team](https://automation-framework.o0lp.com/docs/extending.html)
- [Browser testing with Playwright or Selenium](https://automation-framework.o0lp.com/docs/browser-testing.html)
- [Mobile testing for Android and iOS](https://automation-framework.o0lp.com/docs/mobile-testing.html)
- [Split, retry, and report a test suite](https://automation-framework.o0lp.com/docs/running-and-reporting.html)
- [Documentation website](https://automation-framework.o0lp.com/)
- [All packages and source code](https://github.com/o0lp/automation-framework)
- [Changelog](https://github.com/o0lp/automation-framework/blob/main/changelog.md)

Free and MIT licensed. If it helps your team, please consider [sponsoring on GitHub](https://github.com/sponsors/o0lp) or [buying me a coffee](https://buymeacoffee.com/greggismonb).
