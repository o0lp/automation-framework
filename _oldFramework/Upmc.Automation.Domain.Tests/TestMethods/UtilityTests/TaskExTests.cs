#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.UtilityTests;

/// <summary>
/// Tests for <see cref="TaskEx.WaitUntil{T}"/> and <see cref="TaskEx.WaitUntil{T,TResult}"/>.
///
/// WHAT IS TaskEx.WaitUntil?
/// --------------------------
/// A generic async polling helper that repeatedly calls a delegate (<c>getValue</c>) on a background
/// thread until a caller-supplied predicate (<c>condition</c>) returns true, or a timeout elapses.
///
/// There are two overloads:
///
///   1. WaitUntil&lt;T&gt;(getValue, condition, pollIntervalMs, timeoutMs)
///      Polls for a value of type T and returns that same value when the condition is met.
///      Returns default(T) on timeout.
///
///      Example — wait until a UI row appears with a specific value:
///      <code>
///      var text = await TaskEx.WaitUntil(
///          getValue:       async () => (await table.GetAllTableDetails())
///                                         .TableRows.Last().Columns.First().Value.TextContentAsync,
///          condition:      value => value == expectedText,
///          pollIntervalMs: 3000,
///          timeoutMs:      20000
///      );
///      </code>
///
///   2. WaitUntil&lt;T, TResult&gt;(getValue, condition, onSuccess, pollIntervalMs, timeoutMs)
///      Polls for a value of type T. When the condition is met, invokes <c>onSuccess</c> and returns
///      its result as TResult. This is useful when the polled value is a lightweight indicator (e.g.,
///      a text string) but the caller ultimately needs a richer result (e.g., full model data).
///      Returns default(TResult) on timeout — onSuccess is never called.
///
///      Example — poll for a specific row text, then return full table details on success:
///      <code>
///      return await TaskEx.WaitUntil(
///          getValue:       async () => (await table.GetAllTableDetails())
///                                         .TableRows.Last().Columns.First().Value.TextContentAsync,
///          condition:      value => value == expectedText,
///          onSuccess:      async () => await table.GetAllTableDetails(),
///          pollIntervalMs: 3000,
///          timeoutMs:      20000
///      );
///      </code>
///
/// CANCELLATION SAFETY
/// -------------------
/// Both overloads use a shared <see cref="System.Threading.CancellationTokenSource"/> to ensure
/// the poll loop stops immediately when either the condition is met or the timeout fires.
/// The background Task.Run loop is fully cancelled — it will not keep running on the ThreadPool
/// after this method returns.
///
/// RETURN VALUES
/// -------------
/// - Condition met  → polled value (overload 1) or onSuccess result (overload 2)
/// - Timeout fired  → default(T) / default(TResult) — callers should handle null/0 gracefully
/// </summary>
[TestClass]
public class TaskExTests : BaseTest
{
    // -------------------------------------------------------------------------
    // WaitUntil<T> — returns the polled value directly
    // -------------------------------------------------------------------------

    /// <summary>
    /// Happy path: condition is true on the very first getValue() call.
    /// Verifies that WaitUntil does not require multiple poll cycles to complete.
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_ConditionMetImmediately_ReturnsValue()
    {
        Logging.Info("Verifies that WaitUntil returns the value immediately when the condition is satisfied on the first poll.");

        var result = await TaskEx.WaitUntil(
            getValue: () => Task.FromResult("ready"),
            condition: value => value == "ready",
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: ApplicationTimeouts.Intermediate.TimeoutToInt()
        );

        Verify(result).Equals("ready", "Verifies that the returned value matches the expected value when the condition is met on the first poll.");
    }

    /// <summary>
    /// Polling path: getValue() returns a non-matching value for the first two calls,
    /// then returns the expected value on the third call.
    /// Verifies that WaitUntil keeps polling until the condition is eventually satisfied.
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_ConditionMetAfterMultiplePolls_ReturnsValue()
    {
        Logging.Info("Verifies that WaitUntil keeps polling until the condition is satisfied and returns the correct value.");

        var callCount = 0;
        var result = await TaskEx.WaitUntil(
            getValue: () =>
            {
                callCount++;
                // Simulate a value that changes after 3 poll cycles (e.g., a background job that takes time to complete)
                return Task.FromResult(callCount >= 3 ? "done" : "waiting");
            },
            condition: value => value == "done",
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: ApplicationTimeouts.Intermediate.TimeoutToInt()
        );

        Verify(result).Equals("done", "Verifies that the returned value matches the expected value once the condition is met after multiple polls.");
        Verify(callCount >= 3).IsTrue("Verifies that getValue was called at least 3 times before the condition was satisfied.");
    }

