# Softly.Automation.Appium

Mobile testing for [Softly.Automation](https://www.nuget.org/packages/Softly.Automation), a QA automation testing framework for .NET. Test Android and iOS apps, and websites in the browser of a phone. It adds [Appium](https://appium.io/)'s client and [Waitr](https://github.com/o0lp/waitr)'s waits for screen conditions, so mobile tests do not need fixed delays.

You use the Appium API directly. The package does not wrap it, and your tests start and close the app.

## Install

Start a new project with a mobile test that runs on Android and iOS:

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --mobile
```

Or add it next to the package for your test runner:

```shell
dotnet add package Softly.Automation.NUnit   # or .MSTest, .XUnit, .XUnit.V3
dotnet add package Softly.Automation.Appium
```

Appium also needs its server, and a device, an emulator, or a simulator. iOS needs a Mac. The [mobile testing guide](https://automation-framework.o0lp.com/docs/mobile-testing.html) goes through the set-up.

## Write a test

```csharp
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using Softly.Automation.NUnit;
using Softly.Extensions;
using Waitr.Selenium;

public sealed class OrderScreenTests : SoftlyTest
{
    [Test]
    public void ShowsTheOrder()
    {
        var options = new AppiumOptions
        {
            PlatformName = "Android",
            AutomationName = "UiAutomator2",
            App = Path.GetFullPath("shop.apk"),
        };
        using var driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options, TimeSpan.FromMinutes(10));

        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(30), TimeSpan.FromMilliseconds(250));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        var status = wait.Until(d => d.FindElement(MobileBy.AccessibilityId("order-status")));

        status.Displayed.IsTrue();
        status.Text.IsEqualTo("Shipped");
    }
}
```

If both checks fail, the test reports both. Replace the app and the ID with your own. For iOS, use `IOSDriver`, the platform `iOS`, and the automation name `XCUITest`.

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
