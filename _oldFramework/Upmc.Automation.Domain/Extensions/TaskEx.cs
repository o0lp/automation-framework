#nullable enable
using System.Threading;

namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides a set of static methods for Task
/// </summary>
public static class TaskEx
{
    extension(ApplicationTimeouts value)
    {
        /// <summary>
        /// Asynchronously waits for the duration specified by <see cref="ApplicationTimeouts"/> by yielding
        /// control back to the caller rather than blocking the thread. Prefer this over
        /// <c>Thread.Sleep()</c>, which blocks the calling thread for the entire duration and can starve
        /// the thread pool under parallel test execution.
        /// </summary>
        /// <returns><see cref="Task"/></returns>
        public async Task WaitForCustomTaskAsync()
        {
            var cts = new CancellationTokenSource();
            var task = value.TimeoutToInt().DelayTaskAsync();

            await Task.WhenAny(task).WaitAsync(cts.Token).AsTaskResultAsync();
        }

        /// <summary>
        /// Asynchronously waits for the configured timeout duration.
        /// </summary>
        /// <returns>A task that completes after the configured timeout.</returns>
        public async Task WaitAsync()
        {
            var cts = new CancellationTokenSource();
            await Task.Delay(value.TimeoutToInt(), cts.Token);
        }
    }

    /// <summary>
    /// Queues the specified work to run on the ThreadPool and returns a proxy for the
    /// Task returned by <paramref name="condition"/>.
    /// </summary>
    /// <param name="condition"></param>
    /// <param name="delay"></param>
    /// <param name="timeout"></param>
    /// <returns><see cref="Task{TResult}"/></returns>
    public static async Task<bool> WaitFor(Func<bool> condition, int delay, int timeout)
    {
        var cts = new CancellationTokenSource();
        var waiterTask = Task.Run(async () =>
        {
            while (!condition())
            {
                await Task.Delay(delay, cts.Token);
            }
        }, cts.Token);
        var completed = await TimeoutAfter(waiterTask, timeout);

        if (!completed)
        {
            await cts.CancelAsync().AsTaskResultAsync();
        }

        return completed;
    }

    /// <summary>
    /// Queues the specified work to run on the ThreadPool and returns a proxy that waits for the
    /// Task returned by <paramref name="condition"/> to complete.
    /// </summary>
    /// <param name="condition"></param>
    /// <param name="delay"></param>
    /// <param name="timeout"></param>
    /// <returns><see cref="Task"/></returns>
    /// <exception cref="TimeoutException"></exception>
    public static async Task WaitUntil(Func<bool> condition, int delay = 25, int timeout = -1)
    {
        var cts = new CancellationTokenSource();
        var task = Task.Run(async () =>
        {
            while (!condition())
            {
                await delay.DelayTaskAsync().WaitAsync(cts.Token);
            }
        }, cts.Token);
        var completed = await TimeoutAfter(task, cts, timeout);

        if (completed)
        {
            return;
        }

        await cts.CancelAsync().AsTaskResultAsync();
        throw new TimeoutException($"The specified task failed to complete before expiration of the specified timeout of {timeout}!");
    }

