namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents the size of a widget.
/// </summary>
public class WidgetsSize
{
    /// <summary>
    /// Gets or sets the number of rows the widget spans on the dashboard grid.
    /// </summary>
    public int rowSpan { get; set; }

    /// <summary>
    /// Gets or sets the number of columns the widget spans on the dashboard grid.
    /// </summary>
    public int columnSpan { get; set; }
}