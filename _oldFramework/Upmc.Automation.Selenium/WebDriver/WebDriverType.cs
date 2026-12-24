namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Represents a WebDriver instance and its associated process ID.
/// </summary>
public class WebDriverType(int pid) : IWebDriverType
{
    /// <summary>
    /// Gets or sets the event firing WebDriver instance.
    /// </summary>
    public EventFiringWebDriver WebDriver { get; set; }
    /// <summary>
    /// Gets or sets the process ID associated with the WebDriver.
    /// </summary>
    public int ProcessId { get; set; } = pid;
}