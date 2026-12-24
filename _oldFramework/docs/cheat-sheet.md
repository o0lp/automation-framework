# Cheat sheet

## Settings (runsettings `TestRunParameters`)

| Parameter | Default | Effect |
|---|---|---|
| `SHARE_BROWSER` | off | Share a browser across tests |
| `TRACE_MODE` | - | `on`, `off`, or `retain-on-failure` Playwright traces |
| `LAUNCH_PERSISTENT_CONTEXT` | off | Legacy persistent profile per test (ignored with `SHARE_BROWSER` or on agents) |
| `AUTH_STATE_TTL_MINUTES` | 30 | Auth cache lifetime |
| `AUTH_STATE_PERSIST` | off | Persist auth state to disk |
| `AUTH_STATE_DIRECTORY` | `.playwright-auth` | Where persisted state lives |
| `PRELOADER_SELECTOR` | `div.loading-screen` | Spinner used by `WaitForPreloaderCycle` |
| `PRELOADER_APPEARANCE_TIMEOUT_SECONDS` | 30 | Wait for spinner to appear |
| `ENABLE_OBSERVED_NAVIGATION_RECORDER` | true | Observed-navigation recording |
| `SELENIUM_*` | see runsettings | Selenium browser/timeouts/screenshots |

## Common calls

| Goal | Call |
|---|---|
| Load all settings | Once in an `[AssemblyInitialize]` setup class: `DomainSettings.SetDomainSettings`, `ApiSettings.SetSharedSettings`, `PlaywrightSettings.SetPlaywrightSettings`, `SeleniumSettings.SetSeleniumSettings` (no `[ClassInitialize]` in tests) |
| Assert | `Verify(x).Equals(expected, "message")`, `.IsTrue`, `.Contains`, ... |
| Reuse login | `await EnsureAuthenticatedAsync(key, loginAction)` |
| Microsoft login | `LoginMicrosoftAndNavigate(...)` (+ `waitForApplicationUrl: true`) |
| Salesforce login | `LoginSalesForce(...)` |
| Click and wait | `locator.Click(...)` / `page.RunAndWait(...)` |
| Wait helpers | `WaitForPageToLoad`, `WaitForURL`, `WaitForPreloaderCycle` |
| Mock network | `MockDataGetRouteAsync`, `MockErrorRouteAsync` |
| Accessibility | `page.RunAxe(...)`, `TestTabOrder`, `TestFocusWrap` |
| Retry | `RetryHelper.Retry`, `RetryAction`, `RetryWithExceptions` |
| Fake data | `GenerateMock<T>()`, `GenerateMockMany<T>()` |
| TOTP | `TotpCodeGenerator` |
| Selenium soft asserts | `new SoftAssertions(this, name, true)` ... `AssertNoErrorsOrExceptions()` |

Exact signatures: [API reference map](api-reference-map.md).
