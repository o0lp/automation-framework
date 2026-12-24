using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Library;

/// <summary>
/// Provides static methods for executing LaunchDarkly Documentation service operations and retrieving results.
/// </summary>
public static class LaunchDarklyDocumentationLibrary
{
    /// <summary>
    /// Executes the service operation to retrieve a LaunchDarkly documentation entry by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key of the documentation entry.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    public static async Task<ReportingResponse> GetLaunchDarklyDocumentationByKeyTest(int key, bool suppressLogging = true)
    {
        return await new LaunchDarklyDocumentationService()
            .GetLaunchDarklyDocumentationByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to retrieve all LaunchDarkly documentation entries asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    public static async Task<ReportingResponse> GetLaunchDarklyDocumentationsTest(bool suppressLogging = true)
    {
        return await new LaunchDarklyDocumentationService()
            .GetLaunchDarklyDocumentations()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to insert a new LaunchDarkly documentation entry asynchronously.
    /// </summary>
    /// <param name="ldDocumentationInsertInternal">The documentation data to insert.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    public static async Task<ReportingResponse> InsertLaunchDarklyDocumentationTest(
        LaunchDarklyDocumentationInsert ldDocumentationInsertInternal, bool suppressLogging = true)
    {
        return await new LaunchDarklyDocumentationService()
            .InsertLaunchDarklyDocumentation(ldDocumentationInsertInternal)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to delete a LaunchDarkly documentation entry by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key of the documentation entry to delete.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    public static async Task<ReportingResponse> DeleteLaunchDarklyDocumentationByKeyTest(int key, bool suppressLogging = true)
    {
        return await new LaunchDarklyDocumentationService()
            .DeleteLaunchDarklyDocumentationByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to update an existing LaunchDarkly documentation entry asynchronously.
    /// </summary>
    /// <param name="ldDocumentation">The updated documentation data.</param>
    /// <param name="key">The unique identifier key of the documentation entry to update.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    public static async Task<ReportingResponse> UpdateLaunchDarklyDocumentationTest(LaunchDarklyDocumentationUpdate ldDocumentation, int key, bool suppressLogging = true)
    {
        return await new LaunchDarklyDocumentationService()
            .UpdateLaunchDarklyDocumentation(ldDocumentation, key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to search LaunchDarkly documentation entries by specified criteria asynchronously.
    /// </summary>
    /// <param name="searchRequest">The search filter criteria.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    public static async Task<ReportingResponse> SearchLaunchDarklyDocumentationsTest(LaunchDarklyDocumentationSearchRequest searchRequest, bool suppressLogging = true)
    {
        return await new LaunchDarklyDocumentationService()
            .SearchLaunchDarklyDocumentation(searchRequest)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to retrieve a distinct list of repository names from LaunchDarkly documentation asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    public static async Task<ReportingResponse> GetLaunchDarklyDocumentationDistinctRepositoryNamesTest(bool suppressLogging = true)
    {
        return await new LaunchDarklyDocumentationService()
            .GetLaunchDarklyDocumentationDistinctRepositoryNames()
            .RunService(suppressLogging);
    }
}