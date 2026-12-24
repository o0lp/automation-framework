using Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Library;

/// <summary>
/// Provides static methods for executing Committed Work Items service tests and retrieving results.
/// </summary>
public static class CommittedWorkItemsLibrary
{
    /// <summary>
    /// Executes the service test to retrieve committed work items by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key for the committed work items.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the committed work items data.
    /// </returns>
    public static async Task<ReportingResponse> GetCommittedWorkItemsByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the CommittedWorkItemsService with the provided key
        return await new CommittedWorkItemsService()
            .GetCommittedWorkItemsByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service test to retrieve all committed work items asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing all committed work items data.
    /// </returns>
    public static async Task<ReportingResponse> GetCommittedWorkItems(bool suppressLogging = true)
    {
        // Calls the API runner to execute the CommittedWorkItemsService without parameters
        return await new CommittedWorkItemsService()
            .GetCommittedWorkItems()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service test to delete committed work items by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key for the committed work items to be deleted.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> indicating the result of the deletion.
    /// </returns>
    public static async Task<ReportingResponse> DeleteCommittedWorkItemsByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the deletion of committed work items using the provided key
        return await new CommittedWorkItemsService()
            .DeleteCommittedWorkItemsByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service test to retrieve distinct artifact aliases from committed work items asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the distinct artifact aliases.
    /// </returns>
    public static async Task<ReportingResponse> GetCommittedWorkItemsDistinctArtifactAlias(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve distinct artifact aliases from committed work items
        return await new CommittedWorkItemsService()
            .GetCommittedWorkItemsDistinctArtifactAlias()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service test to retrieve work items related to a specific build asynchronously.
    /// </summary>
    /// <param name="buildId">The unique identifier for the build.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the work items for the specified build.
    /// </returns>
    public static async Task<ReportingResponse> GetWorkItemsFromBuild(int buildId, bool suppressLogging = true)
    {
        // Calls the API runner to retrieve work items associated with the provided build ID
        return await new CommittedWorkItemsService()
            .GetWorkItemsFromBuild(buildId)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service test to retrieve work items from a release asynchronously.
    /// </summary>
    /// <param name="releaseDefinitionId">The unique identifier for the release definition.</param>
    /// <param name="environmentDefinitionId">The unique identifier for the environment definition within the release.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the work items for the specified release and environment.
    /// </returns>
    public static async Task<ReportingResponse> GetWorkItemsFromRelease(int releaseDefinitionId, int environmentDefinitionId, bool suppressLogging = true)
    {
        // Calls the API runner to retrieve work items from the specified release and environment definition IDs
        return await new CommittedWorkItemsService()
            .GetWorkItemsFromRelease(releaseDefinitionId, environmentDefinitionId)
            .RunService(suppressLogging);
    }
}