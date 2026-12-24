using Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Dashboard.Library;

/// <summary>
/// Provides methods for retrieving Azure DevOps dashboards and their widgets by team.
/// </summary>
public class DashboardLibrary
{
    /// <summary>
    /// Gets all dashboards for a specified team.
    /// </summary>
    /// <param name="team">The name of the team.</param>
    /// <param name="organization">The Azure DevOps organization.</param>
    /// <param name="project">The Azure DevOps project.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging.</param>
    /// <returns>A <see><cref>Response</cref></see> containing dashboard information.</returns>
    public static async Task<Response<dynamic>> GetDashboardsByTeam(string team, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new DashboardService().GetDashboardsByTeam(organization, project, team);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all widgets for a specified dashboard and team.
    /// </summary>
    /// <param name="team">The name of the team.</param>
    /// <param name="dashboardId">The dashboard identifier.</param>
    /// <param name="organization">The Azure DevOps organization.</param>
    /// <param name="project">The Azure DevOps project.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging.</param>
    /// <returns>A <see><cref>Response</cref></see> containing widget information.</returns>
    public static async Task<Response<dynamic>> GetDashboardsWidgetsByTeam(string team, string dashboardId, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new DashboardService().GetDashboardsWidgetsByTeam(organization, project, team, dashboardId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}