    /// <summary>
    /// Repeatedly calls <paramref name="getValue"/> on the ThreadPool until <paramref name="condition"/> is satisfied
    /// or the specified <paramref name="timeoutMs"/> elapses, then returns the final polled value.
    /// </summary>
    /// <typeparam name="T">The type of value being polled.</typeparam>
    /// <param name="getValue">An async delegate that fetches the current value on each poll cycle.</param>
    /// <param name="condition">A predicate evaluated against each fetched value. Polling stops when this returns <c>true</c>.</param>
    /// <param name="pollIntervalMs">How long to wait between poll attempts, in milliseconds. Defaults to 3000 ms.</param>
    /// <param name="timeoutMs">Maximum time to wait before returning <c>default</c>, in milliseconds. Defaults to 20000 ms.</param>
    /// <returns>
    /// The polled value once <paramref name="condition"/> is met,
    /// or <c>default</c> if the timeout elapses before the condition is satisfied.
    /// </returns>
    public static async Task<T?> WaitUntil<T>(
        Func<Task<T>> getValue,
        Func<T, bool> condition,
        int pollIntervalMs = 3000,
        int timeoutMs = 20000)
    {
        T? result = default;
        var cts = new CancellationTokenSource();

        var pollTask = Task.Run(async () =>
        {
            while (!cts.Token.IsCancellationRequested)
            {
                result = await getValue();
                if (condition(result))
                {
                    break;
                }
                await Task.Delay(pollIntervalMs, cts.Token);
            }
        }, cts.Token);

        var completedTask = await Task.WhenAny(pollTask, Task.Delay(timeoutMs, cts.Token));
        await cts.CancelAsync().AsTaskResultAsync();

        // Return the polled value if the condition was met, or default if the timeout fired first.
        return completedTask == pollTask ? result : default;
    }

    /// <summary>
    /// Repeatedly calls <paramref name="getValue"/> on the ThreadPool until <paramref name="condition"/> is satisfied
    /// or the specified <paramref name="timeoutMs"/> elapses. When the condition is met, invokes <paramref name="onSuccess"/>
    /// and returns its result. Returns <c>default</c> if the timeout elapses before the condition is satisfied.
    /// </summary>
    /// <typeparam name="T">The type of value being polled.</typeparam>
    /// <typeparam name="TResult">The type of value returned by <paramref name="onSuccess"/>.</typeparam>
    /// <param name="getValue">An async delegate that fetches the current value on each poll cycle.</param>
    /// <param name="condition">A predicate evaluated against each fetched value. Polling stops when this returns <c>true</c>.</param>
    /// <param name="onSuccess">An async delegate invoked once the condition is met. Its return value becomes the result of the method.</param>
    /// <param name="pollIntervalMs">How long to wait between poll attempts, in milliseconds. Defaults to 3000 ms.</param>
    /// <param name="timeoutMs">Maximum time to wait before returning <c>default</c>, in milliseconds. Defaults to 20000 ms.</param>
    /// <returns>
    /// The value returned by <paramref name="onSuccess"/> if the condition is met,
    /// or <c>default</c> if the timeout elapses before the condition is satisfied.
    /// </returns>
    public static async Task<TResult?> WaitUntil<T, TResult>(
        Func<Task<T>> getValue,
        Func<T, bool> condition,
        Func<Task<TResult>> onSuccess,
        int pollIntervalMs = 3000,
        int timeoutMs = 20000)
    {
        var cts = new CancellationTokenSource();

        var pollTask = Task.Run(async () =>
        {
            while (!cts.Token.IsCancellationRequested)
            {
                var polledValue = await getValue();
                if (condition(polledValue))
                {
                    break;
                }
                await Task.Delay(pollIntervalMs, cts.Token);
            }
        }, cts.Token);

        var completedTask = await Task.WhenAny(pollTask, Task.Delay(timeoutMs, cts.Token));
        await cts.CancelAsync().AsTaskResultAsync();

        // If the timeout fired before the condition was met, return default — nothing to act on.
        if (completedTask != pollTask)
        {
            return default;
        }

        // Condition was met — invoke the caller-supplied onSuccess delegate and return its result.
        // This allows the caller to fetch a different type than the polled value
        // (e.g., poll for a text value but return full table details on success).
        return await onSuccess();
    }

    /// <summary>
    /// Queues the specified work to run on the ThreadPool and returns a proxy for the
    /// Task returned by <paramref name="condition"/>. If the CancellationTokenSource is
    /// cancelled before the condition is met, the method will return false.
    /// </summary>
    /// <param name="condition"></param>
    /// <param name="cts"></param>
    /// <param name="delay"></param>
    /// <param name="timeout"></param>
    /// <returns><see cref="Task{TResult}"/></returns>
    public static async Task<bool> WaitUntilConditionMet(
        Func<bool> condition,
        CancellationTokenSource cts,
        int delay,
        int timeout)
    {
        var waiterTask = Task.Run(async () =>
        {
            while (!condition())
            {
                // Check if cancellation was requested (e.g., from a timeout or error)
                if (cts.Token.IsCancellationRequested)
                {
                    break;
                }

                await Task.Delay(delay, cts.Token);
            }
        }, cts.Token);
        var completed = await TimeoutAfter(waiterTask, cts, timeout);

        if (!completed)
        {
            await cts.CancelAsync().AsTaskResultAsync();
        }

        return completed;
    }

