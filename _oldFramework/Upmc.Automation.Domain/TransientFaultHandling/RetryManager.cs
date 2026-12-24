namespace Upmc.Automation.Domain.TransientFaultHandling;

/// <summary>
/// represents the retry manager for handling transient faults
/// </summary>
public class RetryManager
{
    /// <summary>
    /// Sets the specified retry manager as the default retry manager.
    /// </summary>
    /// <param name="retryManager">The retry manager.</param>
    /// <param name="throwIfSet">true to throw an exception if the manager is already set; otherwise, false. Defaults to <see langword="true"/>.</param>
    /// <exception cref="InvalidOperationException">The singleton is already set and <paramref name="throwIfSet"/> is true.</exception>
    public static void SetDefault(RetryManager retryManager, bool throwIfSet = true)
    {
        if (_defaultRetryManager != null && throwIfSet && retryManager != _defaultRetryManager)
        {
            throw new InvalidOperationException("The RetryManager is already set!");
        }

        _defaultRetryManager = retryManager;
    }

    /// <summary>
    /// Gets the default <see cref="RetryManager"/> for the application.
    /// </summary>
    /// <remarks>You can update the default retry manager by calling the <see cref="RetryManager.SetDefault"/> method.</remarks>
    public static RetryManager Instance
    {
        get
        {
            var instance = _defaultRetryManager;

            if (instance is not null)
            {
                return instance;
            }

            var errMsg = new StringBuilder()
                .AppendLine("The default RetryManager has not been set. Set it by invoking the RetryManager. ")
                .AppendLine("SetDefault static method, or if you are using declarative configurations, you can invoke the RetryPolicyFactory.")
                .AppendLine("CreateDefault() method to automatically create the retry manager from the configuration file")
                .ToString();
            throw new InvalidOperationException(errMsg);
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryManager"/> class.
    /// </summary>
    /// <param name="retryStrategies">The complete set of retry strategies.</param>
    public RetryManager(IEnumerable<RetryStrategy> retryStrategies)
        : this(retryStrategies, null, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryManager"/> class with the specified retry strategies and default retry strategy name.
    /// </summary>
    /// <param name="retryStrategies">The complete set of retry strategies.</param>
    /// <param name="defaultRetryStrategyName">The default retry strategy.</param>
    public RetryManager(IEnumerable<RetryStrategy> retryStrategies, string defaultRetryStrategyName)
        : this(retryStrategies, defaultRetryStrategyName, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryManager"/> class with the specified retry strategies and defaults.
    /// </summary>
    /// <param name="retryStrategies">The complete set of retry strategies.</param>
    /// <param name="defaultRetryStrategyName">The default retry strategy.</param>
    /// <param name="defaultRetryStrategyNamesMap">The names of the default strategies for different technologies.</param>
    public RetryManager(IEnumerable<RetryStrategy> retryStrategies, string defaultRetryStrategyName, IDictionary<string, string> defaultRetryStrategyNamesMap)
    {
        _retryStrategies = retryStrategies.ToDictionary(p => p.Name);
        var defaultRetryStrategyNamesMap1 = defaultRetryStrategyNamesMap;
        DefaultRetryStrategyName = defaultRetryStrategyName;
        _defaultRetryStrategiesMap = new Dictionary<string, RetryStrategy>();

        if (defaultRetryStrategyNamesMap1 == null)
        {
            return;
        }

        foreach (var map in defaultRetryStrategyNamesMap1.Where(x => !string.IsNullOrWhiteSpace(x.Value)))
        {
            if (!_retryStrategies.TryGetValue(map.Value, out var strategy))
            {
                throw new ArgumentOutOfRangeException(nameof(defaultRetryStrategyNamesMap), $"Default retry strategy for technology {map.Key}, named '{map.Value}', is not defined.");
            }

            _defaultRetryStrategiesMap.Add(map.Key, strategy);
        }
    }

    /// <summary>
    /// Gets or sets the default retry strategy name.
    /// </summary>
    public string DefaultRetryStrategyName
    {
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                if (_retryStrategies.TryGetValue(value, out var strategy))
                {
                    _defaultRetryStrategyName = value;
                    _defaultStrategy = strategy;
                } else
                {
                    throw new ArgumentOutOfRangeException($"The retry strategy with name '{value}' cannot be found.");
                }
            } else
            {
                _defaultRetryStrategyName = null;
            }
        }
    }

    /// <summary>
    /// Returns a retry policy with the specified error detection strategy and the default retry strategy defined in the configuration. 
    /// </summary>
    /// <typeparam name="T">The type that implements the <see cref="ITransientErrorDetectionStrategy"/> interface that is responsible for detecting transient conditions.</typeparam>
    /// <returns>A new retry policy with the specified error detection strategy and the default retry strategy defined in the configuration.</returns>
    public virtual RetryPolicy<T> GetRetryPolicy<T>()
        where T : ITransientErrorDetectionStrategy, new()
    {
        return new RetryPolicy<T>(GetRetryStrategy());
    }

    /// <summary>
    /// Returns a retry policy with the specified error detection strategy and retry strategy.
    /// </summary>
    /// <typeparam name="T">The type that implements the <see cref="ITransientErrorDetectionStrategy"/> interface that is responsible for detecting transient conditions.</typeparam>
    /// <param name="retryStrategyName">The retry strategy name, as defined in the configuration.</param>
    /// <returns>A new retry policy with the specified error detection strategy and the default retry strategy defined in the configuration.</returns>
    public virtual RetryPolicy<T> GetRetryPolicy<T>(string retryStrategyName) where T : ITransientErrorDetectionStrategy, new()
    {
        return new RetryPolicy<T>(GetRetryStrategy(retryStrategyName));
    }

    /// <summary>
    /// Returns the default retry strategy defined in the configuration.
    /// </summary>
    /// <returns>The retry strategy that matches the default strategy.</returns>
    public virtual RetryStrategy GetRetryStrategy() => _defaultStrategy;

    /// <summary>
    /// Returns the retry strategy that matches the specified name.
    /// </summary>
    /// <param name="retryStrategyName">The retry strategy name.</param>
    /// <returns>The retry strategy that matches the specified name.</returns>
    public virtual RetryStrategy GetRetryStrategy(string retryStrategyName)
    {
        retryStrategyName.ArgumentNotNullOrEmptyString("retryStrategyName");

        return !_retryStrategies.TryGetValue(retryStrategyName, out var retryStrategy)
            ? throw new ArgumentOutOfRangeException($"The retry strategy with name '{retryStrategyName}' cannot be found!")
            : retryStrategy;
    }

    /// <summary>
    /// Returns the retry strategy for the specified technology.
    /// </summary>
    /// <param name="technology">The technology to get the default retry strategy for.</param>
    /// <returns>The retry strategy for the specified technology.</returns>
    public virtual RetryStrategy GetDefaultRetryStrategy(string technology)
    {
        technology.ArgumentNotNullOrEmptyString("technology");

        if (!_defaultRetryStrategiesMap.TryGetValue(technology, out var retryStrategy))
        {
            retryStrategy = _defaultStrategy;
        }

        return retryStrategy ?? throw new ArgumentOutOfRangeException($"Default retry strategy for technology {technology} was not not defined, and there is no overall default strategy!");
    }

    private static RetryManager _defaultRetryManager;
    private string _defaultRetryStrategyName;
    private readonly IDictionary<string, RetryStrategy> _defaultRetryStrategiesMap;
    private readonly IDictionary<string, RetryStrategy> _retryStrategies;
    private RetryStrategy _defaultStrategy;
}
