using Upmc.Automation.Api.AzureDevops.Areas.Build.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Library;

/// <summary>
/// Provides methods for interacting with Azure DevOps build information and related work items.
/// </summary>
public class BuildLibrary
{
    /// <summary>
    /// Gets build information by build definition ID.
    /// </summary>
    /// <param name="definitionId">The build definition ID.</param>
    /// <param name="organization">The Azure DevOps organization.</param>
    /// <param name="project">The Azure DevOps project.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging.</param>
    /// <returns>A <see><cref>Response</cref></see> containing build information.</returns>
    public static async Task<Response<dynamic>> GetBuildInformationByDefinitionId(int definitionId, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new BuildService().GetBuildInformationByDefinitionId(organization, project, definitionId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets build information by build ID.
    /// </summary>
    /// <param name="buildId">The build ID.</param>
    /// <param name="organization">The Azure DevOps organization.</param>
    /// <param name="project">The Azure DevOps project.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging.</param>
    /// <returns>A <see><cref>Response</cref></see> containing build information.</returns>
    public static async Task<Response<dynamic>> GetBuildByBuildId(int buildId, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new BuildService().GetBuildByBuildId(organization, project, buildId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets committed work items associated with a build by build ID.
    /// </summary>
    /// <param name="buildId">The build ID.</param>
    /// <param name="organization">The Azure DevOps organization.</param>
    /// <param name="project">The Azure DevOps project.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging.</param>
    /// <returns>A <see><cref>Response</cref></see> containing committed work items.</returns>
    public static async Task<Response<dynamic>> GetCommittedWorkItemsByBuildId(int buildId, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new BuildService().GetCommittedWorkItemsByBuildId(organization, project, buildId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}