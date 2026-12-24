namespace Upmc.Automation.Domain.Helpers;

/// <summary>
/// retry helper methods
/// </summary>
public static class RetryHelper
{
    /// <summary>
    /// Standard mechanism for retry policy to determine when the required <paramref name="action"/>
    /// has met the conditions for completion
    /// </summary>
    /// <param name="action"></param>
    /// <param name="retryCount"></param>
    /// <param name="retryInterval"></param>
    /// <returns><see cref="bool"/></returns>
    public static bool Retry(
        Func<bool> action,
        int retryCount = 5,
        ApplicationTimeouts retryInterval = ApplicationTimeouts.Fast)
    {
        bool success;
        var currentNumberOfRetries = retryCount;

        do
        {
            if (currentNumberOfRetries < retryCount)
            {
                retryInterval.WaitForCustomTaskAsync().AsTaskResultAsync();
            }

            success = action.Invoke();
        } while (currentNumberOfRetries-- > 0 && success is false);

        return success;
    }

    /// <summary>
    /// Retry the specified <paramref name="action"/> ignoring the exceptions
    /// </summary>
    /// <param name="action"></param>
    /// <param name="condition"></param>
    /// <param name="retryCount"></param>
    /// <param name="retryInterval"></param>
    /// <exception cref="Exception"></exception>
    public static void RetryAction(
        Action action,
        Func<bool> condition,
        int retryCount = 5,
        ApplicationTimeouts retryInterval = ApplicationTimeouts.SuperFast)
    {
        for (var retry = 1; retry <= retryCount; retry++)
        {
            action();
            if (condition())
            {
                return;
            }

            retryInterval.WaitForCustomTaskAsync().AsTaskResultAsync();
        }

        throw new Exception("The condition was not met after " + retryCount + " retries.");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="action"></param>
    /// <param name="numberOfRetries"></param>
    /// <returns><see cref="RetryResult"/></returns>
    public static RetryResult RetryWithExceptions(
        Func<bool> action,
        int numberOfRetries) => RetryWithExceptions<Exception>(action, numberOfRetries);

    /// <summary>
    /// Retry the specified <paramref name="action"/> ignoring the specified exception
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="action"></param>
    /// <param name="numberOfRetries"></param>
    /// <returns><see cref="RetryResult"/></returns>
    public static RetryResult RetryWithExceptions<T>(
        Func<bool> action,
        int numberOfRetries) where T : Exception
    {
        Exception lastException = null;
        var success = Retry(() =>
        {
            try
            {
                return action();
            } catch (T ex)
            {
                lastException = ex;
                return false;
            }
        }, numberOfRetries);

        return new RetryResult
        {
            Success = success,
            LastException = lastException
        };
    }
}