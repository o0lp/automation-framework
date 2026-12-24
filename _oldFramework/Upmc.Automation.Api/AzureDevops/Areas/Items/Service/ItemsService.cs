namespace Upmc.Automation.Api.AzureDevops.Areas.Items.Service;

/// <summary>
/// Provides APIs for retrieving items from Azure DevOps Git repositories.
/// </summary>
public class ItemsService
{
    /// <summary>
    /// Retrieves root-level items from a specified Azure DevOps Git repository and branch.
    /// </summary>
    /// <param name="devOpsOrg">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="devOpsProject">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="repositoryId">The unique identifier of the Git repository.</param>
    /// <param name="scopePath">The path within the repository to scope the query.</param>
    /// <param name="branch">The branch name to retrieve items from.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> containing the request details for retrieving root-level items.
    /// </returns>
    public ServiceRequest GetRootLevelItems(
        DevOpsOrganization devOpsOrg,
        DevOpsProject devOpsProject,
        string repositoryId,
        string scopePath,
        string branch)
    {
        // Resolve organization and project names, using defaults if necessary.
        var organization = devOpsOrg == DevOpsOrganization.Default ? AzureDevOpsSettings.DEV_OPS_ORGANIZATION : devOpsOrg.Description();
        var project = devOpsProject == DevOpsProject.Default ? AzureDevOpsSettings.DEV_OPS_PROJECT : devOpsProject.Description();

        // Build query parameters for the Azure DevOps REST API.
        var queryParams = new Dictionary<string, string>
        {
            { "scopePath", scopePath },
            { "recursionLevel", VersionControlRecursionType.OneLevel.ToString() },
            { "includeContentMetadata", "true" },
            { "versionDescriptor.version", branch },
            { "versionDescriptor.versionType", GitVersionType.Branch.ToString() },
            { "$format", "json" },
            { "api-version", "7.1" }
        };

        // Construct and return the service request for retrieving items.
        return new ServiceRequest
        {
            BaseUrl = $"https://dev.azure.com/{organization}/{project}/",
            Route = $"_apis/git/repositories/{repositoryId}/items",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}