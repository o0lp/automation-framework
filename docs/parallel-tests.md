# How to run tests in parallel

Tests that run at the same time finish sooner, and fail at random when they share something. This guide turns it on step by step.

## 1. Make each test independent

Go through this list first:

- **Data.** Each test makes its own user, order or file, with a name that no other test uses, such as one with `Guid.NewGuid()`.
- **Counts.** Don't check that there are exactly five orders. Check that yours is one of them.
- **Order.** No test needs another one to run first.
- **Fields.** NUnit uses one object for all tests of a class. A field that a test changes is then shared, unless you add the line in the next step. MSTest and xUnit make a new object for each test.
- **Files and ports.** Each test uses its own.

The checks need nothing: every test has its own Softly report.

## 2. Turn it on

In NUnit, tests run one after the other until you say otherwise. Put this in any file of the test project:

```csharp
using NUnit.Framework;

[assembly: Parallelizable(ParallelScope.All)]
[assembly: FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[assembly: LevelOfParallelism(4)]
```

In MSTest:

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: Parallelize(Workers = 4, Scope = ExecutionScope.MethodLevel)]
```

xUnit runs test classes at the same time by default, and the tests in one class one after the other.

## 3. Keep a few tests apart

Some tests can't share, such as one that changes a setting for everybody. In NUnit:

```csharp
using NUnit.Framework;
using Softly.Automation.NUnit;
using Softly.Extensions;

[NonParallelizable]
public sealed class SettingsTests : SoftlyTest
{
    [Test]
    public void ChangesTheCurrency() => "EUR".IsEqualTo("EUR", "currency");
}
```

MSTest has `[DoNotParallelize]`. In xUnit, give such classes the same `[Collection("name")]`.

## 4. Look for tests that depend on each other

Run everything several times. When a test fails only sometimes:

1. Run it alone. If it always passes, another test is in its way.
2. Look for what both use: a user, a record, a file, a static field.
3. Don't fix it with a retry. A retry hides the problem until there are more tests.

## 5. Use several processes for a large suite

Programs that keep things in static fields can't run twice in one process. [`DotNetTestRunner`](running-and-reporting.md#splitting-and-retries) deals the tests out to several processes and merges the results into one report. Tests that passed only on a retry are listed there as flaky.
