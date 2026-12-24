# UPMC QA Automation

A .NET 10 test automation framework: shared core (assertions, logging, retry, mock data), Playwright and Selenium adapters, reusable login page objects, and API clients.

## Packages

| Package | Purpose | Reference |
|---|---|---|
| `Upmc.Automation.Domain` | Assertions, `BaseTest`, logging, retry, mock data, TOTP, settings | [Domain](docs/reference/domain.md) |
| `Upmc.Automation.Playwright` | `PlaywrightBase`, page helpers, auth state cache, login helpers | [Playwright](docs/reference/playwright.md) |
| `Upmc.Automation.Selenium` | `SeleniumBase`, page objects, web controls, soft assertions, drivers | [Selenium](docs/reference/selenium.md) |
| `Upmc.Automation.Logins` | Selenium login/Salesforce page objects | [Logins](docs/reference/logins.md) |
| `Upmc.Automation.Api` | `ApiBase`, OAuth, Salesforce, and Azure DevOps API clients | [Api](docs/reference/api.md) |

> Consumers reference Playwright, Selenium, Logins and/or Api. `Upmc.Automation.Domain` ships transitively with them, so no direct reference is needed; its row is listed because its API is documented.

## Quick start

Consumer test projects follow one convention (see the reference implementation, `Automation/Automation.Tests/Setup` in the AE-Automation-Sandbox repository):

1. **One assembly-level setup class** applies the runsettings once.
2. **Project base classes** (`PlaywrightBaseTest`, `SeleniumBaseTest`, `ApiBaseTest`) extend the framework bases and hold per-test setup such as navigation or login.
3. **Test classes** inherit those base classes. They need no `[ClassInitialize]` and never call `SetRunsettings` themselves.

### 1. Assembly setup (once per test project)

```csharp
[TestClass]
public class AssemblyBaseTest
{
    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext context)
    {
        // Capture logging before anything else
        _ = new TestLogs(new BaseLog(new BaseLog([]).GetLogEntries()));

        // Load only what your project uses from the .runsettings
        DomainSettings.SetDomainSettings(context.Properties);
        ApiSettings.SetSharedSettings(context.Properties, settings: ApiSettingsToApply.All);
        PlaywrightSettings.SetPlaywrightSettings(context.Properties);
        SeleniumSettings.SetSeleniumSettings(context.Properties);
    }
}
```

Namespaces: `Upmc.Automation.Domain.Settings` (`DomainSettings`), `Upmc.Automation.Api` (`ApiSettings`), `Upmc.Automation.Api.Enums` (`ApiSettingsToApply`), plus the Playwright and Selenium settings namespaces. Most projects put these in `Usings.cs` as global usings. Add your own project-specific settings class here as well, for example one that reads app URLs and credentials from `context.Properties`.

### 2. Playwright

```csharp
[TestClass]
public class AppPlaywrightBaseTest : PlaywrightBase
{
    [TestInitialize]
    public async Task TestInitializeBase()
    {
        TraceOnPass = true;
        await BasePage.GotoAsync("https://example.org");
    }
}

[TestClass]
public class HomePageTests : AppPlaywrightBaseTest
{
    [TestMethod]
    public async Task Title_IsShown()
    {
        Verify(await Page.TitleAsync()).Contains("Example", "Page title");
    }
}
```

Put login in the base class `TestInitialize`, for example `await LoginMicrosoftAndNavigate(appUrl: ..., username: ..., password: ...)` or `LoginSalesForce(...)`. Reuse a login across tests with `EnsureAuthenticatedAsync`; see [getting started](docs/getting-started.md).

### 3. Selenium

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
public class HomePageTests : AppSeleniumBaseTest
{
    [TestMethod]
    public void Title_IsShown()
    {
        this.NavigateToUrl("https://example.org");
        var title = WebDriver.Title;
        SoftAssertions.ShouldBe(title, "Example Domain", $"the browser title is \"{title}\"");
    }
}
```

This is the minimal form. The sandbox base also retries driver start-up up to three times, closes extra windows, and compiles the report; copy that if you need it. The framework's own [SeleniumBaseTest](Upmc.Automation.Selenium.Tests/Setup/SeleniumBaseTest.cs) and the Logins package page objects are further examples.

### 4. API

```csharp
[TestClass]
public class AppApiBaseTest : ApiBase
{
}

[TestClass]
public class TokenTests : AppApiBaseTest
{
    [TestMethod]
    public async Task Ropc_Token_IsIssued()
    {
        var token = await OAuthToken.GetOAuthTokenROPC(new OAuthROPC
        {
            BaseUrl = "<b2c base url>", TenantId = "<tenant>", PolicyName = "<policy>",
            ClientId = "<client id>", Scope = "<scope>", RedirectUri = "<redirect uri>",
            UserName = "<user>", Password = "<password>"   // read from runsettings, never hard-code
        });

        Verify(token.access_token).IsNotNullOrEmpty("Access token was returned");
    }
}
```

`ApiBase` (in `Upmc.Automation.Api.Base`) provides logging, `Verify(...)` and observed-call recording per test. Put shared helpers such as route guards or token setup in your `AppApiBaseTest`. Other clients (Salesforce, delegated access tokens, user sessions, Azure DevOps) are listed in the [Api reference](docs/reference/api.md).

## Documentation

- [Getting started](docs/getting-started.md)
- [Assertions](docs/assertions.md)
- [Framework adapters](docs/framework-adapters.md) (auth state cache, [Microsoft sign-in readiness](docs/framework-adapters.md#microsoft-sign-in-readiness))
- [API reference map](docs/api-reference-map.md)
- [Migration guides](docs/migration-guides.md), [cheat sheet](docs/cheat-sheet.md), [troubleshooting](docs/troubleshooting-faq.md), [templates](docs/templates/test-templates.md)
- [Documentation index](docs/README.md)

## Contributing

- Keep `changelog.md` and `GitVersion.yml` updated for code changes per the PR template.
- Public API changes must update the docs. Regenerate and verify them before opening a PR:

```powershell
powershell -NoProfile -File scripts\check-docs.ps1 -Update
powershell -NoProfile -File scripts\check-docs.ps1
```

The check fails if a public type or member is missing from the [API reference map](docs/api-reference-map.md) or a relative link is broken. See [maintaining the docs](docs/maintaining-docs.md). The PR template has a required **Documentation updated** item.
