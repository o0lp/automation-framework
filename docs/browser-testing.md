# Browser testing in C# with Playwright or Selenium

Add `Softly.Automation.Selenium` or `Softly.Automation.Playwright` alongside the adapter for your test runner. Each browser package depends on `Softly.Automation` and the corresponding Waitr browser package; neither browser dependency is added to the core or runner adapters.

The packages expose the existing Selenium or Playwright and Waitr APIs through their dependencies. They do not create, share, or dispose browser instances. Create and clean up drivers, browsers, contexts, and pages in your own test lifecycle, and isolate them appropriately for parallel tests.

## One base class for API and UI

Both browser packages depend on `Softly.Automation`, which provides Fetchly, Softly, and Waitr. Add one browser package and one runner adapter to the same test project; inherit only the runner base class. For example, with MSTest and Selenium:

```csharp
using Fetchly;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Softly.Automation.MSTest;
using Softly.Extensions;
using Waitr.Selenium;

[TestClass]
public sealed class ShopTests : SoftlyTest
{
    private const string Site = "https://practice-automation.o0lp.com";

    [TestMethod]
    public async Task ShowsTheProductOfTheApi()
    {
        var request = new ServiceRequest { Route = $"{Site}/api/products/1" };
        using var product = await request.ExecuteAsync<Product>();
        product.Response.HttpStatusCode.IsOk();

        using var driver = new ChromeDriver();
        driver.Navigate().GoToUrl($"{Site}/practice/shop");
        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(100));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        var name = wait.Until(d => d.FindElement(By.CssSelector("[data-id='1'] [data-testid='product-name']")));
        name.Text.IsEqualTo(product.Data?.Name);
    }

    private sealed record Product(int Id, string Name);
}
```

This test reads a product from the API of [Practice Automation](https://practice-automation.o0lp.com/), our free site for trying out tests, and checks that the shop shows the same name. You can run it as it is. The same runner base class also works with the Playwright package; for another test runner use the `SoftlyTest` from that runner's package instead.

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

## Screenshots of failed tests

The packages do not own the browser, so take the screenshot in your own cleanup. Check `Logging.FailCount` as well as the runner's outcome: Softly reports its recorded failures in the base class's cleanup, which runs after yours, so until then the runner still sees a passing test.

With NUnit and Playwright:

```csharp
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Softly.Automation.NUnit;

public abstract class BrowserTests : SoftlyTest
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    protected IPage Page { get; private set; } = null!;

    [SetUp]
    public async Task OpenPage()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync();
        Page = await _browser.NewPageAsync();
    }

    [TearDown]
    public async Task ClosePage()
    {
        try
        {
            var failed = Logging.FailCount > 0 || TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
            if (failed && Page is not null)
            {
                var file = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"{Guid.NewGuid():N}.png");
                await Page.ScreenshotAsync(new() { Path = file, FullPage = true });
                TestContext.AddTestAttachment(file, "Page when the test failed");
            }
        } finally
        {
            if (_browser is not null)
            {
                await _browser.DisposeAsync();
            }

            _playwright?.Dispose();
        }
    }
}
```

With MSTest and Selenium:

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Softly.Automation.MSTest;

public abstract class BrowserTests : SoftlyTest
{
    private IWebDriver? _driver;

    protected IWebDriver Driver => _driver ?? throw new InvalidOperationException("The browser is not open.");

    [TestInitialize]
    public void OpenBrowser()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        _driver = new ChromeDriver(options);
    }

    [TestCleanup]
    public void CloseBrowser()
    {
        try
        {
            var failed = Logging.FailCount > 0 || TestContext.CurrentTestOutcome == UnitTestOutcome.Failed;
            if (failed && _driver is ITakesScreenshot camera)
            {
                var file = Path.Combine(TestContext.TestRunResultsDirectory!, $"{Guid.NewGuid():N}.png");
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                camera.GetScreenshot().SaveAsFile(file);
                TestContext.AddResultFile(file);
            }
        } finally
        {
            _driver?.Dispose();
        }
    }
}
```

`DotNetTestRunner` picks up these attachments from the result file, and `ReportWriter` copies them next to the report.

## Phones and small screens

Playwright and Selenium can both [act as a phone](mobile-testing.md#test-a-website-on-an-emulated-phone). To test in the real Chrome or Safari of a device, or to test an app, use [`Softly.Automation.Appium`](mobile-testing.md).

See [Waitr's documentation](https://github.com/o0lp/waitr) for the full behavior and limitations of both integrations.
