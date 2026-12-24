# Test templates

Copy-paste starting points. Adjust namespaces, URLs, and parameter names. Test classes never declare `[ClassInitialize]`; runsettings are applied once in the assembly setup class. See [project setup](../getting-started.md#project-setup-convention).

## Assembly setup (`Setup/AssemblyBaseTest.cs`)

```csharp
[TestClass]
public class AssemblyBaseTest
{
    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext context)
    {
        _ = new TestLogs(new BaseLog(new BaseLog([]).GetLogEntries()));
        DomainSettings.SetDomainSettings(context.Properties);
        ApiSettings.SetSharedSettings(context.Properties, settings: ApiSettingsToApply.All);
        PlaywrightSettings.SetPlaywrightSettings(context.Properties);
        SeleniumSettings.SetSeleniumSettings(context.Properties);
        // Load your project's own settings (app URLs, test users) from context.Properties here.
    }
}
```

Add `[assembly: Parallelize(Workers = 4, Scope = ExecutionScope.ClassLevel)]` in `Setup/Parallelize.cs` for class-level parallelism.

## Playwright base class and test with shared login

```csharp
[TestClass]
public class AppPlaywrightBaseTest : PlaywrightBase
{
    [TestInitialize]
    public async Task TestInitializeBase()
    {
        TraceOnPass = true;
        var user = "<test user from your settings class>";
        await EnsureAuthenticatedAsync($"{user}|dashboard", () =>
            LoginMicrosoftAndNavigate(appUrl: "<app url>", username: user, password: "<password from your settings class>"));
        await BasePage.GotoAsync("<app url>");
    }
}

[TestClass]
public class DashboardTests : AppPlaywrightBaseTest
{
    [TestMethod]
    public async Task Dashboard_ShowsHeading()
    {
        Verify(await Page.Locator("h1").InnerTextAsync()).Contains("Dashboard", "Dashboard heading");
    }
}
```

The sandbox variant skips login locally (persistent context) and logs in only when `DomainSettings.IS_AGENT` is true. Check the exact `LoginMicrosoftAndNavigate` and `LoginSalesForce` parameters in the [Playwright reference](../reference/playwright.md).

## Playwright page object

```csharp
public class DashboardPage : PageBase
{
    public DashboardPage(IPage page, BaseLog logging) : base(page, logging) { }
}

// In a test or base class:
var dashboard = await BasePage.NewPageObject(new DashboardPage(Page, Logging));
```

`PageBase.NewPageObject` has several overloads; see the Playwright reference.

## Selenium base class and test

```csharp
[TestClass]
public class AppSeleniumBaseTest : SeleniumBase
{
    internal static SeleniumSettings seleniumSettingsInstance;

    [TestInitialize]
    public void TestInitializeBase()
    {
        seleniumSettingsInstance = SetRunsettings(TestContext);
        TestAssemblyBaseInstance = TestAssemblyBase.Instance;
        SeleniumSettings.SELENIUM_TEST_TYPE = AutomationTestTypes.WEB;
        seleniumSettingsInstance.Driver ??= TestAssemblyBaseInstance.InitializeWebDriverInstance(seleniumSettingsInstance);
        TestAssemblyBaseInstance.AssemblyInitialized = true;
        InitializeSeleniumBase(seleniumSettingsInstance);
    }

    [TestCleanup]
    public void TestCleanup() => AutomationBaseCleanup();
}

[TestClass]
public class SeleniumSmokeTests : AppSeleniumBaseTest
{
    [TestMethod]
    public void Home_Loads()
    {
        this.NavigateToUrl("https://example.org");
        SoftAssertions.ShouldBe(WebDriver.Title, "Example Domain", "page title");
    }
}
```

Production bases usually add driver start-up retries, extra-window cleanup, and report compilation; see the sandbox `SeleniumBaseTest`.

## API base class and test

```csharp
[TestClass]
public class AppApiBaseTest : ApiBase
{
}

[TestClass]
public class TokenTests : AppApiBaseTest
{
    [TestMethod]
    public async Task Token_IsIssued()
    {
        var token = await OAuthToken.GetOAuthTokenROPC();   // uses settings applied in the assembly setup
        Verify(token.access_token).IsNotNullOrEmpty("Access token was returned");
    }
}
```

These templates are illustrative; compile them against your package versions. The framework's own test projects are the verified examples.
