using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Service;
using Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Library;

/// <summary>
/// Provides static methods for running NSB Pretest Documentation service tests.
/// </summary>
public static class NsbPretestDocumentationLibrary
{
    /// <summary>
    /// Retrieves NSB pretest documentation by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The identifier key for the NSB pretest documentation.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetNsbPretestDocumentationByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the NsbPretestDocumentationService with the provided key
        return await new NsbPretestDocumentationService()
            .GetNsbPretestDocumentationByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves NSB pretest documentations by repository name asynchronously.
    /// </summary>
    /// <param name="repositoryName">The name of the repository containing the documentation.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetNsbPretestDocumentations(string repositoryName, bool suppressLogging = true)
    {
        // Calls the API runner to execute the NsbPretestDocumentationService using the provided repository name
        return await new NsbPretestDocumentationService()
            .GetNsbPretestDocumentations(repositoryName)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Inserts a new NSB pretest documentation entry asynchronously.
    /// </summary>
    /// <param name="nsbPretestDocumentationInsertModel">The model containing the details of the documentation to be inserted.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> InsertNsbPretestDocumentation(NsbPretestDocumentationInsert nsbPretestDocumentationInsertModel, bool suppressLogging = true)
    {
        // Calls the API runner to execute the NsbPretestDocumentationService for inserting documentation
        return await new NsbPretestDocumentationService()
            .InsertNsbPretestDocumentation(nsbPretestDocumentationInsertModel)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Deletes NSB pretest documentation based on a specific key asynchronously.
    /// </summary>
    /// <param name="key">The identifier key for the documentation to be deleted.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> DeleteNsbPretestDocumentationByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the deletion of NSB pretest documentation using the provided key
        return await new NsbPretestDocumentationService()
            .DeleteNsbPretestDocumentationByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Updates an NSB pretest documentation entry asynchronously.
    /// </summary>
    /// <param name="nsbPretestDocumentation">The model containing updated details for the documentation.</param>
    /// <param name="key">The identifier key for the documentation being updated.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> UpdateNsbPretestDocumentation(NsbPretestDocumentationUpdate nsbPretestDocumentation, int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the update operation on the specified documentation
        return await new NsbPretestDocumentationService()
            .UpdateNsbPretestDocumentation(nsbPretestDocumentation, key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Searches for NSB pretest documentations based on criteria asynchronously.
    /// </summary>
    /// <param name="searchRequest">The search request model containing criteria for filtering documentation.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> SearchNsbPretestDocumentations(NsbPretestDocumentationSearchRequest searchRequest, bool suppressLogging = true)
    {
        // Calls the API runner to execute the NsbPretestDocumentationService for searching documentation entries
        return await new NsbPretestDocumentationService()
            .SearchNsbPretestDocumentation(searchRequest)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves distinct repository names from NSB pretest documentation entries asynchronously.
    /// </summary>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetNsbPretestDocumentationDistinctRepositoryNames(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve distinct repository names associated with NSB pretest documentation
        return await new NsbPretestDocumentationService()
            .GetNsbPretestDocumentationDistinctRepositoryNames()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves a snapshot of NSB pretest documentation asynchronously.
    /// </summary>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetNsbPretestDocumentationSnapshot(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve a snapshot of NSB pretest documentation
        return await new NsbPretestDocumentationService()
            .GetNsbPretestDocumentationSnapshot()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Runs a test to refresh NSB Pretest documentation data asynchronously.
    /// </summary>
    /// <param name="data">The <see cref="DocumentationSync"/> object containing documentation sync information.</param>
    /// <param name="runAllUrls">If set to <c>true</c>, runs refresh for all URLs. Default is <c>false</c>.</param>
    /// <param name="deleteData">If set to <c>true</c>, deletes existing data before refresh. Default is <c>false</c>.</param>
    /// <param name="suppressLogging">Will suppress console logging.</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a <see cref="ReportingResponse"/> object containing the result of the refresh operation.
    /// </returns>
    public static async Task<ReportingResponse> RunNsbPretestDocumentationRefreshData(DocumentationSync data, bool runAllUrls = false, bool deleteData = false, bool suppressLogging = true)
    {
        return await new NsbPretestDocumentationService()
            .RunNsbPretestDocumentationRefreshData(data, runAllUrls, deleteData)
            .RunService(suppressLogging);
    }
}