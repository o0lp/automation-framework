using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies automation processes supported by the framework.
/// </summary>
public enum AutomationProcesses
{
    /// <summary>Appium driver process.</summary>
    [Description("appium"), Display(Name = "appium")] AppiumDriver,
    /// <summary>Android driver process.</summary>
    [Description("android"), Display(Name = "android")] AndroidDriver,
    /// <summary>Chrome browser process.</summary>
    [Description("chrome"), Display(Name = "chrome")] Chrome,
    /// <summary>Chrome driver process.</summary>
    [Description("chromedriver"), Display(Name = "chromedriver")] ChromeDriver,
    /// <summary>Firefox browser process.</summary>
    [Description("firefox"), Display(Name = "firefox")] FireFox,
    /// <summary>Gecko driver process.</summary>
    [Description("geckodriver"), Display(Name = "geckodriver")] GeckoDriver,
    /// <summary>iOS driver process.</summary>
    [Description("iosdriver"), Display(Name = "iosdriver")] IosDriver,
    /// <summary>Microsoft Edge browser process.</summary>
    [Description("msedge"), Display(Name = "msedge")] MsEdge,
    /// <summary>Microsoft Edge driver process.</summary>
    [Description("msedgedriver"), Display(Name = "msedgedriver")] MsEdgeDriver,
    /// <summary>WebDriver process.</summary>
    [Description("webdriver"), Display(Name = "webdriver")] WebDriver
}