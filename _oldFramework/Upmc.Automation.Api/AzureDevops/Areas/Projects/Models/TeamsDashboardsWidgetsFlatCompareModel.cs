#nullable enable
namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Model used for comparing widgets in dashboards in a flat structure for a team.
/// </summary>
public class TeamsDashboardsWidgetsFlatCompareModel
{
    /// <summary>
    /// Gets or sets the name of the team.
    /// </summary>
    public string TeamName { get; set; } = null!;

    /// <summary>
    /// Gets or sets the name of the dashboard.
    /// </summary>
    public string DashboardName { get; set; } = null!;

    /// <summary>
    /// Gets or sets the name of the widget.
    /// </summary>
    public string WidgetName { get; set; } = null!;

    /// <summary>
    /// Gets or sets the type of the widget.
    /// </summary>
    public string? WidgetType { get; set; }
}