# Migration guides

## From plain Playwright MSTest (`PageTest`)

1. Add `Upmc.Automation.Playwright`.
2. Change the base class from `PageTest` to `PlaywrightBase` (it extends `PageTest`, so `Page`, `Context`, and `Expect` still work).
3. Add an `[AssemblyInitialize]` setup class that applies the settings (`DomainSettings.SetDomainSettings`, `PlaywrightSettings.SetPlaywrightSettings`, ...; see [project setup](getting-started.md#project-setup-convention)) and add framework parameters to your runsettings ([sample](templates/sample.runsettings)). Test classes then need no `[ClassInitialize]`.
4. Replace `Assert.*`/`Expect` for results you want in the report with `Verify(...)` ([assertions](assertions.md)).
5. Replace per-test login code with `EnsureAuthenticatedAsync`.
6. Use `RunAndWait` and the `WaitFor*` extensions instead of ad hoc delays.

## From raw Selenium/WebDriver

1. Add `Upmc.Automation.Selenium` (and `Upmc.Automation.Logins` if you need the sign-in views).
2. Move driver creation to `TestAssemblyBase.InitializeWebDriverInstance(settings)` driven by `SELENIUM_*` parameters.
3. Move page classes to `PageObjectsBase`; wrap elements with `WebControls`/`Elements` types.
4. Replace hard sleeps with the `ApplicationTimeouts` waits; use `SoftAssertions` for multi-check tests.

## From Selenium to Playwright (both adapters in this repo)

| Selenium | Playwright |
|---|---|
| `SeleniumBase` | `PlaywrightBase` |
| `PageObjectsBase` | `PageBase` |
| `WebControls`/`Elements` | `ILocator` extensions |
| `SoftAssertions` | `Verify(...)` |
| Logins views | `LoginMicrosoftAndNavigate`, `LoginSalesForce`, `LoginPostAuthRoute` |
| `SELENIUM_*` settings | `PlaywrightSettings`, `PLAYWRIGHT_*` overrides |

Both adapters share `Domain` (logging, retry, mock data), so test data and helpers carry over. Migrate one page object at a time.

## Upgrading package versions

Read [changelog.md](../changelog.md) before upgrading. Highlights of 1.6.0: `AuthStateCache` and `PlaywrightBase.EnsureAuthenticatedAsync`, `TRACE_MODE`, `AUTH_STATE_*` and `SHARE_BROWSER` settings. Keep all five packages on the same version. After upgrading, rebuild and review the [API reference map](api-reference-map.md) for changed members; this document does not list per-version breaking changes beyond the changelog.
