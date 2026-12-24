using Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Library;

/// <summary>
/// Provides static methods for executing SBTH Documentation service operations and retrieving results.
/// </summary>
public static class SbthDocumentationLibrary
{
    /// <summary>
    /// Executes the service operation to retrieve a SBTH documentation record by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key of the SBTH documentation record.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the retrieval operation.
    /// </returns>
    public static async Task<ReportingResponse> GetSbthDocumentationByKeyTest(int key, bool suppressLogging = true)
    {
        return await new SbthDocumentationService()
            .GetSbthDocumentationByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to retrieve all SBTH documentation records asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the retrieval operation.
    /// </returns>
    public static async Task<ReportingResponse> GetSbthDocumentationsTest(bool suppressLogging = true)
    {
        return await new SbthDocumentationService()
            .GetSbthDocumentations()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to insert a new SBTH documentation record asynchronously.
    /// </summary>
    /// <param name="sbthDocumentationInsert">The data for the SBTH documentation to insert.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the insertion operation.
    /// </returns>
    public static async Task<ReportingResponse> InsertSbthDocumentationTest(
        SbthDocumentationInsert sbthDocumentationInsert, bool suppressLogging = true)
    {
        return await new SbthDocumentationService()
            .InsertSbthDocumentation(sbthDocumentationInsert)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to delete a SBTH documentation record by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The unique identifier key of the SBTH documentation record to delete.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the deletion operation.
    /// </returns>
    public static async Task<ReportingResponse> DeleteSbthDocumentationByKeyTest(int key, bool suppressLogging = true)
    {
        return await new SbthDocumentationService()
            .DeleteSbthDocumentationByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to update an existing SBTH documentation record by a specific key asynchronously.
    /// </summary>
    /// <param name="sbthDocumentation">The updated SBTH documentation data.</param>
    /// <param name="key">The unique identifier key of the SBTH documentation record to update.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the update operation.
    /// </returns>
    public static async Task<ReportingResponse> UpdateSbthDocumentationTest(SbthDocumentationUpdate sbthDocumentation, int key, bool suppressLogging = true)
    {
        return await new SbthDocumentationService()
            .UpdateSbthDocumentation(sbthDocumentation, key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to search SBTH documentation records using the specified search criteria asynchronously.
    /// </summary>
    /// <param name="searchRequest">The search request containing filter criteria for SBTH documentation.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the search operation.
    /// </returns>
    public static async Task<ReportingResponse> SearchSbthDocumentationsTest(SbthDocumentationSearchRequest searchRequest, bool suppressLogging = true)
    {
        return await new SbthDocumentationService()
            .SearchSbthDocumentation(searchRequest)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to retrieve a list of distinct repository names from SBTH documentation records asynchronously.
    /// </summary>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the distinct repository names query.
    /// </returns>
    public static async Task<ReportingResponse> GetSbthDocumentationDistinctRepositoryNamesTest(bool suppressLogging = true)
    {
        return await new SbthDocumentationService()
            .GetSbthDocumentationDistinctRepositoryNames()
            .RunService(suppressLogging);
    }
}