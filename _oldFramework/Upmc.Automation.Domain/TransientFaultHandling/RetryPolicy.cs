using System.Threading;

namespace Upmc.Automation.Domain.TransientFaultHandling;

/// <summary>
/// represents the retry policy used to determine whether an operation should be retried after a failure, and the interval between retries.
/// </summary>
public class RetryPolicy
{
    /// <summary>
    /// Returns a default policy that performs no retries, but invokes the action only once.
    /// </summary>
    public static RetryPolicy NoRetry { get; } = new(new TransientErrorIgnoreStrategy(), RetryStrategy.NoRetry);

    /// <summary>
    /// Returns a default policy that implements a fixed retry interval configured with the default <see cref="FixedInterval"/> retry strategy.
    /// The default retry policy treats all caught exceptions as transient errors.
    /// </summary>
    public static RetryPolicy DefaultFixed { get; } = new(new TransientErrorCatchAllStrategy(), RetryStrategy.DefaultFixed);

    /// <summary>
    /// Returns a default policy that implements a progressive retry interval configured with the default <see cref="Incremental"/> retry strategy.
    /// The default retry policy treats all caught exceptions as transient errors.
    /// </summary>
    public static RetryPolicy DefaultProgressive { get; } = new(new TransientErrorCatchAllStrategy(), RetryStrategy.DefaultProgressive);

