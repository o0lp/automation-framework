# Copilot Instructions

## Project Guidelines
- When redacting sensitive URL query parameters in logged URLs, handle password, client_secret, and pw parameters.

## Framework conventions
- Packages: Domain (core), Playwright and Selenium (adapters), Logins (Selenium page objects), Api (clients). Target net10.0, MSTest.
- Project convention: one `[AssemblyInitialize]` setup class applies runsettings (`DomainSettings.SetDomainSettings`, `ApiSettings.SetSharedSettings`, `PlaywrightSettings.SetPlaywrightSettings`, `SeleniumSettings.SetSeleniumSettings` with `context.Properties`); project base classes (`PlaywrightBaseTest : PlaywrightBase`, `SeleniumBaseTest : SeleniumBase`, `ApiBaseTest : ApiBase`) hold per-test setup and login; test classes inherit them and have no `[ClassInitialize]`. Reference: AE-Automation-Sandbox `Automation/Automation.Tests/Setup`.
- Assert with `Verify(actual).Equals/Contains/IsTrue(..., "message")` so results are logged; use `SoftAssertions` in Selenium for multi-check tests. See `docs/assertions.md`.
- Reuse logins with `EnsureAuthenticatedAsync(key, loginAction)` (key per user/app/environment); invalidate with `AuthStateCache.Invalidate(key)`. Login helpers: `LoginMicrosoftAndNavigate` (assert app content afterwards; see `docs/framework-adapters.md`), `LoginSalesForce`, `LoginPostAuthRoute`.
- Settings come from runsettings `TestRunParameters` (`SHARE_BROWSER`, `TRACE_MODE`, `AUTH_STATE_*`, `SELENIUM_*`). Never hard-code or log credentials.
- Do not invent APIs: confirm in `docs/api-reference-map.md` or the source.

## Documentation
- Any public API change (type, member, signature) must update the docs in the same PR: run `powershell -NoProfile -File scripts\check-docs.ps1 -Update`, then `scripts\check-docs.ps1` until it passes. Update README/guides when behavior changes. See `docs/maintaining-docs.md`.