namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Provides static properties for page object timeouts and WebDriver configuration.
/// </summary>
public interface IPageObjects
{
    /// <summary>
    /// Gets or sets the extended timeout value.
    /// </summary>
    static ApplicationTimeouts ExtendedTimeout { get; set; }
    /// <summary>
    /// Gets or sets the fast timeout value.
    /// </summary>
    static ApplicationTimeouts FastTimeout { get; set; }
    /// <summary>
    /// Gets or sets the implicit wait timeout value.
    /// </summary>
    static ApplicationTimeouts ImplicitWaitTimeout { get; set; }
    /// <summary>
    /// Gets or sets the intermediate timeout value.
    /// </summary>
    static ApplicationTimeouts IntermediateTimeout { get; set; }
    /// <summary>
    /// Gets or sets the long timeout value.
    /// </summary>
    static ApplicationTimeouts LongTimeout { get; set; }
    /// <summary>
    /// Gets or sets the medium quick timeout value.
    /// </summary>
    static ApplicationTimeouts MediumQuickTimeout { get; set; }
    /// <summary>
    /// Gets or sets the medium long timeout value.
    /// </summary>
    static ApplicationTimeouts MediumLongTimeout { get; set; }
    /// <summary>
    /// Gets or sets the medium short timeout value.
    /// </summary>
    static ApplicationTimeouts MediumShortTimeout { get; set; }
    /// <summary>
    /// Gets or sets the medium timeout value.
    /// </summary>
    static ApplicationTimeouts MediumTimeout { get; set; }
    /// <summary>
    /// Gets or sets the page load timeout value.
    /// </summary>
    static ApplicationTimeouts PageLoadTimeout { get; set; }
    /// <summary>
    /// Gets or sets the quick timeout value.
    /// </summary>
    static ApplicationTimeouts QuickTimeout { get; set; }
    /// <summary>
    /// Gets or sets the short timeout value.
    /// </summary>
    static ApplicationTimeouts ShortTimeout { get; set; }
    /// <summary>
    /// Gets or sets the super fast timeout value.
    /// </summary>
    static ApplicationTimeouts SuperFastTimeout { get; set; }
    /// <summary>
    /// Gets or sets the driver type.
    /// </summary>
    static DriverTypes DriverType { get; set; }
    /// <summary>
    /// Gets or sets the WebDriver instance.
    /// </summary>
    static IWebDriver WebDriver { get; set; }
}