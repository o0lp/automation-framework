using Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Library;

/// <summary>
/// Provides static methods for executing Fully Qualified Test service operations and retrieving results.
/// </summary>
public static class FullyQualifiedTestLibrary
{
    /// <summary>
    /// Executes the service operation to retrieve a fully qualified test by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key for the fully qualified test.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the test data.
    /// </returns>
    public static async Task<ReportingResponse> GetFullyQualifiedTestByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the FullyQualifiedTestService with the provided key
        return await new FullyQualifiedTestService()
            .GetFullyQualifiedTestByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to retrieve fully qualified tests by repository name asynchronously.
    /// </summary>
    /// <param name="repositoryName">The name of the repository containing the tests.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the test data.
    /// </returns>
    public static async Task<ReportingResponse> GetFullyQualifiedTests(string repositoryName, bool suppressLogging = true)
    {
        // Calls the API runner to execute the FullyQualifiedTestService using the provided repository name
        return await new FullyQualifiedTestService()
            .GetFullyQualifiedTests(repositoryName)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to insert a new fully qualified test asynchronously.
    /// </summary>
    /// <param name="data">The model containing details of the fully qualified test to be inserted.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the insert operation.
    /// </returns>
    public static async Task<ReportingResponse> InsertFullyQualifiedTest(FullyQualifiedTestInsert data, bool suppressLogging = true)
    {
        // Calls the API runner to execute the FullyQualifiedTestService for inserting a new test
        return await new FullyQualifiedTestService()
            .InsertFullyQualifiedTest(data)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to delete a fully qualified test by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key for the test to be deleted.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the delete operation.
    /// </returns>
    public static async Task<ReportingResponse> DeleteFullyQualifiedTestByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the FullyQualifiedTestService and delete the specified test
        return await new FullyQualifiedTestService()
            .DeleteFullyQualifiedTestByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to update an existing fully qualified test asynchronously.
    /// </summary>
    /// <param name="data">The model containing updated details for the fully qualified test.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the update operation.
    /// </returns>
    public static async Task<ReportingResponse> UpdateFullyQualifiedTest(FullyQualifiedTestModel data, bool suppressLogging = true)
    {
        // Calls the API runner to execute the FullyQualifiedTestService for updating a test entry
        return await new FullyQualifiedTestService()
            .UpdateFullyQualifiedTest(data)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to search for fully qualified tests based on criteria asynchronously.
    /// </summary>
    /// <param name="data">The search request model containing criteria for filtering tests.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the search results.
    /// </returns>
    public static async Task<ReportingResponse> SearchFullyQualifiedTests(FullyQualifiedTestSearchRequest data, bool suppressLogging = true)
    {
        // Calls the API runner to execute the FullyQualifiedTestService for searching tests based on criteria
        return await new FullyQualifiedTestService()
            .SearchFullyQualifiedTest(data)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to retrieve distinct repository names from fully qualified tests asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the distinct repository names.
    /// </returns>
    public static async Task<ReportingResponse> GetFullyQualifiedTestDistinctRepositoryNames(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve distinct repository names associated with fully qualified tests
        return await new FullyQualifiedTestService()
            .GetFullyQualifiedTestDistinctRepositoryNames()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to retrieve a snapshot of fully qualified tests asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the snapshot data.
    /// </returns>
    public static async Task<ReportingResponse> GetFullyQualifiedTestSnapshot(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve a snapshot of fully qualified tests
        return await new FullyQualifiedTestService()
            .GetFullyQualifiedTestSnapshot()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to synchronize fully qualified test data by triggering a refresh operation asynchronously.
    /// </summary>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the synchronization operation.
    /// </returns>
    public static async Task<ReportingResponse> SyncFullyQualifiedTest(bool suppressLogging = true)
    {
        return await new FullyQualifiedTestService()
            .SyncFullyQualifiedTest()
            .RunService(suppressLogging);
    }
}