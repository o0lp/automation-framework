# Softly.Automation documentation

Softly.Automation is a QA automation testing framework for .NET, for API, browser, and end-to-end tests.

- [Getting started](getting-started.md): test-framework base classes, with an example for each runner.
- [Extending the base class](extending.md): shared setup for a team, assertion options, and existing base classes.
- [Running programs and reporting](running-and-reporting.md): desktop programs, budgets, split and retried suites, and merged reports.
- [Test pipeline from scratch](test-pipeline.md): smoke and regression suites in GitHub Actions, from an empty folder to a check of the live site.
- [Browser testing](browser-testing.md): optional Selenium and Playwright packages, waits, and screenshots of failed tests.
- [Development and releases](development.md): project layout, validation, and publication.

The adapters inherit Softly's lifecycle rather than implementing a second assertion scope. Fetchly, Waitr, Selenium, and Playwright are consumed through their own APIs; the browser packages do not manage browser lifetimes or introduce wrapper APIs.
