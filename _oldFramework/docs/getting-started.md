# Getting started

This guide takes you from an empty MSTest project to a first passing test with the Playwright or Selenium adapter.

## Prerequisites

- .NET 10 SDK (all packages target `net10.0`).
- MSTest as the test framework.
- Access to the UPMC Azure DevOps NuGet feed that hosts the `Upmc.Automation.*` packages.
- A browser: Microsoft Edge (default channel in [settings.runsettings](../settings.runsettings)), Chrome, or Firefox.

## Choose packages

| Package | Install when you need | Source |
|---|---|---|
| `Upmc.Automation.Playwright` | Playwright-based UI tests (recommended for new work) | [Upmc.Automation.Playwright](../Upmc.Automation.Playwright) |
| `Upmc.Automation.Selenium` | Selenium/Appium UI tests | [Upmc.Automation.Selenium](../Upmc.Automation.Selenium) |
| `Upmc.Automation.Logins` | Selenium page objects for sign-in and Salesforce | [Upmc.Automation.Logins](../Upmc.Automation.Logins) |
| `Upmc.Automation.Api` | Authentication helpers and Azure DevOps REST clients | [Upmc.Automation.Api](../Upmc.Automation.Api) |

```powershell
dotnet add package Upmc.Automation.Playwright
```

Reference only the packages above. Upmc.Automation.Domain (assertions, logging, retry, settings, mock data) comes in transitively: Playwright, Selenium and Api reference it directly, and Logins reaches it through Api and Selenium, so no direct reference is needed. Its types are still documented in the [Domain reference](reference/domain.md). Upmc.Automation.Framework.Settings is a separate settings package that also builds on Domain; add it only if you need it.

See the [adapter guide](framework-adapters.md) for how the packages relate.

## Configure runsettings

Framework settings are read from the MSTest `TestContext.Properties`, which are populated from `<TestRunParameters>` in a `.runsettings` file. The repository's [settings.runsettings](../settings.runsettings) is the reference template: every value is a `%{TOKEN}%` placeholder that your pipeline variable group replaces.

Settings you will use most:

| Area | Parameters |
|---|---|
| URLs | `URL`, `API_URI`, `API_BASE_URI`, `DEFAULT_URI`, `MICROSOFT_ONLINE_LOGIN_URL`, `TOKEN_URI`, `SWAGGER_URL` |
| Test config | `REPOSITORY_NAME`, `AUTOMATION_ENVIRONMENT_NAME`, `TEST_ID_ATTRIBUTE`, `LOCAL` |
| Playwright browser | `<Playwright>` block (`BrowserName`, `LaunchOptions.Headless`, `LaunchOptions.Channel`) and the `PLAYWRIGHT_BROWSER_NAME`, `PLAYWRIGHT_HEADLESS`, `PLAYWRIGHT_CHANNEL` overrides |
| Selenium | `SELENIUM_BROWSER_TYPE`, `SELENIUM_DRIVER_TYPE`, `SELENIUM_HEADLESS`, `SELENIUM_IMPLICIT_TIMEOUT`, `SELENIUM_PAGE_LOAD_TIMEOUT`, and related `SELENIUM_*` values |
| Credentials | `MS_TEST_USER`, `MS_TEST_AD_USER`, `MS_TEST_B2C_USER` (and password pairs), `OAUTH_B2C_*`, `OAUTH_CLIENT_CREDENTIALS_*`, `APIM_*`, `DEV_OPS_*` |

Never commit real secrets. Keep the `%{TOKEN}%` placeholders and supply values from pipeline variables or your local environment.

### Playwright-specific settings

These are loaded by `PlaywrightSettings` ([source](../Upmc.Automation.Playwright/Settings/PlaywrightSettings.cs)). They are optional and are not in the template by default; add them as `<Parameter>` entries when needed.

| Parameter | Default | Purpose |
|---|---|---|
| `SHARE_BROWSER` | `false` | Force the pooled per-worker browser even when `LAUNCH_PERSISTENT_CONTEXT` is set. Pair with `EnsureAuthenticatedAsync`. |
| `LAUNCH_PERSISTENT_CONTEXT` | `false` | Legacy: persistent profile, new browser process per test. Slow; prefer the default isolated context. |
| `TRACE_MODE` | `on` | `on`, `off`, or `retain-on-failure`. Unrecognized values fall back to `on`. |
| `AUTH_STATE_TTL_MINUTES` | `30` | Lifetime of a cached authentication state. |
| `AUTH_STATE_PERSIST` | `false` | Also write cached state to disk so later runs can reuse it. |
| `AUTH_STATE_DIRECTORY` | `.playwright-auth` under the test output folder | Where persisted state is written. |
| `PRELOADER_SELECTOR` | `div.loading-screen` | Selector for the app's SPA loading overlay. |
| `PRELOADER_APPEARANCE_TIMEOUT_SECONDS` | `30` | How long to wait for the overlay to appear before continuing. |

```xml
<Parameter name="TRACE_MODE" value="retain-on-failure" />
<Parameter name="SHARE_BROWSER" value="true" />
```

Run with the file: `dotnet test --settings settings.runsettings`.

## Project setup convention

Consumer test projects (see `Automation/Automation.Tests/Setup` in the AE-Automation-Sandbox repository) follow this structure:

