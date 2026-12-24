using Upmc.Automation.Api.Reporting.Areas.Urls.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.Urls.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.Urls.V1.Library;

/// <summary>
/// Provides static methods for interacting with the Urls API (version 1).
/// Supports retrieval, insertion, update, deletion, and search operations for URL entities.
/// </summary>
public static class UrlsLibrary
{
    /// <summary>
    /// Retrieves all URL entities from the Urls API asynchronously.
    /// </summary>
    /// <param name="suppressLogging">
    /// If <c>true</c>, suppresses logging output during the operation. Default is <c>true</c>.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation. The result contains a <see cref="ReportingResponse"/>
    /// with the outcome of the retrieval request, including status and data.
    /// </returns>
    public static async Task<ReportingResponse> GetUrls(bool suppressLogging = true)
    {
        return await new UrlsService()
            .GetUrls()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Deletes a URL entity by its unique key using the Urls API asynchronously.
    /// </summary>
    /// <param name="key">
    /// The unique identifier of the URL entity to delete.
    /// </param>
    /// <param name="suppressLogging">
    /// If <c>true</c>, suppresses logging output during the operation. Default is <c>true</c>.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation. The result contains a <see cref="ReportingResponse"/>
    /// with the outcome of the delete request, including status and data.
    /// </returns>
    public static async Task<ReportingResponse> DeleteUrlsByKey(int key, bool suppressLogging = true)
    {
        return await new UrlsService()
            .DeleteUrlsByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Inserts a new team using the UrlsServiceV1.
    /// </summary>
    /// <param name="data">The <see cref="UrlsInsert"/> object containing the team data to insert.</param>
    /// <param name="suppressLogging">
    /// If <c>true</c>, suppresses logging output during the operation. Default is <c>true</c>.
    /// </param>
    /// <returns>
    /// A <see cref="ReportingResponse"/> containing the result of the insert operation.
    /// </returns>
    public static async Task<ReportingResponse> InsertUrls(UrlsInsert data, bool suppressLogging = true)
    {
        return await new UrlsService()
            .InsertUrls(data)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Updates an existing URL entity in the Urls API asynchronously.
    /// </summary>
    /// <param name="data">
    /// The <see cref="UrlsUpdate"/> object containing the updated URL entity data.
    /// </param>
    /// <param name="key">
    /// The unique identifier of the URL entity to update.
    /// </param>
    /// <param name="suppressLogging">
    /// If <c>true</c>, suppresses logging output during the operation. Default is <c>true</c>.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation. The result contains a <see cref="ReportingResponse"/>
    /// with the outcome of the update request, including status and data.
    /// </returns>
    public static async Task<ReportingResponse> UpdateUrls(UrlsUpdate data, int key, bool suppressLogging = true)
    {
        return await new UrlsService()
            .UpdateUrls(data, key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Searches for URL entities in the Urls API using the specified search criteria asynchronously.
    /// </summary>
    /// <param name="searchRequest">
    /// The <see cref="UrlsSearchRequest"/> object containing the search criteria for filtering URL entities.
    /// </param>
    /// <param name="suppressLogging">
    /// If <c>true</c>, suppresses logging output during the operation. Default is <c>true</c>.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation. The result contains a <see cref="ReportingResponse"/>
    /// with the outcome of the search request, including status and data.
    /// </returns>
    public static async Task<ReportingResponse> SearchUrls(UrlsSearchRequest searchRequest, bool suppressLogging = true)
    {
        return await new UrlsService()
            .SearchUrls(searchRequest)
            .RunService(suppressLogging);
    }
}