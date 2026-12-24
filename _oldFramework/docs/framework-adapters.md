# Framework adapters

The solution has one shared core (`Upmc.Automation.Domain`) and two browser adapters. Pick one adapter per test project.

```mermaid
flowchart TD
    Domain[Domain: assertions, logging, retry, settings, mock data]
    Api[Api: OAuth, Salesforce, Azure DevOps clients]
    PW[Playwright adapter]
    SE[Selenium adapter]
    LG[Logins: Selenium page objects]
    PW --> Domain
    PW --> Api
    SE --> Domain
    LG --> SE
```

| | Playwright | Selenium |
|---|---|---|
| Package | `Upmc.Automation.Playwright` | `Upmc.Automation.Selenium` (+ `Upmc.Automation.Logins`) |
| Base class | `PlaywrightBase` (extends Playwright MSTest `PageTest`) | `SeleniumBase` / `TestAssemblyBase` / `PageObjectsBase` |
| Settings | `PlaywrightSettings` | `SeleniumSettings` |
| Auth reuse | `EnsureAuthenticatedAsync` + `AuthStateCache` | per-test login (page objects in Logins) |
| Mobile | no | Appium (`MobileBaseTest`, Android/iOS driver types) |
| Best for | new web UI work | existing Selenium suites, mobile, legacy controls |

Source and member lists: [Playwright](reference/playwright.md), [Selenium](reference/selenium.md), [Logins](reference/logins.md), [Domain](reference/domain.md), [Api](reference/api.md).

## Playwright adapter

### Test base class

[`PlaywrightBase`](../Upmc.Automation.Playwright/Base/PlaywrightBase.cs):

