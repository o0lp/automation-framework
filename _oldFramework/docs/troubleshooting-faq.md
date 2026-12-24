# Troubleshooting and FAQ

## Settings are empty or null
Make sure your `[AssemblyInitialize]` setup class applies the settings (`DomainSettings.SetDomainSettings(context.Properties)`, `PlaywrightSettings.SetPlaywrightSettings(...)`, etc.) and pass `--settings your.runsettings` (or configure the runsettings in your IDE). Parameters not present in `<TestRunParameters>` use their defaults.

## Tests are logged in but the app shows the sign-in page
Leaving the Microsoft endpoint is not proof the app is authenticated. Use `waitForApplicationUrl: true` and assert application content. See [Microsoft sign-in readiness](framework-adapters.md#microsoft-sign-in-readiness).

## Cached login is rejected by the app
Call `AuthStateCache.Invalidate(key)` and log in again. Lower `AUTH_STATE_TTL_MINUTES` if sessions expire sooner than 30 minutes. Use distinct keys per user/app/environment.

## Auth state is not restored for sessionStorage
Playwright storage state excludes `sessionStorage`; pass `captureSessionStorage: true` to `EnsureAuthenticatedAsync` (best effort, single origin).

## Persistent browser profile launches fail on the pipeline
Persistent contexts are disabled on Azure DevOps agents (`TF_BUILD`). Use `SHARE_BROWSER` plus auth state caching.

## No trace file
Set `TRACE_MODE` to `on` or `retain-on-failure`. When tracing starts, unsuccessful and inconclusive tests save a trace in `Reporting\Trace` (resolved by `Helper.GetTracePath()`) and attach it to the test result. With `on`, setting `TraceOnPass` also saves passing traces. Check the test output for trace-save or attachment errors and confirm the pipeline publishes test result attachments. Traces can contain sensitive page and network data; restrict artifact access.

## Playwright page, context, or browser closed unexpectedly
Check the timestamped `Playwright lifecycle` lines in test output. They distinguish page crashes, page/context closure, and browser disconnection, and indicate whether cleanup had started. A browser disconnection can result from a crash or an explicit close; correlate the timestamp with agent and browser process logs. If the Playwright connection is lost before cleanup, stopping and saving the trace may fail.

## A failed assertion did not stop the test immediately
`Verify(...)` assertions are logged and evaluated at test cleanup, so later steps may still run. Use `Assert` or throw if later steps depend on the result.

## Selenium driver processes linger
Check `SELENIUM_SKIP_GLOBAL_DRIVER_CLEANUP` and make sure `TestAssemblyBase` cleanup runs.

## Framework clipboard tests cannot run on an agent
The framework clipboard tests perform an independent browser clipboard check before exercising copy/cut/paste actions. On Azure DevOps agents, a rejected copy or an empty baseline paste marks the test inconclusive, not passed. Use an interactive agent with clipboard access and check browser policy and competing clipboard users. Non-empty mismatches and failures after a successful availability check remain test failures.

## Secrets showing in logs
Credentials must come from runsettings tokens or secret stores. Logged URLs should have `password`, `client_secret`, and `pw` query parameters redacted. Do not enable Playwright `DEBUG=pw:api` for real credentials: Playwright API logs can contain filled passwords and OAuth tokens in URL fragments, regardless of pipeline secret masking. Traces and screenshots can also contain secrets; restrict access, remove exposed artifacts according to your incident procedures, and rotate exposed credentials and revoke sessions.

## FAQ
- **Playwright or Selenium?** New web work: Playwright. Mobile or existing Selenium suites: Selenium. See [framework adapters](framework-adapters.md).
- **Where is the full API?** [API reference map](api-reference-map.md).
- **How do I keep docs current?** [Maintaining the docs](maintaining-docs.md).
