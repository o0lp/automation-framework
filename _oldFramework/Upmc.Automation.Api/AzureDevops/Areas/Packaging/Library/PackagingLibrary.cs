using Upmc.Automation.Api.AzureDevops.Areas.Packaging.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Library;

/// <summary>
/// Provides APIs for interacting with Azure DevOps artifact packaging feeds and packages.
/// </summary>
public class PackagingLibrary
{
    /// <summary>
    /// Retrieves all artifact packaging feeds at the organization level.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the feeds response.
    /// </returns>
    public static async Task<Response<dynamic>> GetFeedsOrganization(
        DevOpsOrganization organization = DevOpsOrganization.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PackagingService to get all feeds at the organization level.
        var request = new PackagingService().GetFeedsOrganization(organization);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Retrieves all artifact packaging feeds for the specified project.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the feeds response.
    /// </returns>
    public static async Task<Response<dynamic>> GetFeedsProject(
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PackagingService to get all feeds for the specified project.
        var request = new PackagingService().GetFeedsProject(organization, project);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Retrieves all artifact packages by feed ID at the organization level.
    /// </summary>
    /// <param name="feedId">The unique identifier of the feed.</param>
    /// <param name="top">The maximum number of packages to return.</param>
    /// <param name="directUpstreamId">The direct upstream ID for filtering packages.</param>
    /// <param name="isListed">Indicates whether to include only listed packages.</param>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the packages response.
    /// </returns>
    public static async Task<Response<dynamic>> GetFeedPackagesByFeedIdOrganization(
        string feedId,
        int top,
        Guid directUpstreamId,
        bool isListed,
        DevOpsOrganization organization = DevOpsOrganization.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PackagingService to get all packages by feed ID at the organization level.
        var request = new PackagingService().GetFeedPackagesByFeedIdOrganization(organization, feedId, top, directUpstreamId, isListed);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Retrieves all artifact packages by feed ID for the specified project.
    /// </summary>
    /// <param name="feedId">The unique identifier of the feed.</param>
    /// <param name="top">The maximum number of packages to return.</param>
    /// <param name="directUpstreamId">The direct upstream ID for filtering packages.</param>
    /// <param name="isListed">Indicates whether to include only listed packages.</param>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the packages response.
    /// </returns>
    public static async Task<Response<dynamic>> GetFeedPackagesByFeedIdProject(
        string feedId,
        int top,
        Guid directUpstreamId,
        bool isListed,
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PackagingService to get all packages by feed ID for the specified project.
        var request = new PackagingService().GetFeedPackagesByFeedIdProject(organization, project, feedId, top, directUpstreamId, isListed);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}