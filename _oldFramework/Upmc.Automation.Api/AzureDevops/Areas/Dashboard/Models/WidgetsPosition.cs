namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents the position of a widget on the dashboard.
/// </summary>
public class WidgetsPosition
{
    /// <summary>
    /// Gets or sets the row index of the widget on the dashboard grid.
    /// </summary>
    public int row { get; set; }

    /// <summary>
    /// Gets or sets the column index of the widget on the dashboard grid.
    /// </summary>
    public int column { get; set; }
}