namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Provides a fluent wait implementation for WebDriver with configurable timeout and polling intervals.
/// </summary>
public class FluentWait : IDisposable
{
    /// <summary>
    /// Implementation of DefaultWait interface that provides the ability
    /// to wait for an arbitrary condition during test execution, and allows
    /// configuring of timeout and polling intervals.
    /// </summary>
    /// <param name="seleniumBase"></param>
    /// <param name="timeout">Sets how long to wait for the evaluated condition to be true (default 500 milliseconds)</param>
    /// <param name="pollInterval">Sets how often the condition is evaluated (default 500 milliseconds)</param>
    /// <param name="exception">Sets the message displayed when time expires</param>
    /// <param name="failOnError">Fail test on error when <see cref="bool">true</see></param>
    /// <param name="ignoredExceptionTypes"></param>
    public FluentWait(
        SeleniumBase seleniumBase,
        ApplicationTimeouts timeout,
        ApplicationTimeouts pollInterval,
        string exception = null,
        bool failOnError = true,
        IReadOnlyList<Type> ignoredExceptionTypes = null)
    {
        _seleniumBase = seleniumBase;
        _driver = _seleniumBase.WebDriver;
        _timeouts = _driver.Manage().Timeouts();
        exception ??= "Failed to meet the expected condition before expiration of specified timeout!";
        ManageDriverTimeouts(timeout);

        try
        {
            Wait = new DefaultWait<IWebDriver>(_driver)
            {
                Timeout = TimeoutToTimeSpan((int)timeout),
                PollingInterval = TimeoutToTimeSpan((int)pollInterval),
                Message = exception
            };

            if (ignoredExceptionTypes?.Count > 0)
            {
                Wait.IgnoreExceptionTypes([.. ignoredExceptionTypes]);
            }
        } catch (Exception ex)
        {
            if (!failOnError)
            {
                return;
            }

            seleniumBase.WriteEvent(LogEventType.Exception, $"{nameof(ex)}: {exception}\n{ex}");
            throw;
        }
    }

    /// <summary>
    /// Releases the unmanaged resources used by the object and optionally releases the managed resources.
    /// </summary>
    /// <remarks>This method is called by public Dispose methods and the finalizer. When disposing is true,
    /// this method releases all resources held by managed objects. When disposing is false, only unmanaged resources
    /// are released. Override this method to provide custom cleanup logic for derived classes.</remarks>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            _seleniumBase.WebDriver.Manage().Timeouts().AsynchronousJavaScript = _timeouts.AsynchronousJavaScript;
            _seleniumBase.WebDriver.Manage().Timeouts().ImplicitWait = _timeouts.ImplicitWait;
            _seleniumBase.WebDriver.Manage().Timeouts().PageLoad = _timeouts.PageLoad;
        }

        _disposed = true;
    }

    /// <summary>
    /// From IDisposable - Resets the ImplicitWait timeout back to the original value
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// An implementation of the <see cref="T:OpenQA.Selenium.Support.UI.IWait`1" /> interface that may have
    /// its timeout and polling interval configured on the fly.
    /// </summary>
    public DefaultWait<IWebDriver> Wait { get; }

    private readonly SeleniumBase _seleniumBase;
    private readonly EventFiringWebDriver _driver;
    private readonly ITimeouts _timeouts;
    private bool _disposed;

    private void ManageDriverTimeouts(ApplicationTimeouts timeout)
    {
        var implicitWait = TimeoutToTimeSpan((int)timeout);

        _driver.Manage().Timeouts().ImplicitWait = implicitWait;
    }

    private static TimeSpan TimeoutToTimeSpan(int value) => TimeSpan.FromMilliseconds(value);
}