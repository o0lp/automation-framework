# Changelog

## Unreleased

- Add `QA.Automation.Execution`: run desktop programs with a time limit, check measured budgets, split a suite across processes, run failed tests again without hiding flaky ones, and merge TRX and NUnit results into Markdown and JUnit reports.
- Update Softly and its test adapters to 1.0.0. `AutomationMSTests` now inherits `SoftlyMSTest`, which replaces the obsolete `SoftlyMSTestTest`.
- Test the NUnit adapter with NUnit 5.0.0 and NUnit3TestAdapter 6.4.0.
- Check the packed packages in CI by using them from a separate project.
- Prepare version-tagged NuGet publishing with NuGet Trusted Publishing.
- Add GitHub Sponsors and Buy Me a Coffee links to the README and packed package documentation.
- Update Softly and its test adapters to 0.5.0 and use its named HTTP status assertions.
- Add optional Selenium and Playwright packages with their corresponding Waitr integrations.
- Configure weekly Dependabot updates for NuGet and GitHub Actions.
- Start the solution with shared Softly, Fetchly, and Waitr dependencies and MSTest, NUnit, xUnit v2, and xUnit v3 base classes.
- Add runner smoke tests, documentation, package metadata, and CI workflows.
