using System.Threading;

namespace Upmc.Automation.Domain.TransientFaultHandling;

/// <summary>
/// Handles the execution and retries of the user-initiated task.
/// </summary>
/// <typeparam name="TResult">The result type of the user-initiated task.</typeparam>
internal class AsyncExecution<TResult>(
    Func<Task<TResult>> taskFunc,
    ShouldRetry shouldRetry,
    Func<Exception, bool> isTransient,
    Action<int, Exception, TimeSpan> onRetrying,
    bool fastFirstRetry,
    CancellationToken cancellationToken)
{
    public Task<TResult> ExecuteAsync() => ExecuteAsyncImpl(null);

    private Task<TResult> _previousTask;
    private int _retryCount;

    private Task<TResult> ExecuteAsyncImpl(Task ignore)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            // if retry was canceled before retrying after a failure, return the failed task.
            if (_previousTask != null)
            {
                return _previousTask;
            } else
            {
                var tcs = new TaskCompletionSource<TResult>();
                tcs.TrySetCanceled();
                return tcs.Task;
            }
        }

        // This is a little different from ExecuteAction using APM. If an exception occurs synchronously when
        // starting the task, then the exception is checked for transient errors and if the exception is not
        // transient, it will bubble up synchronously. Otherwise, it will be retried. The reason for bubbling up
        // synchronously -instead of returning a failed task-is that TAP design guidelines dictate that task 
        // creation should only fail synchronously in response to a usage error, which can be avoided by changing 
        // the code that calls the method, and hence should not be considered transient. Nevertheless, as this is
        // a general purpose transient error detection library, we cannot guarantee that other libraries or user
        // code will follow the design guidelines.
        Task<TResult> task;

        try
        {
            task = taskFunc.Invoke();
        } catch (Exception ex)
        {
            if (isTransient(ex))
            {
                var tcs = new TaskCompletionSource<TResult>();
                tcs.TrySetException(ex);
                task = tcs.Task;
            } else
            {
                throw;
            }
        }

        if (task is null)
        {
            throw new ArgumentException("The specified argument 'taskFunc' cannot return a null task when invoked!");
        }

        return task.Status switch
        {
            TaskStatus.RanToCompletion => task,
            TaskStatus.Created => throw new ArgumentException("The specified argument 'taskFunc' must return a scheduled task (also known as \"hot\" task) when invoked!"),
            _ => task.ContinueWith(ExecuteAsyncContinueWith, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default).Unwrap()
        };
    }

    private Task<TResult> ExecuteAsyncContinueWith(Task<TResult> runningTask)
    {
        if (!runningTask.IsFaulted || cancellationToken.IsCancellationRequested)
        {
            return runningTask;
        }

        // should assert that it contain only 1 exception?
        var lastError = runningTask.Exception?.InnerException;

        if (lastError is RetryLimitExceededException)
        {
            // This is here for backwards compatibility only. The correct way to force a stop is by using cancelation tokens.
            // The user code can throw a RetryLimitExceededException to force the exit from the retry loop.
            // The RetryLimitExceeded exception can have an inner exception attached to it. This is the exception
            // which we will have to throw up the stack so that callers can handle it.
            var tcs = new TaskCompletionSource<TResult>();
            if (lastError.InnerException != null)
            {
                tcs.TrySetException(lastError.InnerException);
            } else
            {
                tcs.TrySetCanceled();
            }

            return tcs.Task;
        }

        if (!(isTransient(lastError) && shouldRetry(_retryCount++, lastError, out var delay)))
        {
            // if not transient, return the faulted running task.
            return runningTask;
        }

        // Perform an extra check in the delay interval.
        if (delay < TimeSpan.Zero)
        {
            delay = TimeSpan.Zero;
        }

        onRetrying(_retryCount, lastError, delay);
        _previousTask = runningTask;

        if (delay > TimeSpan.Zero && (_retryCount > 1 || !fastFirstRetry))
        {
            return Task
                .Delay(delay, cancellationToken)
                .ContinueWith(ExecuteAsyncImpl, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default)
                .Unwrap();
        }

        return ExecuteAsyncImpl(null);
    }
}

/// <summary>
/// Provides a wrapper for a non-generic <see cref="Task"/> and calls into the pipeline
/// to retry only the generic version of the <see cref="Task"/>.
/// </summary>
internal class AsyncExecution(
    Func<Task> taskAction,
    ShouldRetry shouldRetry,
    Func<Exception, bool> isTransient,
    Action<int, Exception, TimeSpan> onRetrying,
    bool fastFirstRetry,
    CancellationToken cancellationToken) : AsyncExecution<bool>(() => StartAsGenericTask(taskAction), shouldRetry, isTransient, onRetrying, fastFirstRetry, cancellationToken)
{
    private static Task<bool> _cachedBoolTask;

    private static Task<bool> GetCachedTask()
    {
        if (_cachedBoolTask is not null)
        {
            return _cachedBoolTask;
        }

        var tcs = new TaskCompletionSource<bool>();

        tcs.TrySetResult(true);
        _cachedBoolTask = tcs.Task;
        return _cachedBoolTask;
    }

    /// <summary>
    /// Wraps the non-generic <see cref="Task"/> into a generic <see cref="Task"/>.
    /// </summary>
    /// <param name="taskAction">The task to wrap.</param>
    /// <returns>A <see cref="Task"/> that wraps the non-generic <see cref="Task"/>.</returns>
    private static Task<bool> StartAsGenericTask(Func<Task> taskAction)
    {
        var task = taskAction.Invoke() ?? throw new ArgumentException("The specified argument 'taskAction' cannot return a null task when invoked"!);

        switch (task.Status)
        {
            case TaskStatus.RanToCompletion:
                // Fast path if the user-initiated task is already completed.
                return GetCachedTask();
            case TaskStatus.Created:
                throw new ArgumentException("The specified argument 'taskAction' must return a scheduled task (also known as \"hot\" task) when invoked!");
        }

        var tcs = new TaskCompletionSource<bool>();
        task.ContinueWith(t =>
        {
            if (t.IsFaulted)
            {
                tcs.TrySetException(t.Exception!.InnerExceptions);
            } else if (t.IsCanceled)
            {
                tcs.TrySetCanceled();
            } else
            {
                tcs.TrySetResult(true);
            }
        }, TaskContinuationOptions.ExecuteSynchronously);
        return tcs.Task;
    }
}