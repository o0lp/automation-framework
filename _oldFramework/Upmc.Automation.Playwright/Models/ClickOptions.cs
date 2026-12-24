#nullable enable
using Upmc.Automation.Playwright.Enums;

namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents options for performing a click action on a web element in Playwright automation.
/// </summary>
public class ClickOptions
{
    /// <summary>
    /// Contains additional configuration settings for the click action.
    /// </summary>
    public LocatorClickOptions? Options = null;

    /// <summary>
    /// Encapsulates waiting options for ensuring conditions before or after the click action.
    /// </summary>
    public WaitingOptions WaitingOptions = WaitingOptions.Default;

    /// <summary>
    /// Determines whether a "Tab" key should be sent after the click action.
    /// </summary>
    public bool SendTab = true;
}