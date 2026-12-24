using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;

namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Service;

/// <summary>
/// Provides service methods for UI Performance operations (version 1).
/// </summary>
public class UiPerformanceService
{
    /// <summary>
    /// Gets UI Performance by key.
    /// </summary>
    /// <param name="key">The unique key identifying the UI Performance record.</param>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving the UI Performance.</returns>
    public ServiceRequest GetUiPerformanceByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/uiPerformance/{key}",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Deletes UI Performance by key.
    /// </summary>
    /// <param name="key">The unique key identifying the UI Performance record to delete.</param>
    /// <returns>A <see cref="ServiceRequest"/> for deleting the UI Performance.</returns>
    public ServiceRequest DeleteUiPerformanceByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/uiPerformance/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Gets all UI Performances for a given repository name.
    /// </summary>
    /// <param name="repositoryName">The name of the repository to filter UI Performance records.</param>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving UI Performance records.</returns>
    public ServiceRequest GetUiPerformances(string repositoryName)
    {
        var queryParams = repositoryName.IsNullOrEmpty()
            ? null
            : new Dictionary<string, string> { { "RepositoryName", repositoryName } };

        return new ServiceRequest
        {
            Route = "/api/v1/uiPerformance",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Inserts a new UI Performance.
    /// </summary>
    /// <param name="data">The data object representing the UI Performance to insert.</param>
    /// <returns>A <see cref="ServiceRequest"/> for inserting the UI Performance.</returns>
    public ServiceRequest InsertUiPerformance(object data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/uiPerformance",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Updates an existing UI Performance by key.
    /// </summary>
    /// <param name="data">The data object representing the updated UI Performance.</param>
    /// <param name="key">The unique key identifying the UI Performance record to update.</param>
    /// <returns>A <see cref="ServiceRequest"/> for updating the UI Performance.</returns>
    public ServiceRequest UpdateUiPerformance(object data, int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/uiPerformance/{key}",
            Method = Method.Put,
            DataObject = data
        };
    }

    /// <summary>
    /// Searches for UI Performances using the provided search request.
    /// </summary>
    /// <param name="searchRequest">The search request containing filter criteria.</param>
    /// <returns>A <see cref="ServiceRequest"/> for searching UI Performance records.</returns>
    public ServiceRequest SearchUiPerformance(UiPerformanceSearchRequest searchRequest)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RepositoryName", searchRequest.RepositoryName},
            { "Environment", searchRequest.Environment},
            { "Url", searchRequest.Url}
        };
        return new ServiceRequest
        {
            Route = "/api/v1/uiPerformance/search",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Gets distinct repository names for UI Performance.
    /// </summary>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving distinct repository names.</returns>
    public ServiceRequest GetUiPerformanceDistinctRepositoryNames()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/uiPerformance/distinctRepositoryNames",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Gets a snapshot of UI Performances.
    /// </summary>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving a snapshot of UI Performance records.</returns>
    public ServiceRequest GetUiPerformanceSnapshot()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/uiPerformance/snapshot",
            Method = Method.Get
        };
    }
}