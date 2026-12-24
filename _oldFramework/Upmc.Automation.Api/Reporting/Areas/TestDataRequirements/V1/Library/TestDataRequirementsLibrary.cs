using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Library;

/// <summary>
/// Provides library methods for Test Data Requirements operations in version 1.
/// </summary>
public static class TestDataRequirementsLibrary
{
    /// <summary>
    /// Retrieves test data requirement by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The identifier key for the test data requirement.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetTestDataRequirementByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the TestDataRequirementsService using the provided key
        return await new TestDataRequirementsService()
            .GetTestDataRequirementByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves test data requirements by repository name asynchronously.
    /// </summary>
    /// <param name="repositoryName">The name of the repository containing the test data requirements.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetTestDataRequirements(string repositoryName, bool suppressLogging = true)
    {
        // Calls the API runner to execute the TestDataRequirementsService using the provided repository name
        return await new TestDataRequirementsService()
            .GetTestDataRequirements(repositoryName)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Inserts a new test data requirement entry asynchronously.
    /// </summary>
    /// <param name="data">The model containing the details of the test data requirement to be inserted.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> InsertTestDataRequirement(TestDataRequirementsInsert data, bool suppressLogging = true)
    {
        // Calls the API runner to execute the TestDataRequirementsService for inserting a test data requirement
        return await new TestDataRequirementsService()
            .InsertTestDataRequirement(data)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Deletes a test data requirement based on a specific key asynchronously.
    /// </summary>
    /// <param name="key">The identifier key for the test data requirement to be deleted.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> DeleteTestDataRequirementByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the deletion of a test data requirement using the provided key
        return await new TestDataRequirementsService()
            .DeleteTestDataRequirementByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Updates a test data requirement asynchronously.
    /// </summary>
    /// <param name="testData">The model containing updated details for the test data requirement.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> UpdateTestDataRequirement(TestDataRequirementsModel testData, bool suppressLogging = true)
    {
        // Calls the API runner to execute the update operation on the specified test data requirement
        return await new TestDataRequirementsService()
            .UpdateTestDataRequirement(testData)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Searches for test data requirements based on criteria asynchronously.
    /// </summary>
    /// <param name="searchRequest">The search request model containing criteria for filtering test data requirements.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> SearchTestDataRequirement(TestDataRequirementsSearchRequest searchRequest, bool suppressLogging = true)
    {
        // Calls the API runner to execute the TestDataRequirementsService for searching test data requirements
        return await new TestDataRequirementsService()
            .SearchTestDataRequirement(searchRequest)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves distinct repository names from test data requirements asynchronously.
    /// </summary>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetTestDataRequirementDistinctRepositoryNames(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve distinct repository names associated with test data requirements
        return await new TestDataRequirementsService()
            .GetTestDataRequirementDistinctRepositoryNames()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves a snapshot of test data requirements asynchronously.
    /// </summary>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetTestDataRequirementSnapshot(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve a snapshot of test data requirements
        return await new TestDataRequirementsService()
            .GetTestDataRequirementSnapshot()
            .RunService(suppressLogging);
    }
}