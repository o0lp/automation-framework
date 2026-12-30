# Softly.Automation.Execution

Test runner and reporting tools for QA automation in .NET. Use it from a small console project to run a whole test suite, in CI or locally, and get one report and one exit code.

- **Split a slow suite** into several processes that run at the same time.
- **Retry failures and list flaky tests**, instead of hiding them.
- **Run desktop programs** with a time limit, and check their measurements against performance budgets.
- **Find what has no test.** Tests note the pages, controls, or addresses that they used, and a gap fails the run.
- **Paste failures into your bug tracker.** Each failure in the report is a finished bug report in a block of its own, with a copy button on GitHub.
- **Write one report** in Markdown and JUnit XML from TRX files, NUnit XML files, and your own results.

A crash, a timeout, or a missing result always counts as a failure. It works with NUnit, MSTest, and xUnit test projects that run on VSTest, needs .NET 8 or later, and has no dependencies.

## Install

```shell
dotnet add package Softly.Automation.Execution
```

## Run a suite

Build the test project first, then run this console program:

```csharp
using Softly.Automation.Execution;

var results = await DotNetTestRunner.RunAsync(new("tests/bin/Release/net8.0/Shop.Tests.dll", "TestResults")
{
    Processes = 4,
    Retries = 1,
    Timeout = TimeSpan.FromMinutes(20),
});

var report = new TestReport("Shop checks", results);
ReportWriter.Write(report, "TestResults/report");
return report.ExitCode;
```

The [guide](https://automation-framework.o0lp.com/docs/running-and-reporting.html) covers desktop programs, budgets, coverage, and GitHub Actions.

## More

- [Getting started](https://automation-framework.o0lp.com/docs/getting-started.html)
- [Bug reports from failed tests](https://automation-framework.o0lp.com/docs/bug-reports.html)
- [Shared setup for a team](https://automation-framework.o0lp.com/docs/extending.html)
- [Browser testing with Playwright or Selenium](https://automation-framework.o0lp.com/docs/browser-testing.html)
- [Mobile testing for Android and iOS](https://automation-framework.o0lp.com/docs/mobile-testing.html)
- [Set up a test pipeline from scratch](https://automation-framework.o0lp.com/docs/test-pipeline.html)
- [Split, retry, and report a test suite](https://automation-framework.o0lp.com/docs/running-and-reporting.html)
- [Documentation website](https://automation-framework.o0lp.com/)
- [All packages and source code](https://github.com/o0lp/automation-framework)
- [Changelog](https://github.com/o0lp/automation-framework/blob/main/changelog.md)

Free and MIT licensed. If it helps your team, please consider [sponsoring on GitHub](https://github.com/sponsors/o0lp) or [buying me a coffee](https://buymeacoffee.com/greggismonb).