- Creates a `Logging` (`BaseLog`) and a `BasePage` (`PageBase`) per test; `Verify(...)` assertions are built in.
- Starts a Playwright trace per test (see `TRACE_MODE`), captures a screenshot on failure, writes logs, and attaches result files at cleanup.
- Uses Playwright MSTest's pooled per-worker browser with a fresh isolated context per test. `LAUNCH_PERSISTENT_CONTEXT` (legacy) launches a persistent profile per test and is ignored when `SHARE_BROWSER=true` or when running on an Azure DevOps agent.
- Settings: apply them once in an `[AssemblyInitialize]` setup class using the static `DomainSettings.SetDomainSettings`, `ApiSettings.SetSharedSettings`, `PlaywrightSettings.SetPlaywrightSettings`, and `SeleniumSettings.SetSeleniumSettings(context.Properties)` (see [getting started](getting-started.md#project-setup-convention)). The `PlaywrightBase.SetRunsettings(context)` / `SetPlaywrightSettings` / `SetDomainSettings` / `SetApiSettings` static helpers do the same from a `TestContext` if you prefer one call.
- Extension points: `UseSharedStorageState` + `SharedStorageState` (bring your own storage state), `AuthStateKey` (preload cached auth), `ContextOverride`.

### Playwright auth state cache

[`AuthStateCache`](../Upmc.Automation.Playwright/Auth/AuthStateCache.cs) is a static, thread-safe, single-flight cache of authenticated browser state:

| Member | Purpose |
|---|---|
| `GetOrCreateAsync(key, factory, ttl, ct)` | Return cached state or run the factory once per key |
| `TryGet(key, out state, ttl)` / `Set(key, state)` | Manual read/write |
| `Invalidate(key)` | Drop a key from memory and disk (for example when the app rejects the session) |
| `Clear()` | Drop everything (call from `[AssemblyCleanup]` if files must not persist) |
| `DefaultTimeToLive` | From `AUTH_STATE_TTL_MINUTES` (default 30) |

Most tests should use `PlaywrightBase.EnsureAuthenticatedAsync(key, loginAction, captureSessionStorage, timeToLive)` instead of calling the cache directly. Use keys like `user|app|environment` so different identities never share state. Persistence (`AUTH_STATE_PERSIST`) writes tokens to disk (git-ignored `.playwright-auth/`); leave it off in shared environments unless needed.

### Login helpers (Playwright)

| Method | Behavior |
|---|---|
| `LoginMicrosoftAndNavigate(appUrl, username, password, ...)` | UI sign-in through Microsoft. See [readiness semantics](#microsoft-sign-in-readiness). |
| `LoginSalesForce(url, b2c, options, salesForceDomainUrl, employerPlaceType, useApiLogin)` | With `useApiLogin: true` (default) obtains session cookies through the API (ROPC) and injects them; otherwise uses the login page. Requires an absolute HTTP(S) `url`. |
| `LoginPostAuthRoute(url, applicationId, tokenUri, b2c, options)` | Builds a pre-authenticated B2C login URL via ROPC and navigates to it. |

Login helpers take credentials as arguments; read them from runsettings parameters (see [getting started](getting-started.md#configure-runsettings)) and never hard-code them.

#### Microsoft sign-in readiness

`LoginMicrosoftAndNavigate` awaits sign-in submission through the logged `RunAndWait` helper and waits to leave the Microsoft login endpoint. It does not validate the consuming application's URL, content, or authentication readiness by default. A redirect to an application callback does not prove the application is authenticated or ready; consumers must assert their own dashboard content.

- Set `waitForApplicationUrl: true` to also wait for a final landing URL and DOM content. Pass the expected landing URL, not a callback URL. Origin and path must match (a trailing slash is ignored); query and fragment are checked when included in `appUrl`. Keep asserting application-specific authenticated content (for example the dashboard heading) after the helper returns.
- Additional verification prompts remain failures, and a closed original page is not treated as a successful login.
- `navigationTimeoutMs` (default 10,000 ms, must be positive) bounds sign-in submission and the subsequent Microsoft departure or optional landing wait. The click and shared URL-wait slices use one deadline in milliseconds.
- Sign in uses a trial locator click for actionability checks, followed by a native mouse click at the button's center. This avoids the locator's implicit navigation wait without relying on deprecated `NoWaitAfter`; the explicit URL wait owns redirect readiness. A button that disappears before submission is an error, not a successful login.
- Default completion observes navigation commit only, without waiting for the destination DOM; only the application opt-in waits for DOM content. No network-idle wait is used. Failure screenshots and network diagnostics can take additional bounded time.

### Page objects and helpers

- [`PageBase`](../Upmc.Automation.Playwright/Base/PageBase.cs): `GotoAsync`, `NewPageObject<T>`, `NavigateToPage<T>`, `RunAxeCheck`, `RunJsHeapCheck`, `LogAllNetworkInformation`. Derive your page objects from it.
- `IPage` extensions: `RunAndWait` (run an action, then wait using `WaitingOptions`), waiting helpers (`WaitForPageToLoad`, `WaitForURL`, `WaitForAngularToLoad`, `WaitForPreloaderCycle`, ...), `GetByTestId`, `GetBySel`, local-storage helpers, mock-route helpers (`MockDataGetRouteAsync`, `MockErrorRouteAsync`), Axe helpers. Files: [Extensions](../Upmc.Automation.Playwright/Extensions).
- `ILocator` extensions: role-based getters (`GetButton`, `GetTextbox`, ...), `Click`/`Fill`/`ClearAndFill` with waiting, `UploadFile`, and ag-Grid table readers (`GetAllTableDetails`, `GetTableHeaders`, ...).
- `WaitingOptions` ([enum](../Upmc.Automation.Playwright/Enums/WaitingOptions.cs)) selects how `RunAndWait` and the click/fill models wait.
- `Models/`: `ClickOptions`, `FillOptions`, `NavigateToPageOptions`, table models, `FocusTarget`, `TabOrderOptions`, mock route options.

## Selenium adapter

- [`SeleniumBase`](../Upmc.Automation.Selenium/Base/SeleniumBase.cs): static `SetRunsettings(TestContext)` returns `SeleniumSettings` (call it from your Selenium base class `TestInitialize`, as the sandbox does, or build the instance from `SeleniumSettings.SetSeleniumSettings`); exposes the `WebDriver`, logging, and the `ApplicationTimeouts` shortcuts (`FastTimeout`, `MediumTimeout`, `LongTimeout`, ...).
- [`TestAssemblyBase`](../Upmc.Automation.Selenium/Base/TestAssemblyBase.cs): assembly-level driver initialization and cleanup (`InitializeWebDriverInstance`, `CleanupAssembly`).
- [`PageObjectsBase`](../Upmc.Automation.Selenium/Base/PageObjectsBase.cs): base for page objects (`CreatePage<T>`, `GetWebControl<T>`, `GetWebControlWhenVisible<T>`, window/tab helpers, `RunAxeCheck`, `LogTestStep<T>`).
- [`WebDriverFactory`](../Upmc.Automation.Selenium/WebDriver/WebDriverFactory.cs) and the `*DriverTypeInstance` classes create Chrome, Edge, Firefox, Android, and iOS drivers from `SELENIUM_BROWSER_TYPE` / `SELENIUM_DRIVER_TYPE`.
- `WebControls/` (Standard, Angular, Orchid) and `Elements/`: typed wrappers over `IWebElement` (buttons, text boxes, tables, list boxes, ...). `InputSim/` provides native input simulation.
- [`SoftAssertions`](../Upmc.Automation.Selenium/Base/SoftAssertions.cs): see [assertions](assertions.md#soft-assertions-selenium-adapter).

### Selenium settings

Configured through `SELENIUM_*` runsettings parameters in [settings.runsettings](../settings.runsettings) (browser type, headless, implicit and page-load timeouts, window size, screenshots, reporting engine, driver cleanup). The parsed values are in [`SeleniumSettings`](../Upmc.Automation.Selenium/Settings/SeleniumSettings.cs).

## Logins package

[`Upmc.Automation.Logins`](../Upmc.Automation.Logins) holds Selenium page objects built on `PageObjectsBase` via `LoginsPageObjectsBase`:

| Area | Views |
|---|---|
| Sign-in | `B2CLoginView`, `LocalSigninView`, `PasswordView`, `EntrustLoginView`, `SiteCoreLoginView`, `CCBHPortalLoginView` |
| Challenge questions | `ChallengeQuestionsView`, `ChallengeQuestionsSettings` |
| Salesforce | `SalesForceLoginView`, `SalesForceSAMLView`, `SalesForceHomeView`, `SalesForceHeaderView`, `SalesForceAccountsView`, `SalesForceLeadsView`, `SalesForceSearchResultsView` |

All members are in the [Logins member reference](reference/logins.md).

## Api package

[`Upmc.Automation.Api`](../Upmc.Automation.Api) contains HTTP clients and models: authentication (OAuth B2C/client credentials, delegated access tokens, Salesforce, user sessions) and Azure DevOps REST areas (Build, Git, Pipelines, Packaging, Policy, and more, each split into `Library`, `Models`, `Service`). Playwright's `LoginSalesForce` and `LoginPostAuthRoute` build on `Upmc.Automation.Api.Authentication`. Configure it with `SetApiSettings(context, ApiSettingsToApply.*)`; the `AZURE...`, `OAUTH_*`, `APIM_*`, and `DEV_OPS_*` parameters are in the runsettings template. Browse the [Api member reference](reference/api.md).

## Domain package highlights

- Assertions and `BaseTest` / `BaseLog`: [assertions](assertions.md).
- `RetryHelper` (`Retry`, `RetryAction`, `RetryWithExceptions`) and the `TransientFaultHandling` policies.
- `MockData` generation (`GenerateMock<T>`, `GenerateMockMany<T>`) with aliases and overrides.
- `TotpCodeGenerator` for MFA codes, `ExcelReader`, database helpers (`DB/`), string/enum/date extensions, `DomainSettings` (URLs, environment name, logging and recorder flags, `IS_AGENT`).

Everything public is indexed in the [API reference map](api-reference-map.md).
