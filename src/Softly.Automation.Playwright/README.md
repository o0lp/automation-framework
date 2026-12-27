# Softly.Automation.Playwright

Playwright browser testing for [Softly.Automation](https://www.nuget.org/packages/Softly.Automation), a QA automation testing framework for .NET. It adds Playwright and [Waitr](https://github.com/o0lp/waitr)'s waits for page conditions, so UI tests do not need fixed delays.

You use the Playwright API directly. The package does not wrap it, and your tests create and close the browser.

## Install

Add it next to the package for your test runner:

```shell
dotnet add package Softly.Automation.NUnit   # or .MSTest, .XUnit, .XUnit.V3
dotnet add package Softly.Automation.Playwright
```

Playwright also needs its [browsers](https://playwright.dev/dotnet/docs/browsers) installed.

## Write a test

```csharp
using Microsoft.Playwright;
using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Extensions;
using Waitr.Playwright;

public sealed class OrderPageTests : SoftlyTest
{
    [Test]
    public async Task ShowsTheOrder()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();

        await page.GotoAsync("https://example.test/orders/42");
        await PlaywrightWait.ForPageReadyAsync(page, TimeSpan.FromSeconds(10));

        (await page.TitleAsync()).ContainsText("Order");
        (await page.Locator("#order").InnerTextAsync()).ContainsText("42");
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
