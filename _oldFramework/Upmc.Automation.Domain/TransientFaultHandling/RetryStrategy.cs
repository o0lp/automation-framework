namespace Upmc.Automation.Domain.TransientFaultHandling;

/// <summary>
/// Defines a callback delegate that will be invoked whenever a retry condition is encountered.
/// </summary>
/// <param name="retryCount">The current retry attempt count.</param>
/// <param name="lastException">The exception that caused the retry conditions to occur.</param>
/// <param name="delay">The delay that indicates how long the current thread will be suspended before the next iteration is invoked.</param>
/// <returns><see langword="true"/> if a retry is allowed; otherwise, <see langword="false"/>.</returns>
public delegate bool ShouldRetry(int retryCount, Exception lastException, out TimeSpan delay);

/// <summary>
/// represents the base class for all retry strategies.
/// </summary>
public abstract class RetryStrategy
{
    /// <summary>
    /// Represents the default flag indicating whether the first retry attempt will be made immediately,
    /// whereas subsequent retries will remain subject to the retry interval.
    /// </summary>
    public const bool DefaultFirstFastRetry = true;
    /// <summary>
    /// Represents the default number of retry attempts.
    /// </summary>
    public const int DefaultClientRetryCount = 10;

    /// <summary>
    /// Gets or sets a value indicating whether the first retry attempt will be made immediately,
    /// whereas subsequent retries will remain subject to the retry interval.
    /// </summary>
    public bool FastFirstRetry { get; }

    /// <summary>
    /// Represents the default amount of time used when calculating a random delta in the exponential delay between retries.
    /// </summary>
    public static readonly TimeSpan DefaultClientBackOff = TimeSpan.FromSeconds(10.0);

    /// <summary>
    /// Represents the default maximum amount of time used when calculating the exponential delay between retries.
    /// </summary>
    public static readonly TimeSpan DefaultMaxBackOff = TimeSpan.FromSeconds(30.0);

    /// <summary>
    /// Represents the default minimum amount of time used when calculating the exponential delay between retries.
    /// </summary>
    public static readonly TimeSpan DefaultMinBackOff = TimeSpan.FromSeconds(1.0);

    /// <summary>
    /// Represents the default interval between retries.
    /// </summary>
    public static readonly TimeSpan DefaultRetryInterval = TimeSpan.FromSeconds(1.0);

    /// <summary>
    /// Represents the default time increment between retry attempts in the progressive delay policy.
    /// </summary>
    public static readonly TimeSpan DefaultRetryIncrement = TimeSpan.FromSeconds(1.0);

    /// <summary>
    /// Gets the name of the retry strategy.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Returns a default policy that performs no retries, but invokes the action only once.
    /// </summary>
    public static RetryStrategy NoRetry { get; } = new FixedInterval(0, DefaultRetryInterval);

    /// <summary>
    /// Returns a default policy that implements a fixed retry interval configured with the <see cref="RetryStrategy.DefaultClientRetryCount"/> and <see cref="RetryStrategy.DefaultRetryInterval"/> parameters.
    /// The default retry policy treats all caught exceptions as transient errors.
    /// </summary>
    public static RetryStrategy DefaultFixed { get; } = new FixedInterval(DefaultClientRetryCount, DefaultRetryInterval);

    /// <summary>
    /// Returns a default policy that implements a progressive retry interval configured with the <see cref="RetryStrategy.DefaultClientRetryCount"/>, <see cref="RetryStrategy.DefaultRetryInterval"/>, and <see cref="RetryStrategy.DefaultRetryIncrement"/> parameters.
    /// The default retry policy treats all caught exceptions as transient errors.
    /// </summary>
    public static RetryStrategy DefaultProgressive { get; } = new Incremental(DefaultClientRetryCount, DefaultRetryInterval, DefaultRetryIncrement);

    /// <summary>
    /// Returns a default policy that implements a random exponential retry interval configured with the <see cref="RetryStrategy.DefaultClientRetryCount"/>, <see cref="DefaultMinBackOff"/>, <see cref="DefaultMaxBackOff"/>, and <see cref="DefaultClientBackOff"/> parameters.
    /// The default retry policy treats all caught exceptions as transient errors.
    /// </summary>
    public static RetryStrategy DefaultExponential { get; } = new ExponentialBackOff(DefaultClientRetryCount, DefaultMinBackOff, DefaultMaxBackOff, DefaultClientBackOff);

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryStrategy"/> class. 
    /// </summary>
    /// <param name="name">The name of the retry strategy.</param>
    /// <param name="firstFastRetry">true to immediately retry in the first attempt; otherwise, false. The subsequent retries will remain subject to the configured retry interval.</param>
    protected RetryStrategy(string name, bool firstFastRetry)
    {
        Name = name;
        FastFirstRetry = firstFastRetry;
    }

    /// <summary>
    /// Returns the corresponding ShouldRetry delegate.
    /// </summary>
    /// <returns>The ShouldRetry delegate.</returns>
    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Needs to be a new instance each time.")]
    public abstract ShouldRetry GetShouldRetry();
}