    /// <summary>
    /// Queues the specified work to run on the ThreadPool and returns a proxy that waits for the
    /// Task returned by <paramref name="condition"/> to complete.
    /// </summary>
    /// <param name="condition"></param>
    /// <param name="cts"></param>
    /// <param name="delay"></param>
    /// <param name="timeout"></param>
    /// <returns><see cref="Task"/></returns>
    /// <exception cref="TimeoutException"></exception>
    public static async Task<bool> WaitUntilTaskCompletes(Func<bool> condition, CancellationTokenSource cts, int delay, int timeout)
    {
        var task = Task.Run(async () =>
        {
            while (!condition())
            {
                await delay.DelayTaskAsync().WaitAsync(cts.Token);
            }
        }, cts.Token);
        var completed = await TimeoutAfter(task, cts, timeout);

        if (completed)
        {
            return true;
        }

        await cts.CancelAsync().AsTaskResultAsync();
        throw new TimeoutException($"The specified task failed to complete before expiration of the specified timeout of {timeout}!");
    }

    /// <summary>
    /// Queues the specified work to run on the ThreadPool and returns a proxy that waits for the
    /// Task returned by <paramref name="condition"/> to complete.
    /// </summary>
    /// <param name="condition"></param>
    /// <param name="delay"></param>
    /// <param name="timeout"></param>
    /// <returns><see cref="Task"/></returns>
    /// <exception cref="TimeoutException"></exception>
    public static async Task WaitWhile(Func<bool> condition, int delay = 25, int timeout = -1)
    {
        var cts = new CancellationTokenSource();
        var task = Task.Run(async () =>
        {
            while (condition())
            {
                await delay.DelayTaskAsync().WaitAsync(cts.Token);
            }
        }, cts.Token);
        var completed = await TimeoutAfter(task, cts, timeout);

        if (completed)
        {
            return;
        }
        await cts.CancelAsync().AsTaskResultAsync();
        throw new TimeoutException($"The specified task failed to complete before expiration of the specified timeout of {timeout}!");
    }

    /// <summary>
    /// A helper method to create a Task that has already completed with the specified result.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="result">The result to set for the completed Task.</param>
    /// <returns>A Task that has already completed with the specified result.</returns>
    public static Task<T> AsTaskResultAsync<T>(this T result)
    {
        var taskCompletionSource = new TaskCompletionSource<T>();
        taskCompletionSource.SetResult(result);
        return taskCompletionSource.Task;
    }

    private static async Task DelayTaskAsync(this int timeout) => await Task.Delay(timeout);

    /// <summary>
    /// Creates a task that will complete when either of the supplied tasks have completed.
    /// </summary>
    /// <param name="task"></param>
    /// <param name="timeout"></param>
    /// <returns></returns>
    private static async Task<bool> TimeoutAfter(Task task, int timeout)
    {
        var cts = new CancellationTokenSource();
        var completedTask = await Task.WhenAny(task, Task.Delay(timeout, cts.Token));

        if (completedTask != task)
        {
            return false;
        }

        await cts.CancelAsync().AsTaskResultAsync();
        return true;
    }

    private static async Task<bool> TimeoutAfter(Task task, CancellationTokenSource cts, int timeout)
    {
        var whenAny = await Task.WhenAny(task, Task.Delay(timeout, cts.Token));

        if (whenAny != task)
        {
            return false;
        }

        await cts.CancelAsync().AsTaskResultAsync();
        return true;
    }
}