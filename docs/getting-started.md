# Getting started with .NET test automation

## A new test project

Start a new test project from the template. Its sample tests pass right away:

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --browser selenium
dotnet test Shop.Tests
```

`--runner` is `nunit`, `mstest`, or `xunit`, and `--browser` is `none`, `playwright`, or `selenium`. Playwright also needs its [browsers](https://playwright.dev/dotnet/docs/browsers) installed. Add `--mobile` for a test of an Android or iOS app. It needs [Appium and a device or emulator](mobile-testing.md), and version 0.7.0 or later of the template.

The project holds a base class for shared setup, an API test, and with a browser also a page object and a browser test. They run against a small sample site on your computer. Set the `BASE_URL` environment variable to test your own site.

## An existing test project

Add the adapter package matching your test framework, as well as that framework's normal test SDK and runner. For example, for NUnit:

```shell
dotnet add package Softly.Automation.NUnit
```

With MSTest or xUnit v3, update the framework first, for example with `dotnet add package MSTest`. These adapters need MSTest 4.5.3 or xUnit v3 4.0.4 at least. With an older version, `dotnet test` can report that no test is available.

Then inherit `SoftlyTest`. The name is the same for every framework; only the namespace differs:

| Framework | Package and namespace |
|---|---|
| MSTest | `Softly.Automation.MSTest` |
| NUnit | `Softly.Automation.NUnit` |
| xUnit v2 | `Softly.Automation.XUnit` |
| xUnit v3 | `Softly.Automation.XUnit.V3` |

Use the framework's usual test attributes. For xUnit, accept the framework's `ITestOutputHelper` in your test class constructor and pass it to the base constructor. The v2 helper lives in `Xunit.Abstractions`, while the v3 helper lives in `Xunit`.

## Examples

With NUnit:

```csharp
using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Extensions;

public sealed class OrderTests : SoftlyTest
{
    [Test]
    public void ReportsEveryFailure()
    {
        var order = (Status: "Open", Lines: 2);

        order.Status.IsEqualTo("Open");
        order.Lines.IsEqualTo(2);
    }
}
```

With xUnit v3. For xUnit v2, use `Softly.Automation.XUnit` and `Xunit.Abstractions`:

```csharp
using Softly.Automation.XUnit.V3;
using Softly.Extensions;
using Xunit;

public sealed class OrderTests(ITestOutputHelper output) : SoftlyTest(output)
{
    [Fact]
    public void ReportsEveryFailure()
    {
        var order = (Status: "Open", Lines: 2);

        order.Status.IsEqualTo("Open");
        order.Lines.IsEqualTo(2);
    }
}
```

The [README](https://github.com/o0lp/automation-framework/blob/main/README.md#quick-start) has an MSTest example. A failed assertion is recorded and the test continues. The test fails at the end with every recorded failure.

## How the base classes work

The names from 0.3.0, such as `AutomationNUnitTests`, still work and behave the same.

The base classes inherit the corresponding Softly adapter, which owns assertion logging and reports recorded failures at test cleanup or disposal. See [Softly's adapter guide](https://github.com/o0lp/Softly/blob/main/docs/framework-adapters.md) for lifecycle and configuration details. Use [Fetchly](https://github.com/o0lp/fetchly) to send requests and [Waitr](https://github.com/o0lp/waitr) for asynchronous condition polling. Dispose Fetchly responses and await asynchronous operations.

A test that forgets the base class has no place to report a failed assertion. Set the environment variable `SOFTLY_REQUIRE_SCOPE=true` in your test run to make Softly throw in such a test, so that it cannot pass by mistake.

## Next steps

- [Test an API from start to finish](api-testing.md), with examples that you can run as they are.
- [Share setup across a team](extending.md), or keep a base class that you already have.
- [Test in a browser](browser-testing.md) and keep a screenshot when a test fails.
- [Test Android and iOS apps](mobile-testing.md), and websites on phones.
- [Set up a test pipeline](test-pipeline.md) with smoke and regression suites, from scratch.
- [Split, retry, and report a suite](running-and-reporting.md), locally or in GitHub Actions.
