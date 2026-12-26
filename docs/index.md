# QA.Automation documentation

This repository starts with the same solution, centrally managed package versions, multi-targeted projects, and CI layout as Softly.

- [Getting started](getting-started.md): test-framework base classes and dependency usage.
- [Running programs and reporting](running-and-reporting.md): desktop programs, budgets, split and retried suites, and merged reports.
- [Browser testing](browser-testing.md): optional Selenium and Playwright packages and waits.
- [Development and releases](development.md): project layout, validation, and publication.

The adapters inherit Softly's lifecycle rather than implementing a second assertion scope. Fetchly, Waitr, Selenium, and Playwright are consumed through their own APIs; the browser packages do not manage browser lifetimes or introduce wrapper APIs.
