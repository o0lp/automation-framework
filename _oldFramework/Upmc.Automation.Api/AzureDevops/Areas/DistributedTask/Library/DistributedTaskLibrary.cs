using Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Library;

/// <summary>
/// Provides methods for interacting with Azure DevOps distributed tasks, variable groups, agent pools, and task groups.
/// </summary>
public class DistributedTaskLibrary
{
    /// <summary>
    /// Gets all variable groups in a specified project.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization.</param>
    /// <param name="project">The Azure DevOps project.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging.</param>
    /// <returns>A <see><cref>Response</cref></see> containing variable group information.</returns>
    public static async Task<Response<dynamic>> GetVariableGroups(DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new DistributedTaskService().GetVariableGroups(organization, project);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all agent pools at the organization level.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging.</param>
    /// <returns>A <see><cref>Response</cref></see> containing agent pool information.</returns>
    public static async Task<Response<dynamic>> GetAgentPools(DevOpsOrganization organization, bool displayUrlLogging = false)
    {
        var request = new DistributedTaskService().GetAgentPools(organization);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all task groups at the organization level.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization.</param>
    /// <param name="project">The Azure DevOps project.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging.</param>
    /// <returns>A <see><cref>Response</cref></see> containing task group information.</returns>
    public static async Task<Response<dynamic>> GetTaskGroups(DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new DistributedTaskService().GetTaskGroups(organization, project);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}