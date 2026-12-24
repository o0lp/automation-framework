using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies supported browser types for automation.
/// </summary>
public enum BrowserType
{
    /// <summary>
    /// Google Chrome browser.
    /// </summary>
    [Description("Chrome")]
    Chrome,

    /// <summary>
    /// Mozilla Firefox browser.
    /// </summary>
    [Description("Firefox")]
    Firefox,

    /// <summary>
    /// Microsoft Edge browser.
    /// </summary>
    [Description("Edge")]
    Edge
}