namespace Upmc.Automation.Domain.TransientFaultHandling;

/// <summary>
/// incremental retry strategy
/// </summary>
public class Incremental : RetryStrategy
{
    private readonly int _retryCount;
    private readonly TimeSpan _initialInterval;
    private readonly TimeSpan _increment;

    /// <summary>
    /// Initializes a new instance of the <see cref="Incremental"/> class. 
    /// </summary>
    public Incremental() : this(DefaultClientRetryCount, DefaultRetryInterval, DefaultRetryIncrement)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Incremental"/> class with the specified retry settings.
    /// </summary>
    /// <param name="retryCount">The number of retry attempts.</param>
    /// <param name="initialInterval">The initial interval that will apply for the first retry.</param>
    /// <param name="increment">The incremental time value that will be used to calculate the progressive delay between retries.</param>
    public Incremental(int retryCount, TimeSpan initialInterval, TimeSpan increment) : this(null, retryCount, initialInterval, increment)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Incremental"/> class with the specified name and retry settings.
    /// </summary>
    /// <param name="name">The retry strategy name.</param>
    /// <param name="retryCount">The number of retry attempts.</param>
    /// <param name="initialInterval">The initial interval that will apply for the first retry.</param>
    /// <param name="increment">The incremental time value that will be used to calculate the progressive delay between retries.</param>
    public Incremental(string name, int retryCount, TimeSpan initialInterval, TimeSpan increment) : this(name, retryCount, initialInterval, increment, DefaultFirstFastRetry)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Incremental"/> class with the specified number of retry attempts, time interval, retry strategy, and fast start option. 
    /// </summary>
    /// <param name="name">The retry strategy name.</param>
    /// <param name="retryCount">The number of retry attempts.</param>
    /// <param name="initialInterval">The initial interval that will apply for the first retry.</param>
    /// <param name="increment">The incremental time value that will be used to calculate the progressive delay between retries.</param>
    /// <param name="firstFastRetry">true to immediately retry in the first attempt; otherwise, false. The subsequent retries will remain subject to the configured retry interval.</param>
    public Incremental(string name, int retryCount, TimeSpan initialInterval, TimeSpan increment, bool firstFastRetry) : base(name, firstFastRetry)
    {
        retryCount.ArgumentNotNegativeValue(nameof(retryCount));
        initialInterval.Ticks.ArgumentNotNegativeValue("initialInterval");
        increment.Ticks.ArgumentNotNegativeValue("increment");

        _retryCount = retryCount;
        _initialInterval = initialInterval;
        _increment = increment;
    }

    /// <summary>
    /// Returns the corresponding ShouldRetry delegate.
    /// </summary>
    /// <returns>The ShouldRetry delegate.</returns>
    public override ShouldRetry GetShouldRetry()
    {
        return delegate (int currentRetryCount, Exception lastException, out TimeSpan retryInterval)
        {
            if (currentRetryCount < _retryCount)
            {
                retryInterval = TimeSpan.FromMilliseconds(_initialInterval.TotalMilliseconds + (_increment.TotalMilliseconds * currentRetryCount));
                return true;
            }

            retryInterval = TimeSpan.Zero;
            return false;
        };
    }
}