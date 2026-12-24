namespace Upmc.Automation.Domain.TransientFaultHandling;

/// <summary>
/// exponential backoff retry strategy
/// </summary>
public class ExponentialBackOff : RetryStrategy
{
    private readonly int _retryCount;
    private readonly TimeSpan _minBackOff;
    private readonly TimeSpan _maxBackOff;
    private readonly TimeSpan _deltaBackOff;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExponentialBackOff"/> class. 
    /// </summary>
    public ExponentialBackOff()
        : this(DefaultClientRetryCount, DefaultMinBackOff, DefaultMaxBackOff, DefaultClientBackOff)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExponentialBackOff"/> class with the specified retry settings.
    /// </summary>
    /// <param name="retryCount">The maximum number of retry attempts.</param>
    /// <param name="minBackoff">The minimum backoff time</param>
    /// <param name="maxBackoff">The maximum backoff time.</param>
    /// <param name="deltaBackoff">The value that will be used to calculate a random delta in the exponential delay between retries.</param>
    public ExponentialBackOff(int retryCount, TimeSpan minBackoff, TimeSpan maxBackoff, TimeSpan deltaBackoff)
        : this(null, retryCount, minBackoff, maxBackoff, deltaBackoff, DefaultFirstFastRetry)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExponentialBackOff"/> class with the specified name and retry settings.
    /// </summary>
    /// <param name="name">The name of the retry strategy.</param>
    /// <param name="retryCount">The maximum number of retry attempts.</param>
    /// <param name="minBackOff">The minimum backoff time</param>
    /// <param name="maxBackOff">The maximum backoff time.</param>
    /// <param name="deltaBackOff">The value that will be used to calculate a random delta in the exponential delay between retries.</param>
    public ExponentialBackOff(string name, int retryCount, TimeSpan minBackOff, TimeSpan maxBackOff, TimeSpan deltaBackOff)
        : this(name, retryCount, minBackOff, maxBackOff, deltaBackOff, DefaultFirstFastRetry)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExponentialBackOff"/> class with the specified name, retry settings, and fast retry option.
    /// </summary>
    /// <param name="name">The name of the retry strategy.</param>
    /// <param name="retryCount">The maximum number of retry attempts.</param>
    /// <param name="minBackOff">The minimum backoff time</param>
    /// <param name="maxBackOff">The maximum backoff time.</param>
    /// <param name="deltaBackOff">The value that will be used to calculate a random delta in the exponential delay between retries.</param>
    /// <param name="firstFastRetry">true to immediately retry in the first attempt; otherwise, false. The subsequent retries will remain subject to the configured retry interval.</param>
    public ExponentialBackOff(string name, int retryCount, TimeSpan minBackOff, TimeSpan maxBackOff, TimeSpan deltaBackOff, bool firstFastRetry)
        : base(name, firstFastRetry)
    {
        retryCount.ArgumentNotNegativeValue("retryCount");
        minBackOff.Ticks.ArgumentNotNegativeValue("minBackOff");
        maxBackOff.Ticks.ArgumentNotNegativeValue("maxBackOff");
        deltaBackOff.Ticks.ArgumentNotNegativeValue("deltaBackOff");
        minBackOff.TotalMilliseconds.ArgumentNotGreaterThan(maxBackOff.TotalMilliseconds, "minBackOff");

        _retryCount = retryCount;
        _minBackOff = minBackOff;
        _maxBackOff = maxBackOff;
        _deltaBackOff = deltaBackOff;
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
                var random = new Random();
                var delta = (int)((Math.Pow(2.0, currentRetryCount) - 1.0) * random.Next((int)(_deltaBackOff.TotalMilliseconds * 0.8), (int)(_deltaBackOff.TotalMilliseconds * 1.2)));
                var interval = (int)Math.Min(checked(_minBackOff.TotalMilliseconds + delta), _maxBackOff.TotalMilliseconds);

                retryInterval = TimeSpan.FromMilliseconds(interval);

                return true;
            }

            retryInterval = TimeSpan.Zero;
            return false;
        };
    }
}
