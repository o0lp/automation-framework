using Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Library;

/// <summary>
/// Provides static methods for interacting with Azure DevOps Release Pipelines API.
/// </summary>
public class ReleaseLibrary
{
    /// <summary>
    /// Gets release pipeline IDs by release definition ID and environment definition ID.
    /// </summary>
    /// <param name="releaseDefinitionId">The ID of the release definition.</param>
    /// <param name="definitionEnvironmentId">The ID of the environment definition within the release pipeline.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetReleaseIds(int releaseDefinitionId, int definitionEnvironmentId, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new ReleaseService().GetReleasesByDefinition(organization, project, releaseDefinitionId, definitionEnvironmentId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets the deployment artifact alias for a release pipeline by release definition ID and environment definition ID.
    /// </summary>
    /// <param name="releaseDefinitionId">The ID of the release definition.</param>
    /// <param name="environmentDefinitionId">The ID of the environment definition within the release pipeline.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetDeploymentArtifactAlias(int releaseDefinitionId, int environmentDefinitionId, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new ReleaseService().GetDeploymentArtifactAlias(organization, project, releaseDefinitionId, environmentDefinitionId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all release pipeline definitions for the specified organization and project.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetReleaseDefinitions(DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new ReleaseService().GetReleaseDefinitions(organization, project);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets all committed work items by artifact for the specified releases.
    /// </summary>
    /// <param name="currentReleaseId">The ID of the current release.</param>
    /// <param name="previousReleaseId">The ID of the previous release.</param>
    /// <param name="artifactAlias">The alias of the deployment artifact.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetCommittedWorkItemsByArtifact(int currentReleaseId, int previousReleaseId, string artifactAlias, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new ReleaseService().GetCommittedWorkItemsByArtifact(organization, project, currentReleaseId, previousReleaseId, artifactAlias);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Gets releases for the specified current and previous release IDs.
    /// </summary>
    /// <param name="currentReleaseId">The ID of the current release.</param>
    /// <param name="previousReleaseId">The ID of the previous release.</param>
    /// <param name="organization">The Azure DevOps organization. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to display URL logging.</param>
    /// <returns>A <see cref="Task{Response}"/> containing the API response.</returns>
    public static async Task<Response<dynamic>> GetReleases(int currentReleaseId, int previousReleaseId, DevOpsOrganization organization = DevOpsOrganization.Default, DevOpsProject project = DevOpsProject.Default, bool displayUrlLogging = false)
    {
        var request = new ReleaseService().GetReleases(organization, project, currentReleaseId, previousReleaseId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}