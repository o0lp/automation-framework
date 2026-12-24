using Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Library;

/// <summary>
/// Provides APIs for retrieving group entitlement members from Azure DevOps.
/// </summary>
public class GroupEntitlementsLibrary
{
    /// <summary>
    /// Retrieves all members of a specified group entitlement.
    /// </summary>
    /// <param name="groupId">The unique identifier of the group entitlement.</param>
    /// <param name="maxResults">The maximum number of results to return.</param>
    /// <param name="pagingToken">A token for paging through large result sets.</param>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the group members response.
    /// </returns>
    public static async Task<Response<dynamic>> GetGroupEntitlementsMembers(
        string groupId,
        int maxResults,
        string pagingToken,
        DevOpsOrganization organization = DevOpsOrganization.Default,
        bool displayUrlLogging = false)
    {
        // Calls the GroupEntitlementsService to get all members of the specified group entitlement.
        var request = new GroupEntitlementsService().GetGroupEntitlementsMembers(organization, groupId, maxResults, pagingToken);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}