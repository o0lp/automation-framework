namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents details of a small table, including headers and rows.
/// </summary>
public class SmallTableDetails
{
    /// <summary>
    /// Gets or sets the list of table headers.
    /// </summary>
    public List<TableHeader> TableHeaders { get; set; }

    /// <summary>
    /// Gets or sets the list of table rows.
    /// </summary>
    public List<TableRow> TableRows { get; set; }
}