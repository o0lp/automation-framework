namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Represents a web control abstraction for interacting with web elements and drivers.
/// </summary>
public interface IWebControl
{
    /// <summary>
    /// Executes JavaScript on the mapped element.
    /// </summary>
    /// <param name="script">The JavaScript code to execute.</param>
    /// <returns>The result of the script execution.</returns>
    object ExecuteJavascriptOnElement(string script);

    /// <summary>
    /// Executes JavaScript on the shadow host element.
    /// </summary>
    /// <param name="script">The JavaScript code to execute.</param>
    /// <returns>The search context for the shadow host.</returns>
    ISearchContext ExecuteJavaScriptOnShadowHost(string script);

    /// <summary>
    /// Gets the mapped web element.
    /// </summary>
    IWebElement MappedElement { get; }

    /// <summary>
    /// Gets the event firing web driver instance.
    /// </summary>
    EventFiringWebDriver WebDriver { get; }

    /// <summary>
    /// Gets the wrapped web element.
    /// </summary>
    IWebElement WrappedElement { get; }

    /// <summary>
    /// Gets a value indicating whether the element is displayed.
    /// </summary>
    bool Displayed { get; }

    /// <summary>
    /// Gets a value indicating whether the element is enabled.
    /// </summary>
    bool Enabled { get; }
}