# Softly.Automation documentation

Softly.Automation is a QA automation testing framework for .NET, for API, browser, mobile, and end-to-end tests.

- [Getting started](getting-started.md): test-framework base classes, with an example for each runner.
- [Test an API](api-testing.md): a small project from start to finish, with a base class, a normal case, and an error.
- [Extending the base class](extending.md): shared setup for a team, assertion options, and existing base classes.
<<<<<<< HEAD
<<<<<<< HEAD
- [Bug reports](bug-reports.md): failures that can be pasted into a work item, what is in them, and how secrets stay out.
=======
- [Run tests in parallel](parallel-tests.md): what each test may not share, and how to find tests that depend on each other.
- [Find out why a test failed](failed-tests.md): from the report to a test that fails only on the build server.
>>>>>>> origin/main
=======
- [Bug reports](bug-reports.md): failures that can be pasted into a work item, what is in them, and how secrets stay out.
- [Run tests in parallel](parallel-tests.md): what each test may not share, and how to find tests that depend on each other.
- [Find out why a test failed](failed-tests.md): from the report to a test that fails only on the build server.
>>>>>>> origin/claude/project-thread-9bxguy
- [Running programs and reporting](running-and-reporting.md): desktop programs, budgets, split and retried suites, and merged reports.
- [Test pipeline from scratch](test-pipeline.md): smoke and regression suites in GitHub Actions, from an empty folder to a check of the live site.
- [Browser testing](browser-testing.md): optional Selenium and Playwright packages, waits, and screenshots of failed tests.
- [Mobile testing](mobile-testing.md): Android and iOS apps with Appium, websites on phones, and emulators in GitHub Actions.
- [Development and releases](development.md): project layout, validation, and publication.

The adapters inherit Softly's lifecycle rather than implementing a second assertion scope. Fetchly, Waitr, Selenium, Playwright, and Appium are consumed through their own APIs; the browser and mobile packages do not manage the lifetime of browsers or apps or introduce wrapper APIs.
