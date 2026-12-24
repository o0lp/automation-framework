namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents a model for comparing widgets.
/// </summary>
public class WidgetsCompareModel
{
    /// <summary>
    /// Gets or sets the name of the widget to compare.
    /// </summary>
    public string WidgetName { get; set; }

    /// <summary>
    /// Gets or sets the type identifier of the widget.
    /// </summary>
    public string typeId { get; set; }
}