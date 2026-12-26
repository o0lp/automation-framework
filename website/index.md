---
_layout: landing
title: QA automation testing framework
---

# A QA automation testing framework for .NET

Write API, browser, and end-to-end tests in C#. When a test finds three problems, it reports all three, not only the first.

[Get started](../docs/getting-started.md) · [See it on GitHub](https://github.com/o0lp/automation-framework)

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --browser selenium
dotnet test Shop.Tests
```

These commands create a test project with a working API test and a browser test, and run them.

## A test looks like this

```csharp
using Fetchly;
using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Extensions;

public sealed class OrderTests : SoftlyTest
{
    [Test]
    public async Task ReturnsTheOrder()
    {
        var request = new ServiceRequest { Route = "https://example.test/api/orders/42" };
        using var response = await request.ExecuteAsync();

        response.HttpStatusCode.IsOk();
        response.Content.ContainsText("42");
        response.Content.ContainsText("Shipped");
    }
}
```

Each check is recorded and the test continues. At the end, the test fails with every check that failed.

## What you get

- **Every failure from one run.** Soft assertions come from [Softly](https://github.com/o0lp/Softly). Inherit `SoftlyTest` and use your usual test attributes.
- **API and browser checks in one test.** Send requests with [Fetchly](https://github.com/o0lp/fetchly), and use [Playwright or Selenium](../docs/browser-testing.md) directly, without a wrapper.
- **No fixed delays.** [Waitr](https://github.com/o0lp/waitr) waits until a condition is met.
- **Faster suites and honest reports.** [Split a suite](../docs/running-and-reporting.md) into parallel processes, retry failures, and see flaky tests by name. A crash or a missing result always counts as a failure.
- **Room for your team.** [Put shared setup in your own base class](../docs/extending.md), or keep the one you have.

## Common questions

### Which test frameworks does it work with?

NUnit, MSTest, xUnit v2, and xUnit v3. The base class has the same name in all of them.

### Can I add it to tests that I already have?

Yes. Add the package for your test framework and change the base class of one test class at a time. Your other tests keep working as before.

### Which versions of .NET are supported?

The packages target .NET 8, 9, 10, and 11, and .NET Standard 2.0 and 2.1. `Softly.Automation.Execution` needs .NET 8 or later.

### What does it cost?

Nothing. It is open source under the MIT license.
