using Upmc.Automation.Api.AzureDevops.Areas.Graph.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Library;

/// <summary>
/// Provides static methods for interacting with Azure DevOps Graph API, including users and groups management.
/// </summary>
public class GraphLibrary
{
    /// <summary>
    /// Gets all users at the organization level.
    /// </summary>
    /// <param name="continuationToken">A token for paginating results.</param>
    /// <param name="scopeDescriptor">The scope descriptor to filter users.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetUsers(string continuationToken, string scopeDescriptor, DevOpsOrganization organization = DevOpsOrganization.Default, bool displayUrlLogging = false)
    {
        var request = new GraphService().GetUsers(organization, continuationToken, scopeDescriptor);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets descriptor IDs by storage key at the organization level.
    /// </summary>
    /// <param name="storageKey">The storage key to look up descriptors.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetDescriptorsByStorageKey(string storageKey, DevOpsOrganization organization = DevOpsOrganization.Default, bool displayUrlLogging = false)
    {
        var request = new GraphService().GetDescriptorsByStorageKey(organization, storageKey);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all groups by scope descriptor at the organization level.
    /// </summary>
    /// <param name="continuationToken">A token for paginating results.</param>
    /// <param name="scopeDescriptor">The scope descriptor to filter groups.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetGroups(string continuationToken, string scopeDescriptor, DevOpsOrganization organization = DevOpsOrganization.Default, bool displayUrlLogging = false)
    {
        var request = new GraphService().GetGroups(organization, continuationToken, scopeDescriptor);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}