using System.Collections.ObjectModel;
using IOptions = OpenQA.Selenium.IOptions;

namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Represents a mobile WebDriver with navigation, window, and management capabilities.
/// </summary>
public interface IMobileDriver : ISearchContext, IDisposable
{
    /// <summary>
    /// Gets or sets the current URL.
    /// </summary>
    string Url { get; set; }
    /// <summary>
    /// Gets the title of the current page.
    /// </summary>
    string Title { get; }
    /// <summary>
    /// Gets the page source of the current page.
    /// </summary>
    string PageSource { get; }
    /// <summary>
    /// Gets the current window handle.
    /// </summary>
    string CurrentWindowHandle { get; }
    /// <summary>
    /// Gets a read-only collection of window handles.
    /// </summary>
    ReadOnlyCollection<string> WindowHandles { get; }

    /// <summary>
    /// Closes the current window.
    /// </summary>
    void Close();

    /// <summary>
    /// Quits the driver and closes every associated window.
    /// </summary>
    void Quit();

    /// <summary>
    /// Gets the options interface for managing the driver.
    /// </summary>
    IOptions Manage();

    /// <summary>
    /// Gets the navigation interface for the driver.
    /// </summary>
    INavigation Navigate();

    /// <summary>
    /// Gets the target locator interface for switching context.
    /// </summary>
    ITargetLocator SwitchTo();
}