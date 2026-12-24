namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Manages the implicit wait timeout for a WebDriver instance, restoring the original value on disposal.
/// </summary>
public class ImplicitWaitManager : IDisposable
{
    private readonly SeleniumBase _seleniumBase;
    private TimeSpan ImplicitWaitTimeSpan { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImplicitWaitManager"/> class and sets the implicit wait timeout.
    /// </summary>
    /// <param name="seleniumBase">The automation base providing the WebDriver.</param>
    /// <param name="timeout">The timeout value to set for implicit wait (default: 0).</param>
    public ImplicitWaitManager(SeleniumBase seleniumBase, ApplicationTimeouts timeout = 0)
    {
        _seleniumBase = seleniumBase;
        ImplicitWaitTimeSpan = _seleniumBase.WebDriver.Manage().Timeouts().ImplicitWait;
        _seleniumBase.WebDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromMilliseconds(timeout.TimeoutToInt());
    }

    /// <summary>
    /// Restores the original implicit wait timeout value.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the unmanaged resources used by the object and optionally releases the managed resources.
    /// </summary>
    /// <remarks>This method is called by public Dispose methods and the finalizer. When disposing is true,
    /// this method can dispose managed objects. Override this method to release additional resources in a derived
    /// class.</remarks>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            _seleniumBase.WebDriver.Manage().Timeouts().ImplicitWait = ImplicitWaitTimeSpan;
        }

        _disposed = true;
    }

    private bool _disposed;
}