# Changelog

## Unreleased

- Python and TypeScript: a test that ends the process with the exit code of success, such as `os._exit(0)` in pytest or `process.exit(0)` in `node:test`, fails the run. Before, the run was a success although tests never ran. Java and .NET already failed it.
- TypeScript: an empty `node:test` file is skipped instead of passing as a test. A run with only empty files fails, and a file with no tests doesn't hide the results of other files.

## 0.8.0 (2026-12-30)

- A failed test is a finished bug report that can be pasted into a work item without editing. Its message has the steps, the expected and actual results, the last requests with their bodies, a `curl` command, and the build, with secrets masked. `SoftlyTest` does this in all four test framework packages. See [Bug reports](https://automation-framework.o0lp.com/docs/bug-reports.html).
- `SoftlyTest` now writes the requests of Fetchly and the waits of Waitr to the test output, and response bodies to the report of a failed test. Set `TestRecorder.Enabled` to `false` to keep them out, or `SOFTLY_BUG_REPORTS=false` for the short list of failures of version 0.7.0.
- Add `TestRecorder` to `Softly.Automation`, for tests with a base class of their own.
- Each failure in the `summary.md` of `Softly.Automation.Execution` is a bug report in a block with a copy button on GitHub. Add `TestCaseResult.BugReport`, and read it from TRX and NUnit files.
- Update Softly to 1.2.1, and Fetchly and Waitr to 1.2.0.

## 0.7.0 (2026-12-27)

- Add `Softly.Automation.Appium` for tests of Android and iOS apps, and of websites in the browser of a device. It brings Appium's client for .NET and Waitr's waits.
- Add `--mobile` to `dotnet new softly-tests`. The new project gets a base class, a screen object, and a test that runs on Android and iOS.
- Document [mobile testing](https://automation-framework.o0lp.com/docs/mobile-testing.html): set-up, locators, waits, gestures, screenshots, emulated phones, and emulators in GitHub Actions.
- Update Softly and its test adapters to 1.1.1. With NUnit 5, a failed soft assertion no longer hides an exception later in the same test.

## 0.6.0 (2026-12-27)

- Add `CoverageEvidence` and `CoverageItem` to `Softly.Automation.Execution`. Each test notes what it did, such as the pages it opened, and the run fails when a page, control, or address has no passing test.
- Document how to [set up a test pipeline from scratch](https://automation-framework.o0lp.com/docs/test-pipeline.html).
- Link the packages to the new address of the documentation website, [automation-framework.o0lp.com](https://automation-framework.o0lp.com/).

## 0.5.1 (2026-12-26)

- Link the packages and their pages on NuGet to the new [documentation website](https://o0lp.github.io/automation-framework/). No code changed.

## 0.5.0 (2026-12-26)

Version 0.4.0 was not published. Its changes are part of this version.

- Add `Softly.Automation.Templates`. `dotnet new softly-tests` creates a test project with a working API test, and optionally a Playwright or Selenium browser test, for NUnit, MSTest, or xUnit v3.
- Add `SoftlyTest`, one base class name that is the same in all four test framework packages. `AutomationMSTests`, `AutomationNUnitTests`, `AutomationXUnitTests`, and `AutomationXUnitV3Tests` still work and now inherit it.
- Describe each package on NuGet as part of a QA automation testing framework, with a page, a title, and search tags of its own.
- Document how a team can share setup, change the assertion options, or keep its own base class.
- Fail packing when a change breaks the API of the last published version.

## 0.3.0 (2026-12-26)

The first version on nuget.org.

- Rename the packages and namespaces from `QA.Automation` to `Softly.Automation`, for example `QA.Automation.NUnit` to `Softly.Automation.NUnit`. Type names are unchanged. If you used the packages from source or from a local folder, update the package names and the `using` lines.
- Fail the publish job, and show the reason, when nuget.org refuses a package.

## 0.2.0 (2026-12-26)

Tagged on GitHub only. nuget.org refused the `QA.Automation` packages, so none were published.

- Fix `TestResultFiles.ReadTrx` and `DotNetTestRunner` counting a failed xUnit test a second time as a failure of the run. A flaky xUnit test that passed when run again no longer fails the report. A failed fixture cleanup still does.
- Fix `DotNetTestRunner` returning no results, instead of the documented error, when the filter in a `.runsettings` file matched no test.
- Fix `ProcessRunner` sometimes losing output on Windows when many programs run at once.
- Test `DotNetTestRunner` with MSTest and xUnit as well as NUnit, and require 91% line coverage of `QA.Automation.Execution`.
- Add a package icon and validate that each package's target frameworks offer a compatible API.
- Check every package from a separate project in CI and before publishing. Attach provenance and SBOMs to releases.
- Test on macOS, and scan the code with CodeQL.
- Document each runner's base class, screenshots of failed browser tests, and use in GitHub Actions.
- Add agent instructions, a security policy, a code of conduct, and issue and pull request templates.
- Add `QA.Automation.Execution`: run desktop programs with a time limit, check measured budgets, split a suite across processes, run failed tests again without hiding flaky ones, and merge TRX and NUnit results into Markdown and JUnit reports.
- Update Softly and its test adapters, Fetchly, and Waitr to 1.1.0. Failed assertions now show the source file and line.
- `AutomationMSTests` now inherits `SoftlyMSTest`, which replaces the obsolete `SoftlyMSTestTest`.
- Test the NUnit adapter with NUnit 5.0.0 and NUnit3TestAdapter 6.4.0.
- Check the packed packages in CI by using them from a separate project.
- Prepare version-tagged NuGet publishing with NuGet Trusted Publishing.
- Add GitHub Sponsors and Buy Me a Coffee links to the README and packed package documentation.

## 0.1.0 (2026-12-24)

Tagged on GitHub only. No packages were published.

- Update Softly and its test adapters to 0.5.0 and use its named HTTP status assertions.
- Add optional Selenium and Playwright packages with their corresponding Waitr integrations.
- Configure weekly Dependabot updates for NuGet and GitHub Actions.
- Start the solution with shared Softly, Fetchly, and Waitr dependencies and MSTest, NUnit, xUnit v2, and xUnit v3 base classes.
- Add runner smoke tests, documentation, package metadata, and CI workflows.
