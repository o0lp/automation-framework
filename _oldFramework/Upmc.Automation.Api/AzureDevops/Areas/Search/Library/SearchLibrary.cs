using Upmc.Automation.Api.AzureDevops.Areas.Search.Models;
using Upmc.Automation.Api.AzureDevops.Areas.Search.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Library;

/// <summary>
/// Provides methods for performing search operations in Azure DevOps.
/// </summary>
public class SearchLibrary
{
    /// <summary>
    /// Executes a search request using the specified search model, organization, and project.
    /// </summary>
    /// <param name="data">The search model containing search parameters and filters.</param>
    /// <param name="organization">The Azure DevOps organization to search in. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to search in. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Whether to display URL logging during the search operation.</param>
    /// <returns>A <see><cref>Response</cref></see> object containing the search results.</returns>
    public static async Task<Response<dynamic>> Search(
        SearchModel data,
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        var request = new SearchService().Search(organization, project, data);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}