    /// <summary>
    /// Timeout path: the condition is never satisfied within the timeout window.
    /// Verifies that WaitUntil returns null (default for string) instead of hanging indefinitely.
    /// This is the safeguard against a poll loop that would otherwise run forever.
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_TimeoutBeforeConditionMet_ReturnsDefault()
    {
        Logging.Info("Verifies that WaitUntil returns default(T) when the timeout elapses before the condition is satisfied.");

        var result = await TaskEx.WaitUntil(
            getValue: () => Task.FromResult("never-ready"),
            condition: value => value == "ready",
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: ApplicationTimeouts.Fast.TimeoutToInt()  // Short timeout to keep the test fast
        );

        // For reference types (e.g., string), default(T) is null.
        // Callers should always handle a null return when using WaitUntil with a timeout.
        Verify((object?)result).IsNull("Verifies that the returned value is null (default) when the timeout fires before the condition is met.");
    }

    /// <summary>
    /// Generic type test: verifies that WaitUntil works with value types (int), not just strings.
    /// Demonstrates that the condition can be a range check, not just an equality check.
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_ConditionMetWithIntValue_ReturnsCorrectInt()
    {
        Logging.Info("Verifies that WaitUntil works correctly with integer values, not just strings.");

        var counter = 0;
        var result = await TaskEx.WaitUntil(
            getValue: () =>
            {
                counter++;
                return Task.FromResult(counter);
            },
            condition: value => value >= 5,   // Condition is a range check, not equality
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: ApplicationTimeouts.Intermediate.TimeoutToInt()
        );

        Verify(result >= 5).IsTrue("Verifies that the returned integer value satisfies the condition (>= 5).");
    }

    /// <summary>
    /// Cancellation safety test: verifies that WaitUntil returns promptly after the timeout
    /// and does not hang or continue running significantly past the specified window.
    /// A generous upper bound (+2000 ms) accommodates CI/CD scheduling variance without
    /// masking a genuine hang caused by a missing cancellation token in the poll loop.
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_TimeoutExpires_CompletesWithinReasonableTime()
    {
        Logging.Info("Verifies that WaitUntil does not hang and returns within a reasonable window of the specified timeout.");

        var timeoutMs = ApplicationTimeouts.Fast.TimeoutToInt();
        var started = DateTime.UtcNow;

        await TaskEx.WaitUntil(
            getValue: () => Task.FromResult("never-ready"),
            condition: value => value == "ready",
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: timeoutMs
        );

        var elapsed = (DateTime.UtcNow - started).TotalMilliseconds;

        // Allow a generous upper bound to account for CI/CD scheduling variance,
        // but confirm the method did not hang significantly past the timeout.
        Verify(elapsed < timeoutMs + 2000).IsTrue($"Verifies that WaitUntil returned within a reasonable time of the timeout. Elapsed: {elapsed:F0}ms, Timeout: {timeoutMs}ms.");
    }

    // -------------------------------------------------------------------------
    // WaitUntil<T, TResult> — polls on T, returns a different TResult via onSuccess
    //
    // Use this overload when:
    //   - You're polling for a lightweight indicator (e.g., a text value, a status string)
    //   - But your method ultimately needs to return something richer (e.g., full model data)
    //
    // Real-world example from UI automation:
    //   Poll until a table row's text matches an expected value,
    //   then return the full TableDetails object — not just the text string.
    // -------------------------------------------------------------------------

    /// <summary>
    /// Happy path with onSuccess: condition is met on the first poll,
    /// onSuccess is invoked and its return value becomes the method result.
    /// Verifies that the two-type overload correctly decouples the polled type (string)
    /// from the success result type (int).
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_WithOnSuccess_ConditionMet_ReturnsOnSuccessResult()
    {
        Logging.Info("Verifies that WaitUntil invokes onSuccess and returns its result when the condition is satisfied.");

        var result = await TaskEx.WaitUntil(
            getValue: () => Task.FromResult("ready"),
            condition: value => value == "ready",
            onSuccess: () => Task.FromResult(42),  // Returns a completely different type than the polled string
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: ApplicationTimeouts.Intermediate.TimeoutToInt()
        );

        Verify(result).Equals(42, "Verifies that the result from onSuccess is returned when the condition is met.");
    }

