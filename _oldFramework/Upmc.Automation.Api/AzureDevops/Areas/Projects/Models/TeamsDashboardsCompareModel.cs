using Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Models;

namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Model used for comparing dashboards and their count for a team.
/// </summary>
public class TeamsDashboardsCompareModel
{
    /// <summary>
    /// Gets or sets the name of the team.
    /// </summary>
    public string TeamName { get; set; }

    /// <summary>
    /// Gets or sets the number of dashboards associated with the team.
    /// </summary>
    public int DashboardCount { get; set; }

    /// <summary>
    /// Gets or sets the list of dashboards for comparison.
    /// </summary>
    public List<DashboardsCompareModel> Dashboards { get; set; }
}