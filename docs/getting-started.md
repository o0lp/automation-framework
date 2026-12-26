# Getting started

Add the adapter package matching your test framework, as well as that framework's normal test SDK and runner. Packages are not yet published; during development use project references or a [local NuGet feed](development.md#using-the-packages-before-they-are-published).

| Framework | Namespace | Base class |
|---|---|---|
| MSTest | `QA.Automation.MSTest` | `AutomationMSTests` |
| NUnit | `QA.Automation.NUnit` | `AutomationNUnitTests` |
| xUnit v2 | `QA.Automation.XUnit` | `AutomationXUnitTests` |
| xUnit v3 | `QA.Automation.XUnit.V3` | `AutomationXUnitV3Tests` |

Use the framework's usual test attributes. For xUnit, accept the framework's `ITestOutputHelper` in your test class constructor and pass it to the base constructor. The v2 helper lives in `Xunit.Abstractions`, while the v3 helper lives in `Xunit`.

## Examples

With NUnit:

```csharp
using NUnit.Framework;
using QA.Automation.NUnit;
using Softly.Extensions;

public sealed class OrderTests : AutomationNUnitTests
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

With xUnit v3. For xUnit v2, use `QA.Automation.XUnit`, `AutomationXUnitTests`, and `Xunit.Abstractions`:

```csharp
using QA.Automation.XUnit.V3;
using Softly.Extensions;
using Xunit;

public sealed class OrderTests(ITestOutputHelper output) : AutomationXUnitV3Tests(output)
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

The [README](../README.md#quick-start) has an MSTest example. A failed assertion is recorded and the test continues. The test fails at the end with every recorded failure.

## How the base classes work

The base classes inherit the corresponding Softly adapter, which owns assertion logging and reports recorded failures at test cleanup or disposal. See [Softly's adapter guide](https://github.com/o0lp/Softly/blob/main/docs/framework-adapters.md) for lifecycle and configuration details. Use [Fetchly](https://github.com/o0lp/fetchly) to send requests and [Waitr](https://github.com/o0lp/waitr) for asynchronous condition polling. Dispose Fetchly responses and await asynchronous operations.

A test that forgets the base class has no place to report a failed assertion. Set the environment variable `SOFTLY_REQUIRE_SCOPE=true` in your test run to make Softly throw in such a test, so that it cannot pass by mistake.

## Next steps

- [Test in a browser](browser-testing.md) and keep a screenshot when a test fails.
- [Split, retry, and report a suite](running-and-reporting.md), locally or in GitHub Actions.
