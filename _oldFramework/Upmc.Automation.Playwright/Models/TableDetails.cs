namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents details of a table, including pinned left headers and rows.
/// </summary>
public class TableDetails
{
    /// <summary>
    /// Gets or sets the list of pinned left table headers.
    /// </summary>
    public List<TableHeader> PinnedLeftTableHeaders { get; set; }

    /// <summary>
    /// Gets or sets the list of pinned left table rows.
    /// </summary>
    public List<TableRow> PinnedLeftTableRows { get; set; }

    /// <summary>
    /// Gets or sets the list of table headers.
    /// </summary>
    public List<TableHeader> TableHeaders { get; set; }

    /// <summary>
    /// Gets or sets the list of table rows.
    /// </summary>
    public List<TableRow> TableRows { get; set; }
}