    /// <summary>
    /// Timeout path with onSuccess: the condition is never met within the timeout window.
    /// Verifies two guarantees:
    ///   1. The return value is default(TResult) — not the onSuccess result
    ///   2. onSuccess is never invoked — it should only run when the condition is met
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_WithOnSuccess_TimeoutBeforeConditionMet_ReturnsDefault()
    {
        Logging.Info("Verifies that WaitUntil returns default and does not invoke onSuccess when the timeout fires before the condition is met.");

        var onSuccessInvoked = false;
        var result = await TaskEx.WaitUntil(
            getValue: () => Task.FromResult("never-ready"),
            condition: value => value == "ready",
            onSuccess: () =>
            {
                onSuccessInvoked = true;  // This flag lets us assert onSuccess was never called
                return Task.FromResult(42);
            },
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: ApplicationTimeouts.Fast.TimeoutToInt()
        );

        // default(int) is 0 — for reference types it would be null
        Verify(result).Equals(0, "Verifies that default(int) is returned when the timeout fires before the condition is met.");
        Verify(onSuccessInvoked).IsFalse("Verifies that onSuccess was not invoked when the timeout fires.");
    }

    /// <summary>
    /// Multi-poll path with onSuccess: getValue returns a non-matching value several times
    /// before eventually satisfying the condition.
    /// Verifies that onSuccess is invoked exactly once — not once per poll cycle.
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_WithOnSuccess_ConditionMetAfterMultiplePolls_OnSuccessInvokedOnce()
    {
        Logging.Info("Verifies that WaitUntil invokes onSuccess exactly once after polling multiple times before the condition is met.");

        var callCount = 0;
        var onSuccessCallCount = 0;

        var result = await TaskEx.WaitUntil(
            getValue: () =>
            {
                callCount++;
                return Task.FromResult(callCount >= 3 ? "done" : "waiting");
            },
            condition: value => value == "done",
            onSuccess: () =>
            {
                onSuccessCallCount++;  // Increment so we can assert it was called exactly once
                return Task.FromResult("success-result");
            },
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: ApplicationTimeouts.Intermediate.TimeoutToInt()
        );

        Verify(result).Equals("success-result", "Verifies that onSuccess result is returned after condition is eventually met.");
        Verify(onSuccessCallCount).Equals(1, "Verifies that onSuccess was invoked exactly once regardless of how many poll cycles occurred.");
        Verify(callCount >= 3).IsTrue("Verifies that getValue was called at least 3 times before the condition was satisfied.");
    }

    /// <summary>
    /// Different return type test: poll getValue for a string indicator, but return a List&lt;string&gt;
    /// from onSuccess — a completely different type.
    ///
    /// This is the core use case for the two-type overload. In real tests it would look like:
    ///   - getValue  returns a string (e.g., last row text from a UI table)
    ///   - onSuccess returns a TableDetails model (e.g., full table data fetched after the row appears)
    ///
    /// Verifies that the C# generic type inference correctly resolves T=string, TResult=List&lt;string&gt;.
    /// </summary>
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.Extensions, TestTrait.PR, TestTrait.Unit)]
    public async Task WaitUntil_WithOnSuccess_DifferentReturnType_ReturnsCorrectType()
    {
        Logging.Info("Verifies that WaitUntil correctly handles onSuccess returning a different type than the polled value.");

        // Poll for a string, but return a List<string> on success —
        // mirrors the real-world pattern of polling for a text value but returning full model data.
        var result = await TaskEx.WaitUntil(
            getValue: () => Task.FromResult("row-text-match"),
            condition: value => value == "row-text-match",
            onSuccess: () => Task.FromResult(new List<string> { "row1", "row2", "row3" }),
            pollIntervalMs: ApplicationTimeouts.SuperFast.TimeoutToInt(),
            timeoutMs: ApplicationTimeouts.Intermediate.TimeoutToInt()
        );

        Verify(result!.Count).Equals(3, "Verifies that onSuccess returned a non-null list with the expected number of items.");
    }
}
