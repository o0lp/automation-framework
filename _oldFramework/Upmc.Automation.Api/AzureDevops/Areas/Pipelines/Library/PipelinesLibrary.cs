using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Service;

namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Library;

/// <summary>
/// Provides APIs for interacting with Azure DevOps pipeline environments and builds.
/// </summary>
public class PipelinesLibrary
{
    /// <summary>
    /// Retrieves all environments for the specified organization and project.
    /// </summary>
    /// <param name="top">The maximum number of environments to return.</param>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the environments response.
    /// </returns>
    public static async Task<Response<dynamic>> GetAllEnvironments(
        int top,
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PipelinesService to get all environments for the specified organization and project.
        var request = new PipelinesService().GetAllEnvironments(organization, project, top);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Retrieves environments by name for the specified organization and project.
    /// </summary>
    /// <param name="name">The name of the environment to search for.</param>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the environments response.
    /// </returns>
    public static async Task<Response<dynamic>> GetEnvironmentsByName(
        string name,
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PipelinesService to get environments by name for the specified organization and project.
        var request = new PipelinesService().GetEnvironmentsByName(organization, project, name);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Retrieves an environment by its environment ID for the specified organization and project.
    /// </summary>
    /// <param name="environmentId">The unique identifier of the environment.</param>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the environment response.
    /// </returns>
    public static async Task<Response<dynamic>> GetEnvironmentByEnvironmentId(
        int environmentId,
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PipelinesService to get an environment by its ID for the specified organization and project.
        var request = new PipelinesService().GetEnvironmentByEnvironmentId(organization, project, environmentId);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }

    /// <summary>
    /// Retrieves all builds for the specified organization and project.
    /// </summary>
    /// <param name="organization">The Azure DevOps organization to target. Defaults to <see cref="DevOpsOrganization.Default"/>.</param>
    /// <param name="project">The Azure DevOps project to target. Defaults to <see cref="DevOpsProject.Default"/>.</param>
    /// <param name="displayUrlLogging">Indicates whether to log the display URL for the request.</param>
    /// <returns>
    /// A <see cref="Task{Response}"/> representing the asynchronous operation, containing the builds response.
    /// </returns>
    public static async Task<Response<dynamic>> GetBuilds(
        DevOpsOrganization organization = DevOpsOrganization.Default,
        DevOpsProject project = DevOpsProject.Default,
        bool displayUrlLogging = false)
    {
        // Calls the PipelinesService to get all builds for the specified organization and project.
        var request = new PipelinesService().GetBuilds(organization, project);
        return await request.RunService(organization, displayUrlLogging: displayUrlLogging);
    }
}