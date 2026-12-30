# Extending the base class

`SoftlyTest` gives each test its own Softly log, and fails the test at the end if an assertion failed. There are three ways to use it.

## Inherit it directly

This is enough when a test needs no shared setup. [Getting started](getting-started.md#examples) has an example for each test framework.

## Share setup across a team

Put the shared parts in an abstract class of your own, and inherit that in every test class. With NUnit:

```csharp
using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Extensions;
using Softly.Logging;

public abstract class ShopTests : SoftlyTest
{
    protected string Token { get; private set; } = "";

    // Optional: change how assertions behave in every test.
    protected override AssertionOptions AssertionLogOptions => new() { IgnoreCase = true };

    [SetUp]
    public void SignIn() => Token = "a token for the test user";
}

public sealed class CheckoutTests : ShopTests
{
    [Test]
    public void HasAToken() => Token.ContainsText("TEST USER");
}
```

With MSTest, use `[TestInitialize]` and `[TestCleanup]` instead. The setup of `SoftlyTest` runs before yours and its cleanup runs after yours, so you can use assertions and `Logging` in both.

xUnit has no setup methods, so use the constructor. Pass the assertion options to it as well:

```csharp
using Softly.Automation.XUnit.V3;
using Softly.Extensions;
using Xunit;

public abstract class ShopTests : SoftlyTest
{
    protected ShopTests(ITestOutputHelper output) : base(output, new() { IgnoreCase = true }) =>
        Token = "a token for the test user";

    protected string Token { get; }
}

public sealed class CheckoutTests(ITestOutputHelper output) : ShopTests(output)
{
    [Fact]
    public void HasAToken() => Token.ContainsText("TEST USER");
}
```

For cleanup in xUnit v3, override `OnDisposeAsync`. It runs before Softly checks for failures.

## Keep a base class that you already have

A C# class can inherit only one class. If your tests already have a base class that you cannot change, call Softly from its setup and cleanup instead. With NUnit:

```csharp
using NUnit.Framework;
using Softly.Extensions;
using Softly.NUnit;

public abstract class ExistingTests
{
    [SetUp]
    public void StartSoftly() => SoftlyNUnitLifecycle.Initialize();

    [TearDown]
    public void FinishSoftly() => SoftlyNUnitLifecycle.Cleanup();
}

public sealed class RefundTests : ExistingTests
{
    [Test]
    public void ChecksARefund() => 42.IsGreaterThan(0);
}
```

To have requests and waits in the [bug report](bug-reports.md) of a failed test too, start the recorder of `Softly.Automation` and stop it before the cleanup:

```csharp
private IDisposable? _recording;

[SetUp]
public void StartSoftly() => _recording = TestRecorder.Start(SoftlyNUnitLifecycle.Initialize());

[TearDown]
public void FinishSoftly()
{
    _recording?.Dispose();
    SoftlyNUnitLifecycle.Cleanup();
}
```

With MSTest, call `SoftlyMSTestLifecycle.Initialize(TestContext)` and `SoftlyMSTestLifecycle.Cleanup(TestContext)` in the same way. With xUnit, start a scope yourself, as in [Softly's adapter guide](https://github.com/o0lp/Softly/blob/main/docs/framework-adapters.md#other-frameworks).

Without the cleanup call, a failed assertion does not fail the test. Set the environment variable `SOFTLY_REQUIRE_SCOPE=true` in your test run to catch a test class that has no setup at all.
