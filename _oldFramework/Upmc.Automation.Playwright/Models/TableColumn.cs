namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents a table column, including its locator, header, value, and column identifier.
/// </summary>
public class TableColumn
{
    /// <summary>
    /// Gets or sets the locator for the column element.
    /// </summary>
    public ILocator Element { get; set; }

    /// <summary>
    /// Gets or sets the header values associated with the column.
    /// </summary>
    public ElementValues Header { get; set; }

    /// <summary>
    /// Gets or sets the value of the column.
    /// </summary>
    public ElementValues Value { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier for the column.
    /// </summary>
    public string ColId { get; set; }

    /// <summary>
    /// Gets or sets the locator for the column identifier element.
    /// </summary>
    public ILocator ColumnIdElement { get; set; }
}