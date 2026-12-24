using Upmc.Automation.Api.AzureDevops.Areas.Wit.Service;
using Upmc.Automation.Api.AzureDevops.Areas.Wit.SharedSteps;

namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Library;

/// <summary>
/// Provides static methods for interacting with Azure DevOps Work Item Tracking (WIT) API.
/// </summary>
public class WitLibrary
{
    /// <summary>
    /// Gets all active bugs for a specific work item by running a WIQL query.
    /// </summary>
    /// <param name="workItem">The ID of the work item to check for active bugs.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> CheckForActiveBugs(int workItem, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new WitService().WorkItemQueryLanguageByQuery(organization, project, WitSharedSteps.VstsActiveBugsJson(workItem));
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all known issues for a specific work item by running a WIQL query.
    /// </summary>
    /// <param name="workItem">The ID of the work item to check for known issues.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> CheckForKnownIssues(int workItem, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new WitService().WorkItemQueryLanguageByQuery(organization, project, WitSharedSteps.VstsCheckForKnownIssueJson(workItem));
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets the details of a work item by its ID.
    /// </summary>
    /// <param name="workItemId">The ID of the work item to retrieve details for.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetWorkItemDetailsByWorkItemId(int workItemId, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new WitService().WorkItemByWorkItemId(organization, project, workItemId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all queries for a project, with optional expansion and depth.
    /// </summary>
    /// <param name="expand">The expand option for queries (e.g., "all", "wiql").</param>
    /// <param name="depth">The depth of query folders to retrieve.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetQueries(string expand, int depth, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new WitService().GetQueries(organization, project, expand, depth);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all classification nodes for a project by structure group and depth.
    /// </summary>
    /// <param name="structureGroup">The structure group (e.g., "areas", "iterations").</param>
    /// <param name="depth">The depth of classification nodes to retrieve.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetClassificationNodesByStructureGroup(string structureGroup, int depth, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new WitService().GetClassificationNodesByStructureGroup(organization, project, structureGroup, depth);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}