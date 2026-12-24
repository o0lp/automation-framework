namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Model used for comparing dashboards in a flat structure for a team.
/// </summary>
public class TeamsDashboardsFlatCompareModel
{
    /// <summary>
    /// Gets or sets the name of the team.
    /// </summary>
    public string TeamName { get; set; }

    /// <summary>
    /// Gets or sets the name of the dashboard.
    /// </summary>
    public string DashboardName { get; set; }
}