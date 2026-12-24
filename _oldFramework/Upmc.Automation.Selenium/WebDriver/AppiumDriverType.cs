namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Represents an Appium driver instance and its associated process ID.
/// </summary>
public class AppiumDriverType(int pid)
{
    /// <summary>
    /// Gets or sets the Appium mobile driver instance.
    /// </summary>
    public AppiumDriver AppiumMobileDriver { get; set; }

    /// <summary>
    /// Gets the process ID associated with the Appium driver.
    /// </summary>
    public int ProcessId { get; private set; } = pid;
}
