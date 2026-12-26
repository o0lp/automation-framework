# Getting started

Add the adapter package matching your test framework, as well as that framework's normal test SDK and runner. Packages are not yet published; during development use project references or a [local NuGet feed](development.md#using-the-packages-before-they-are-published).

| Framework | Namespace | Base class |
|---|---|---|
| MSTest | `QA.Automation.MSTest` | `AutomationMSTests` |
| NUnit | `QA.Automation.NUnit` | `AutomationNUnitTests` |
| xUnit v2 | `QA.Automation.XUnit` | `AutomationXUnitTests` |
| xUnit v3 | `QA.Automation.XUnit.V3` | `AutomationXUnitV3Tests` |

Use the framework's usual test attributes. For xUnit, accept the framework's `ITestOutputHelper` in your test class constructor and pass it to the base constructor. The v2 helper lives in `Xunit.Abstractions`, while the v3 helper lives in `Xunit`.

The base classes inherit the corresponding Softly adapter, which owns assertion logging and reports recorded failures at test cleanup or disposal. See [Softly's adapter guide](https://github.com/o0lp/Softly/blob/main/docs/framework-adapters.md) for lifecycle and configuration details. Use [Fetchly](https://github.com/o0lp/fetchly) to send requests and [Waitr](https://github.com/o0lp/waitr) for asynchronous condition polling. Dispose Fetchly responses and await asynchronous operations.
