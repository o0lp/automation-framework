using Upmc.Automation.Api.AzureDevops.Areas.Projects.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Library;

/// <summary>
/// Provides static methods for interacting with Azure DevOps Projects API.
/// </summary>
public class ProjectsLibrary
{
    /// <summary>
    /// Gets all teams for a specified project by project ID.
    /// </summary>
    /// <param name="projectId">The unique identifier of the project.</param>
    /// <param name="top">The maximum number of teams to return.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetTeamsByProject(string projectId, int top, DevOpsOrganization organization = DevOpsOrganization.Default, bool displayUrlLogging = false)
    {
        var request = new ProjectsService().GetTeamsByProject(organization, projectId, top);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all projects at the organization level.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetProjects(DevOpsOrganization organization = DevOpsOrganization.Default, bool displayUrlLogging = false)
    {
        var request = new ProjectsService().GetProjects(organization);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}