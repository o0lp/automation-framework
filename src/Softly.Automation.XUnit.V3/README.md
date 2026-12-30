# Softly.Automation.XUnit.V3

A QA automation testing framework for .NET with xUnit v3. Write API, browser, mobile, and end-to-end tests in C#. A test keeps going after a failed check and reports every failure at the end, not only the first.

It brings together [Softly](https://github.com/o0lp/Softly) for soft assertions, [Fetchly](https://github.com/o0lp/fetchly) for HTTP requests, and [Waitr](https://github.com/o0lp/waitr) for waits that end as soon as a condition is met.

## Install

In a test project that already runs xUnit v3 tests:

```shell
dotnet add package Softly.Automation.XUnit.V3
```

## Write a test

Inherit `SoftlyTest` and use the usual xUnit v3 attributes:

```csharp
using Fetchly;
using Softly.Automation.XUnit.V3;
using Softly.Extensions;
using Xunit;

public sealed class OrderTests(ITestOutputHelper output) : SoftlyTest(output)
{
    [Fact]
    public async Task ReturnsTheOrder()
    {
        var request = new ServiceRequest { Route = "https://example.test/api/orders/42" };
        using var response = await request.ExecuteAsync(TestContext.Current.CancellationToken);

        response.HttpStatusCode.IsOk();
        response.Content.ContainsText("42");
    }
}
```

If both checks fail, the test reports both. Replace the example URL with one of your own.

## Paste the failure into a bug report

The message of a failed test is a finished bug report: a title, the steps, the expected and actual results, the last requests with a `curl` command, and the build. Copy it from the output of your pipeline into Jira, Azure Boards, or a GitHub issue. There is nothing to edit, and tokens and passwords are masked. [See an example](https://automation-framework.o0lp.com/docs/bug-reports.html).

To test in a browser as well, add `Softly.Automation.Playwright` or `Softly.Automation.Selenium`. To test Android and iOS apps, add `Softly.Automation.Appium`. For xUnit v2, use `Softly.Automation.XUnit`.

## More

- [Getting started](https://automation-framework.o0lp.com/docs/getting-started.html)
- [Bug reports from failed tests](https://automation-framework.o0lp.com/docs/bug-reports.html)
- [Shared setup for a team](https://automation-framework.o0lp.com/docs/extending.html)
- [Browser testing with Playwright or Selenium](https://automation-framework.o0lp.com/docs/browser-testing.html)
- [Mobile testing for Android and iOS](https://automation-framework.o0lp.com/docs/mobile-testing.html)
- [Split, retry, and report a test suite](https://automation-framework.o0lp.com/docs/running-and-reporting.html)
- [Documentation website](https://automation-framework.o0lp.com/)
- [All packages and source code](https://github.com/o0lp/automation-framework)
- [Changelog](https://github.com/o0lp/automation-framework/blob/main/changelog.md)

Free and MIT licensed. If it helps your team, please consider [sponsoring on GitHub](https://github.com/sponsors/o0lp) or [buying me a coffee](https://buymeacoffee.com/greggismonb).
