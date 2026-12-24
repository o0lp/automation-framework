namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents a table header, including its locator and header values.
/// </summary>
public class TableHeader
{
    /// <summary>
    /// Gets or sets the locator for the header element.
    /// </summary>
    public ILocator Element { get; set; }

    /// <summary>
    /// Gets or sets the header values associated with the element.
    /// </summary>
    public ElementValues Header { get; set; }
}