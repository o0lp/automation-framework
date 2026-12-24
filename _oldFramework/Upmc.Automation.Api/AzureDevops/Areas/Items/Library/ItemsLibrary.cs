using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Upmc.Automation.Api.AzureDevops.Areas.Git.Service;
using Upmc.Automation.Api.AzureDevops.Areas.Items.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Items.Library;

/// <summary>
/// Provides APIs for retrieving items from Azure DevOps Git repositories.
/// </summary>
public class ItemsLibrary
{
    /// <summary>
    /// Retrieves all items from the specified scope in a repository. If no scope is provided, items are retrieved from the root level.
    /// If no branch is specified, the repository's default branch is used.
    /// </summary>
    /// <param name="repositoryId">The unique identifier of the Git repository.</param>
    /// <param name="scopePath">The path within the repository to scope the query. Defaults to root ("/").</param>
    /// <param name="branch">The branch name to retrieve items from. If empty, the default branch is used.</param>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the items response.
    /// </returns>
    /// <exception cref="Exception">
    /// Thrown when repository metadata cannot be retrieved or the default branch is not found or invalid.
    /// </exception>
    public static async Task<Response<dynamic>> GetRepoItemsAsync(
        string repositoryId,
        string scopePath = "/",
        string branch = "",
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Create an instance of ItemsService to build the request.
        var itemsService = new ItemsService();

        // If branch is not specified, retrieve the default branch from repository metadata.
        if (string.IsNullOrWhiteSpace(branch))
        {
            var getDefaultBranchService = new GitService().GetDefaultBranch(organization, project, repositoryId);
            var response = await getDefaultBranchService.RunService(organization, displayUrlLogging: displayUrlLogging);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Failed to retrieve repository metadata.");
            }

            // Parse the repository metadata to extract the default branch reference.
            var repoMetadata = JsonConvert.DeserializeObject<JObject>(response.Content);
            var defaultBranchRef = repoMetadata["defaultBranch"]?.ToString(); // e.g., "refs/heads/develop"

            if (string.IsNullOrWhiteSpace(defaultBranchRef) || !defaultBranchRef.StartsWith("refs/heads/"))
            {
                throw new Exception("Default branch not found or invalid format.");
            }

            // Extract the branch name from the reference.
            branch = defaultBranchRef.Substring("refs/heads/".Length);
        }

        // Build the request for retrieving items from the specified scope and branch.
        var request = itemsService.GetRootLevelItems(organization, project, repositoryId, scopePath, branch);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}