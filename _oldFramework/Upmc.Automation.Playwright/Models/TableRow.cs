namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents a table row, including its row number and associated columns.
/// </summary>
public class TableRow
{
    /// <summary>
    /// Gets or sets the row number.
    /// </summary>
    public int Row { get; set; }

    /// <summary>
    /// Gets or sets the list of columns within the row.
    /// </summary>
    public List<TableColumn> Columns = [];
}