# Getting started with test automation in C#, Python, TypeScript and Java

Softly.Automation works in the test framework that you have: NUnit, MSTest and xUnit for C#, pytest for Python, Vitest, Jest, Playwright and `node:test` for TypeScript and JavaScript, and JUnit and TestNG for Java.

<!-- only:csharp -->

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

<!-- end -->

<!-- only:python -->

## Install it for Python

You need Python 3.11 or later:

```shell
pip install softly-automation
```

It installs pytest, Softly, Fetchly and Waitr with it. There is no base class and no setup, because pytest finds the package by itself. A file such as `tests/test_orders.py` holds your tests.

<!-- end -->

<!-- only:typescript -->

## Install it for TypeScript

You need Node.js 22.21, 24.5 or later. For example, with Vitest:

```shell
npm install --save-dev @o0lp/softly-automation vitest typescript @types/node
```

Then add one line for the test runner that you have:

| Test runner | Setup |
|---|---|
| Vitest | `setupFiles: ["@o0lp/softly-automation/vitest"]` in `test` of `vitest.config.ts` |
| Jest | `setupFilesAfterEnv: ["@o0lp/softly-automation/jest"]` in `jest.config.js` |
| Playwright | `import { test, expect, verify } from "@o0lp/softly-automation/playwright"` in each test file |
| `node:test` | `node --import @o0lp/softly-automation/node --test` |

With Vitest, this is the whole `vitest.config.ts`:

```typescript
// vitest.config.ts
import { defineConfig } from "vitest/config";

export default defineConfig({
    test: { setupFiles: ["@o0lp/softly-automation/vitest"] },
});
```

It works from JavaScript in the same way.

<!-- end -->

<!-- only:java -->

## Install it for Java

You need Java 17 or later, and JUnit 5 or 6, or TestNG 7.5 or later. Add this to the dependencies in your `pom.xml`. With Gradle, it is `testImplementation 'com.o0lp:softly-automation:0.1.0'`:

```xml
<dependency>
  <groupId>com.o0lp</groupId>
  <artifactId>softly-automation</artifactId>
  <version>0.1.0</version>
  <scope>test</scope>
</dependency>
```

Then switch it on for your test framework:

| Test framework | Setup |
|---|---|
| JUnit | `junit.jupiter.extensions.autodetection.enabled=true` in `src/test/resources/junit-platform.properties` |
| TestNG | Nothing |

Without the line for JUnit, a failed check stops the test at once, and there is no bug report. There is no base class. The package brings Softly, Fetchly and Waitr with it.

<!-- end -->

## Examples

<!-- only:csharp -->

With NUnit:

<!-- end -->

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

```python
# tests/test_orders.py
from softly import verify


def test_reports_every_failure():
    order = {"status": "Open", "lines": 2}

    verify(order["status"]).is_equal_to("Open")
    verify(order["lines"]).is_equal_to(2)
```

```typescript
// tests/orders.test.ts
import { verify } from "@o0lp/softly";
import { test } from "vitest";

test("reports every failure", () => {
    const order = { status: "Open", lines: 2 };

    verify(order.status).isEqualTo("Open");
    verify(order.lines).isEqualTo(2);
});
```

```java
// src/test/java/shop/OrderTest.java
package shop;

import static com.o0lp.softly.Softly.verify;

import org.junit.jupiter.api.Test;

class OrderTest {
    record Order(String status, int lines) {}

    @Test
    void reportsEveryFailure() {
        var order = new Order("Open", 2);

        verify(order.status()).isEqualTo("Open");
        verify(order.lines()).isEqualTo(2);
    }
}
```

<!-- only:csharp -->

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

The [README](https://github.com/o0lp/automation-framework/blob/main/README.md#quick-start) has an MSTest example.

<!-- end -->

A failed check is recorded and the test continues. The test fails at the end with every recorded failure, as a [bug report](bug-reports.md) that you can paste. Change a value to see one.

<!-- only:csharp -->

## How the base classes work

The names from 0.3.0, such as `AutomationNUnitTests`, still work and behave the same.

The base classes inherit the corresponding Softly adapter, which owns assertion logging and reports recorded failures at test cleanup or disposal. See [Softly's adapter guide](https://github.com/o0lp/Softly/blob/main/docs/framework-adapters.md) for lifecycle and configuration details. Use [Fetchly](https://github.com/o0lp/fetchly) to send requests and [Waitr](https://github.com/o0lp/waitr) for asynchronous condition polling. Dispose Fetchly responses and await asynchronous operations.

A test that forgets the base class has no place to report a failed assertion. Set the environment variable `SOFTLY_REQUIRE_SCOPE=true` in your test run to make Softly throw in such a test, so that it cannot pass by mistake.

<!-- end -->

## Next steps


- [Test an API from start to finish](api-testing.md), with examples that you can run as they are.
- [Share setup across a team](extending.md), or keep a base class that you already have.
- [Test in a browser](browser-testing.md) and keep a screenshot when a test fails.
- [Test Android and iOS apps](mobile-testing.md), and websites on phones.
- [Set up a test pipeline](test-pipeline.md) with smoke and regression suites, from scratch.
- [Split, retry, and report a suite](running-and-reporting.md), locally or in GitHub Actions.

The guides for browsers, phones, parallel tests, shared base classes and the test pipeline have their examples in C# so far.
