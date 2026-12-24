# Assertions

The framework ships a logged assertion API in `Upmc.Automation.Domain`, plus a FluentAssertions-style soft-assertion helper in the Selenium adapter.

## How `Verify` works

`Verify(actual)` returns a typed assertion object. Each assertion:

1. writes a numbered `ASSERTION:` entry (with the message and actual/expected values) to the test log,
2. records a pass or fail log entry (`BaseLog.Pass` / `BaseLog.Fail`), and
3. leaves the final test outcome to test cleanup (`RunTestCleanup`), which evaluates the recorded entries and fails the test with the log attached.

Always pass a meaningful `message`: it names the assertion in the report.

```csharp
Verify(title).Equals("Dashboard", "Page title");
Verify(isVisible).IsTrue("Welcome banner is visible");
Verify(response.StatusCode).Equals(HttpStatusCode.OK, "Create post status");
```

Where `Verify` is available:

| Base class | Source |
|---|---|
| `BaseTest` (Domain) | [BaseTest.cs](../Upmc.Automation.Domain/Base/BaseTest.cs) |
| `PlaywrightBase` | [PlaywrightBase.cs](../Upmc.Automation.Playwright/Base/PlaywrightBase.cs) |
| Anywhere else | `Assertions.Verify(value, baseLog)` in [Assertions.cs](../Upmc.Automation.Domain/Assertions/Assertions.cs) |

## Assertion types

| `Verify(...)` argument | Returns | Methods | Source |
|---|---|---|---|
| `bool` | `IAssertionsBool` | `IsTrue(message)`, `IsFalse(message)` | [AssertionsBool.cs](../Upmc.Automation.Domain/Assertions/AssertionsBool.cs) |
| `string` | `IAssertionsStrings` | `Equals`, `DoesNotEqual`, `Contains` (each with optional `ignoreCase`), `IsNullOrEmpty`, `IsNotNullOrEmpty` | [AssertionsStrings.cs](../Upmc.Automation.Domain/Assertions/AssertionsStrings.cs) |
| `int` | `IAssertionsIntegers` | `Equals`, `DoesNotEqual` | [AssertionsIntegers.cs](../Upmc.Automation.Domain/Assertions/AssertionsIntegers.cs) |
| `List<string>` | `IAssertionsLists` | `Equals(expected, message, sortLists = false)` | [AssertionsLists.cs](../Upmc.Automation.Domain/Assertions/AssertionsLists.cs) |
| `List<List<string>>` | `IAssertionsCollections` | `Equals(expected, message)` | [AssertionsCollections.cs](../Upmc.Automation.Domain/Assertions/AssertionsCollections.cs) |
| `object` (dynamic) | `IAssertionsObjects` | `Equals(expected, message, nullValueHandling, formatting)`, `IsNull(message, ...)` - compares serialized JSON | [AssertionsObjects.cs](../Upmc.Automation.Domain/Assertions/AssertionsObjects.cs) |
| `HttpStatusCode` | `IAssertionsStatusCodes` | `Equals(expected, message)` | [AssertionsStatusCodes.cs](../Upmc.Automation.Domain/Assertions/AssertionsStatusCodes.cs) |

The interfaces live in [Assertions/Interfaces](../Upmc.Automation.Domain/Assertions/Interfaces). Every signature is also in the [Domain member reference](reference/domain.md).

### Examples

```csharp
Verify(actualText).Contains("Welcome", "Greeting text", ignoreCase: true);
Verify(rowCount).Equals(10, "Rows on first page");
Verify(actualNames).Equals(expectedNames, "Member names", sortLists: true);
Verify(actualGrid).Equals(expectedGrid, "Grid contents");
Verify(apiResult).Equals(expectedModel, "Response body");   // JSON comparison, nulls ignored by default
```

## Soft assertions (Selenium adapter)

`SoftAssertions` ([source](../Upmc.Automation.Selenium/Base/SoftAssertions.cs)) wraps a `SeleniumBase`, a test name, and an optional screenshot flag. Each `Should*` method runs a condition and, on failure, logs it (optionally with a screenshot) and increments an error counter instead of stopping the test. Call `AssertNoErrorsOrExceptions()` at the end of the test to fail with `Assert.Fail` (or `Assert.Inconclusive` for inconclusive results).

```csharp
var sa = new SoftAssertions(this, nameof(MyTest), captureScreenShots: true);
sa.ShouldBeTrue(...);
sa.ShouldContain(...);
sa.AssertNoErrorsOrExceptions();
```

The family includes `ShouldBe`, `ShouldEqual`, `ShouldContain`, `ShouldBeNull`, `ShouldBeInRange`, `ShouldBeVisible`, `ShouldBeEquivalentTo`, `ShouldThrowException<T>`, ordering and date helpers, and more; see the [Selenium member reference](reference/selenium.md) for every overload. Counter helpers (`DecrementAssertionErrorCount`, ...) and `AssertTestFailure/Warning/Error/Exception/Inconclusive` log explicit outcomes.

## Accessibility assertions (Axe)

- Playwright: `IPage.RunAxe(...)`, `TestTabOrder`, `TestFocusWrap` in [IPageAxeExtensions.cs](../Upmc.Automation.Playwright/Extensions/IPageAxeExtensions.cs); `PageBase.RunAxeCheck(...)` in [PageBase.cs](../Upmc.Automation.Playwright/Base/PageBase.cs).
- Selenium: `PageObjectsBase.RunAxeCheck(reportDescription, throwOnViolations, takeScreenshotOnViolations, ...)`.
- Result and report models are in [Domain/Axe](../Upmc.Automation.Domain/Axe) (`AxeResults`, `AxeSuppressionProcessor`, `AxeHtmlReportWriter`, ...). The axe-core script URL is configurable through `DomainSettings.AXE_SCRIPT_URL`.

## Tips

- Prefer one assertion per behavior with a message that reads like a requirement.
- Use `IAssertionsObjects.Equals` for response models instead of field-by-field checks; use `MockData` ([Domain/MockData](../Upmc.Automation.Domain/MockData)) to build expected objects.
- Do not use raw `Assert.*` for results you want in the log; use `Verify` so the evidence is captured.
