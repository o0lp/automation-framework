---
applyTo: "**/*Tests*/**/*.cs,**/*Test*.cs"
---
# Writing tests with Upmc.Automation

- Settings are applied once in an `[AssemblyInitialize]` setup class; do not add `[ClassInitialize]`/`SetRunsettings` to test classes. Playwright: `[TestClass] class X : AppPlaywrightBaseTest` where the base derives from `PlaywrightBase` and does navigation/login in `[TestInitialize]`. Selenium: base derives from `SeleniumBase`, page objects from `PageObjectsBase`. API: base derives from `ApiBase`.
- Use `Verify(actual).Equals(expected, "message")`, `.Contains`, `.IsTrue`, `.IsFalse`; always supply a message.
- Authenticate with `await EnsureAuthenticatedAsync(key, () => LoginMicrosoftAndNavigate(...))`; key is `user|app|environment`. After login assert application-specific content.
- Prefer role/test-id locators (`GetByTestId`, `GetByRole`) and `RunAndWait`/`WaitFor*` helpers over fixed delays.
- Read credentials from runsettings parameters; never commit secrets.
- Templates: `docs/templates/test-templates.md`; cheat sheet: `docs/cheat-sheet.md`.
