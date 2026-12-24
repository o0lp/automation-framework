# Browser testing

Add `QA.Automation.Selenium` or `QA.Automation.Playwright` alongside the adapter for your test runner. Each browser package depends on `QA.Automation` and the corresponding Waitr browser package; neither browser dependency is added to the core or runner adapters. Packages are not yet published, so use project references or a local NuGet feed while developing.

The packages expose the existing Selenium or Playwright and Waitr APIs through their dependencies. They do not create, share, or dispose browser instances. Create and clean up drivers, browsers, contexts, and pages in your own test lifecycle, and isolate them appropriately for parallel tests.

## One base class for API and UI

Both browser packages depend on `QA.Automation`, which provides Fetchly, Softly, and Waitr. Add one browser package and one runner adapter to the same test project; inherit only the runner base class. For example, with MSTest and Selenium:

```csharp
using Fetchly;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using QA.Automation.MSTest;
using Softly.Extensions;
using System.Net;
using Waitr.Selenium;

[TestClass]
public sealed class OrderTests : AutomationMSTests
{
    [TestMethod]
    public async Task CheckApiAndUi()
    {
        var request = new ServiceRequest { Route = "https://example.test/api/orders/42" };
        using var response = await request.ExecuteAsync();
        response.HttpStatusCode.IsEqualTo(HttpStatusCode.OK);

        using var driver = new ChromeDriver();
        driver.Navigate().GoToUrl("https://example.test/orders/42");
        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(100));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        var order = wait.Until(d => d.FindElement(By.Id("order")));
        order.Text.ContainsText("42");
    }
}
```

Replace the example URLs with accessible endpoints. The same runner base class also works with the Playwright package; for another test runner inherit its corresponding `Automation*Tests` base class instead.

## Selenium

Install a compatible browser and driver as required by Selenium. Given an existing `IWebDriver`, use a Waitr explicit wait to poll for a condition:

```csharp
using OpenQA.Selenium;
using Waitr.Selenium;

var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(100));
wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
var saveButton = wait.Until(d => d.FindElement(By.Id("save")));
saveButton.Click();
```

Configure ignored exceptions explicitly as needed. `SeleniumWait.UseImplicitWait` can temporarily change the driver's implicit wait, but that timeout is shared mutable state: do not overlap scopes on the same driver.

## Playwright

Install the required [Playwright browsers](https://playwright.dev/dotnet/docs/browsers) for the Playwright version in use. Given an existing `IPage`:

```csharp
using Microsoft.Playwright;
using Waitr.Playwright;

await PlaywrightWait.ForPageReadyAsync(page, TimeSpan.FromSeconds(10));
await PlaywrightWait.ForAllAsync(page.Locator(".spinner"),
    WaitForSelectorState.Hidden, TimeSpan.FromSeconds(5));
await page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
```

Playwright already auto-waits for actionability. Waitr's page-ready helper checks document readiness and detected jQuery and AngularJS 1.x activity; it is not a general network-idle guarantee. `ForAllAsync` operates on a snapshot, applies the timeout per element, and succeeds for an empty snapshot. Use a native locator wait when an element must exist.

See [Waitr's documentation](https://github.com/o0lp/waitr) for the full behavior and limitations of both integrations.
