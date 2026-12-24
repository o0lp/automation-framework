namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

/// <summary>
/// Represents a model for comparing dashboards and their widgets.
/// </summary>
public class DashboardsCompareModel
{
    /// <summary>
    /// The name of the dashboard.
    /// </summary>
    public string DashboardName { get; set; }

    /// <summary>
    /// The number of widgets in the dashboard.
    /// </summary>
    public int WidgetsCount { get; set; }

    /// <summary>
    /// The list of widget comparison models.
    /// </summary>
    public List<WidgetsCompareModel> Widgets { get; set; }
}