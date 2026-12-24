#nullable enable
using Upmc.Automation.Playwright.Enums;

namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents options for filling input fields during Playwright automation.
/// </summary>
public class FillOptions
{
    /// <summary>
    /// Contains additional configuration settings for the fill action.
    /// </summary>
    public LocatorFillOptions? Options = null;

    /// <summary>
    /// Encapsulates waiting options for ensuring conditions before or after the fill action.
    /// </summary>
    public WaitingOptions WaitingOptions = WaitingOptions.Default;

    /// <summary>
    /// Determines whether a "Tab" key should be sent after the fill action.
    /// </summary>
    public bool SendTab = true;
}