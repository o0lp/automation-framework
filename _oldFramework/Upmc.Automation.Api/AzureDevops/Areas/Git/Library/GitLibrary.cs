using Upmc.Automation.Api.AzureDevops.Areas.Git.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Library;

/// <summary>
/// Provides static methods for interacting with Azure DevOps Git repositories, branches, commits, and policies.
/// </summary>
public class GitLibrary
{
    /// <summary>
    /// Gets the repositories at the project level for the specified organization and project.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetRepositories(DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new GitService().GetRepositories(organization, project);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets the top commits for a repository by its ID and version.
    /// </summary>
    /// <param name="repositoryId">The unique identifier of the repository.</param>
    /// <param name="version">The branch or tag name to filter commits.</param>
    /// <param name="top">The maximum number of commits to retrieve.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetRepositoryCommits(string repositoryId, string version, int top, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new GitService().GetRepositoryCommits(organization, project, repositoryId, version, top);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}