| File | Role |
|---|---|
| `AssemblyBaseTest.cs` | One `[AssemblyInitialize]` class: initializes `TestLogs`, then applies runsettings with `DomainSettings.SetDomainSettings`, `ApiSettings.SetSharedSettings`, `PlaywrightSettings.SetPlaywrightSettings`, and `SeleniumSettings.SetSeleniumSettings` (all take `context.Properties`), loads project-specific settings, and optionally fetches a token. Its `[AssemblyCleanup]` does best-effort data cleanup. |
| `PlaywrightBaseTest.cs` | Classes deriving from `PlaywrightBase`; `[TestInitialize]` sets `TraceOnPass`, navigates, and logs in (`LoginMicrosoftAndNavigate`, `LoginSalesForce`). One per application if apps differ. |
| `SeleniumBaseTest.cs` | Derives from `SeleniumBase`; `[TestInitialize]` calls `SetRunsettings(TestContext)`, creates the driver with `InitializeWebDriverInstance` (retrying), and `[TestCleanup]` compiles the report and calls `AutomationBaseCleanup()`. |
| `ApiBaseTest.cs` | Derives from `ApiBase`; shared guards and helpers. |
| `Parallelize.cs` | `[assembly: Parallelize(Workers = 4, Scope = ExecutionScope.ClassLevel)]`. Class-level scope is safest for browser tests. |

Test classes inherit the project base classes and contain only `[TestMethod]`s. They do not declare `[ClassInitialize]` or call `SetRunsettings`. Complete snippets are in the [README quick start](../README.md#quick-start) and [test templates](templates/test-templates.md).

## Your first Playwright test

Create the assembly setup and a project base class, then write tests against it. `PlaywrightBase` ([source](../Upmc.Automation.Playwright/Base/PlaywrightBase.cs)) derives from Playwright MSTest's `PageTest` and adds logging, tracing, failure screenshots, and `Verify(...)` assertions.

```csharp
[TestClass]
public class AssemblyBaseTest
{
    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext context)
    {
        DomainSettings.SetDomainSettings(context.Properties);
        PlaywrightSettings.SetPlaywrightSettings(context.Properties);
        ApiSettings.SetSharedSettings(context.Properties, settings: ApiSettingsToApply.All);
    }
}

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
        Verify(await Page.TitleAsync()).Contains("Example", "Page title should mention Example");
    }
}
```

`PlaywrightBase` also exposes static `SetRunsettings(context)` (Playwright, Domain, and API settings in one call) if you prefer calling it from your assembly setup.

### Reuse a login across tests

Logging in through the UI for every test is slow. `EnsureAuthenticatedAsync` runs your login action once per key, caches the browser storage state in `AuthStateCache`, and applies it to later tests.

```csharp
[TestMethod]
public async Task Dashboard_Loads()
{
    var key = $"{user}|my-app|{DomainSettings.AUTOMATION_ENVIRONMENT_NAME}";
    await EnsureAuthenticatedAsync(key, () => LoginMicrosoftAndNavigate(appUrl, user, password));

    await Page.GotoAsync(appUrl);
    // assert application-specific authenticated content here
}
```

- Returns `true` when the login action ran and `false` when cached state was reused.
- Concurrent tests with the same key log in once (single-flight); the rest wait.
- Playwright storage state excludes `sessionStorage`; pass `captureSessionStorage: true` to capture and restore it (best effort, single origin).
- Override `AuthStateKey` to preload the cached state into each new context.
- If the application rejects a cached session, call `AuthStateCache.Invalidate(key)` and log in directly.
- Cached state contains tokens. It is never logged, and `.playwright-auth/` is git-ignored. Call `AuthStateCache.Clear()` from `[AssemblyCleanup]` if files should not outlive the run.

Details: [framework adapters](framework-adapters.md#playwright-auth-state-cache).

### Login helpers

| Helper | Use |
|---|---|
| `LoginMicrosoftAndNavigate` | Interactive Microsoft sign-in through the UI. See [Microsoft sign-in readiness](framework-adapters.md#microsoft-sign-in-readiness). |
| `LoginSalesForce` | Obtains Salesforce session cookies through the API (default `useApiLogin: true`) and injects them, or uses the login page. |
| `LoginPostAuthRoute` | Builds a pre-authenticated B2C URL with the ROPC flow and navigates to it. |

## Your first Selenium test

Selenium tests derive from a project base class built on `SeleniumBase` ([source](../Upmc.Automation.Selenium/Base/SeleniumBase.cs)). Its `[TestInitialize]` calls the static `SetRunsettings(TestContext)` (returns the `SeleniumSettings`), starts the driver with `TestAssemblyBase.InitializeWebDriverInstance`, and calls `InitializeSeleniumBase`; the runsettings are otherwise applied in the assembly setup class. See the [README quick start](../README.md#3-selenium) for a minimal base class. Page objects derive from `PageObjectsBase`. The framework's own tests under [Upmc.Automation.Selenium.Tests](../Upmc.Automation.Selenium.Tests) are working examples.

## Running and collecting results

- Trace files, screenshots, and logs are attached to the MSTest results of each test. With `TRACE_MODE=on`, Playwright traces are saved on failure (or on pass when `TraceOnPass` is set).
- `PlaywrightBase.FlushObservedNavigations()` writes the observed-navigation artifact; call it from `[AssemblyCleanup]` when `ENABLE_OBSERVED_NAVIGATION_RECORDER` is on (default).
- On Azure DevOps agents (`TF_BUILD` set) `DomainSettings.IS_AGENT` is true and persistent contexts are disabled.

## Next steps

- [Assertions](assertions.md)
- [Framework adapters](framework-adapters.md)
- [API reference map](api-reference-map.md)