    /// <summary>
    /// Returns a default policy that implements a random exponential retry interval configured with the default <see cref="FixedInterval"/> retry strategy.
    /// The default retry policy treats all caught exceptions as transient errors.
    /// </summary>
    public static RetryPolicy DefaultExponential { get; } = new(new TransientErrorCatchAllStrategy(), RetryStrategy.DefaultExponential);

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryPolicy"/> class with the specified number of retry attempts and parameters defining the progressive delay between retries.
    /// </summary>
    /// <param name="errorDetectionStrategy">The <see cref="ITransientErrorDetectionStrategy"/> that is responsible for detecting transient conditions.</param>
    /// <param name="retryStrategy">The strategy to use for this retry policy.</param>
    public RetryPolicy(ITransientErrorDetectionStrategy errorDetectionStrategy, RetryStrategy retryStrategy)
    {
        errorDetectionStrategy.ArgumentNotNull("errorDetectionStrategy");
        retryStrategy.ArgumentNotNull("retryPolicy");
        ErrorDetectionStrategy = errorDetectionStrategy;

        if (errorDetectionStrategy == null)
        {
            throw new InvalidOperationException("The error detection strategy type must implement the ITransientErrorDetectionStrategy interface.");
        }

        RetryStrategy = retryStrategy;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryPolicy"/> class with the specified number of retry attempts and default fixed time interval between retries.
    /// </summary>
    /// <param name="errorDetectionStrategy">The <see cref="ITransientErrorDetectionStrategy"/> that is responsible for detecting transient conditions.</param>
    /// <param name="retryCount">The number of retry attempts.</param>
    public RetryPolicy(ITransientErrorDetectionStrategy errorDetectionStrategy, int retryCount)
        : this(errorDetectionStrategy, new FixedInterval(retryCount))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryPolicy"/> class with the specified number of retry attempts and fixed time interval between retries.
    /// </summary>
    /// <param name="errorDetectionStrategy">The <see cref="ITransientErrorDetectionStrategy"/> that is responsible for detecting transient conditions.</param>
    /// <param name="retryCount">The number of retry attempts.</param>
    /// <param name="retryInterval">The interval between retries.</param>
    public RetryPolicy(ITransientErrorDetectionStrategy errorDetectionStrategy, int retryCount, TimeSpan retryInterval)
        : this(errorDetectionStrategy, new FixedInterval(retryCount, retryInterval))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryPolicy"/> class with the specified number of retry attempts and backoff parameters for calculating the exponential delay between retries.
    /// </summary>
    /// <param name="errorDetectionStrategy">The <see cref="ITransientErrorDetectionStrategy"/> that is responsible for detecting transient conditions.</param>
    /// <param name="retryCount">The number of retry attempts.</param>
    /// <param name="minBackOff">The minimum backoff time.</param>
    /// <param name="maxBackOff"></param>
    /// <param name="deltaBackOff"></param>
    public RetryPolicy(ITransientErrorDetectionStrategy errorDetectionStrategy, int retryCount, TimeSpan minBackOff, TimeSpan maxBackOff, TimeSpan deltaBackOff)
        : this(errorDetectionStrategy, new ExponentialBackOff(retryCount, minBackOff, maxBackOff, deltaBackOff))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryPolicy"/> class with the specified number of retry attempts and parameters defining the progressive delay between retries.
    /// </summary>
    /// <param name="errorDetectionStrategy">The <see cref="ITransientErrorDetectionStrategy"/> that is responsible for detecting transient conditions.</param>
    /// <param name="retryCount">The number of retry attempts.</param>
    /// <param name="initialInterval">The initial interval that will apply for the first retry.</param>
    /// <param name="increment">The incremental time value that will be used to calculate the progressive delay between retries.</param>
    public RetryPolicy(ITransientErrorDetectionStrategy errorDetectionStrategy, int retryCount, TimeSpan initialInterval, TimeSpan increment)
        : this(errorDetectionStrategy, new Incremental(retryCount, initialInterval, increment))
    {
    }

    /// <summary>
    /// An instance of a callback delegate that will be invoked whenever a retry condition is encountered.
    /// </summary>
    public event EventHandler<RetryingEventArgs> Retrying;

    /// <summary>
    /// Gets the retry strategy.
    /// </summary>
    public RetryStrategy RetryStrategy { get; }

    /// <summary>
    /// Gets the instance of the error detection strategy.
    /// </summary>
    public ITransientErrorDetectionStrategy ErrorDetectionStrategy { get; }

    /// <summary>
    /// Repetitively executes the specified action while it satisfies the current retry policy.
    /// </summary>
    /// <param name="action">A delegate that represents the executable action that doesn't return any results.</param>
    public virtual void ExecuteAction(Action action)
    {
        action.ArgumentNotNull("action");
        ExecuteAction(() =>
        {
            action();
            return default(object);
        });
    }

    /// <summary>
    /// Repetitively executes the specified action while it satisfies the current retry policy.
    /// </summary>
    /// <typeparam name="TResult">The type of result expected from the executable action.</typeparam>
    /// <param name="func">A delegate that represents the executable action that returns the result of type <typeparamref name="TResult"/>.</param>
    /// <returns>The result from the action.</returns>
    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "Validated with Guard")]
    public virtual TResult ExecuteAction<TResult>(Func<TResult> func)
    {
        func.ArgumentNotNull("func");

        var retryCount = 0;
        var shouldRetry = RetryStrategy.GetShouldRetry();

        for (; ; )
        {
            Exception lastError;
            TimeSpan delay;

            try
            {
                return func();
            } catch (RetryLimitExceededException limitExceededEx)
            {
                // The user code can throw a RetryLimitExceededException to force the exit from the retry loop.
                // The RetryLimitExceeded exception can have an inner exception attached to it. This is the exception
                // which we will have to throw up the stack so that callers can handle it.
                if (limitExceededEx.InnerException != null)
                {
                    throw limitExceededEx.InnerException;
                }

                return default;
            } catch (Exception ex)
            {
                lastError = ex;

                if (!(ErrorDetectionStrategy.IsTransient(lastError) && shouldRetry(retryCount++, lastError, out delay)))
                {
                    throw;
                }
            }

            // Perform an extra check in the delay interval. Should prevent from accidentally ending up with the value of -1 that will block a thread indefinitely. 
            // In addition, any other negative numbers will cause an ArgumentOutOfRangeException fault.
            if (delay.TotalMilliseconds < 0)
            {
                delay = TimeSpan.Zero;
            }

            OnRetrying(retryCount, lastError, delay);

            if (retryCount > 1 || !RetryStrategy.FastFirstRetry)
            {
                delay.Milliseconds.MatchApplicationTimeout().WaitForCustomTaskAsync().AsTaskResultAsync();
            }
        }
    }

    /// <summary>
    /// Repetitively executes the specified asynchronous task while it satisfies the current retry policy.
    /// </summary>
    /// <param name="taskAction">A function that returns a started task (also known as "hot" task).</param>
    /// <returns>
    /// A task that will run to completion if the original task completes successfully (either the
    /// first time or after retrying transient failures). If the task fails with a non-transient error or
    /// the retry limit is reached, the returned task will transition to a faulted state and the exception must be observed.
    /// </returns>
    public Task ExecuteAsync(Func<Task> taskAction) => ExecuteAsync(taskAction, default);

    /// <summary>
    /// Repetitively executes the specified asynchronous task while it satisfies the current retry policy.
    /// </summary>
    /// <param name="taskAction">A function that returns a started task (also known as "hot" task).</param>
    /// <param name="cancellationToken">The token used to cancel the retry operation. This token does not cancel the execution of the asynchronous task.</param>
    /// <returns>
    /// Returns a task that will run to completion if the original task completes successfully (either the
    /// first time or after retrying transient failures). If the task fails with a non-transient error or
    /// the retry limit is reached, the returned task will transition to a faulted state and the exception must be observed.
    /// </returns>
    public Task ExecuteAsync(Func<Task> taskAction, CancellationToken cancellationToken)
    {
        return taskAction == null
            ? throw new ArgumentNullException(nameof(taskAction))
            : new AsyncExecution(
                    taskAction,
                    RetryStrategy.GetShouldRetry(),
                    ErrorDetectionStrategy.IsTransient,
                    OnRetrying,
                    RetryStrategy.FastFirstRetry,
                    cancellationToken)
                .ExecuteAsync();
    }

    /// <summary>
    /// Repeatedly executes the specified asynchronous task while it satisfies the current retry policy.
    /// </summary>
    /// <param name="taskFunc">A function that returns a started task (also known as "hot" task).</param>
    /// <returns>
    /// Returns a task that will run to completion if the original task completes successfully (either the
    /// first time or after retrying transient failures). If the task fails with a non-transient error or
    /// the retry limit is reached, the returned task will transition to a faulted state and the exception must be observed.
    /// </returns>
    public Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> taskFunc) => ExecuteAsync(taskFunc, default);

    /// <summary>
    /// Repeatedly executes the specified asynchronous task while it satisfies the current retry policy.
    /// </summary>
    /// <param name="taskFunc">A function that returns a started task (also known as "hot" task).</param>
    /// <param name="cancellationToken">The token used to cancel the retry operation. This token does not cancel the execution of the asynchronous task.</param>
    /// <returns>
    /// Returns a task that will run to completion if the original task completes successfully (either the
    /// first time or after retrying transient failures). If the task fails with a non-transient error or
    /// the retry limit is reached, the returned task will transition to a faulted state and the exception must be observed.
    /// </returns>
    public Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> taskFunc, CancellationToken cancellationToken)
    {
        return taskFunc is null
            ? throw new ArgumentNullException(nameof(taskFunc))
            : new AsyncExecution<TResult>(
                    taskFunc,
                    RetryStrategy.GetShouldRetry(),
                    ErrorDetectionStrategy.IsTransient,
                    OnRetrying,
                    RetryStrategy.FastFirstRetry,
                    cancellationToken)
                .ExecuteAsync();
    }

    /// <summary>
    /// Notifies the subscribers whenever a retry condition is encountered.
    /// </summary>
    /// <param name="retryCount">The current retry attempt count.</param>
    /// <param name="lastError">The exception that caused the retry conditions to occur.</param>
    /// <param name="delay">The delay that indicates how long the current thread will be suspended before the next iteration is invoked.</param>
    protected virtual void OnRetrying(int retryCount, Exception lastError, TimeSpan delay)
    {
        Retrying?.Invoke(this, new RetryingEventArgs(retryCount, delay, lastError));
    }

    /// <summary>
    /// Implements a strategy that ignores any transient errors.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "Instantiated through generics")]
    private sealed class TransientErrorIgnoreStrategy : ITransientErrorDetectionStrategy
    {
        /// <summary>
        /// Always returns false.
        /// </summary>
        /// <param name="ex">The exception.</param>
        /// <returns>Always false.</returns>
        public bool IsTransient(Exception ex) => false;
    }

    /// <summary>
    /// Implements a strategy that treats all exceptions as transient errors.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "Instantiated through generics")]
    private sealed class TransientErrorCatchAllStrategy : ITransientErrorDetectionStrategy
    {
        /// <summary>
        /// Always returns true.
        /// </summary>
        /// <param name="ex">The exception.</param>
        /// <returns>Always true.</returns>
        public bool IsTransient(Exception ex) => true;
    }
}