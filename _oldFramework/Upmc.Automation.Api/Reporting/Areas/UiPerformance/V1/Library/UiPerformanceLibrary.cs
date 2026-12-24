using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Library;

/// <summary>
/// Provides static methods for testing UI Performance service operations.
/// </summary>
public static class UiPerformanceLibrary
{
    /// <summary>
    /// Retrieves UI performance data by a specific key asynchronously.
    /// </summary>
    /// <param name="key">The identifier key for the UI performance entry.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetUiPerformanceByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the UiPerformanceService using the provided key
        return await new UiPerformanceService()
            .GetUiPerformanceByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves UI performance data by repository name asynchronously.
    /// </summary>
    /// <param name="repositoryName">The name of the repository containing the UI performance data.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetUiPerformances(string repositoryName, bool suppressLogging = true)
    {
        // Calls the API runner to execute the UiPerformanceService using the provided repository name
        return await new UiPerformanceService()
            .GetUiPerformances(repositoryName)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Inserts a new UI performance entry asynchronously.
    /// </summary>
    /// <param name="data">The model containing the details of the UI performance entry to be inserted.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> InsertUiPerformance(UiPerformanceInsert data, bool suppressLogging = true)
    {
        // Calls the API runner to execute the UiPerformanceService for inserting a UI performance entry
        return await new UiPerformanceService()
            .InsertUiPerformance(data)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Deletes a UI performance entry based on a specific key asynchronously.
    /// </summary>
    /// <param name="key">The identifier key for the UI performance entry to be deleted.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> DeleteUiPerformanceByKey(int key, bool suppressLogging = true)
    {
        // Calls the API runner to execute the deletion of a UI performance entry using the provided key
        return await new UiPerformanceService()
            .DeleteUiPerformanceByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Updates a UI performance entry asynchronously.
    /// </summary>
    /// <param name="uiPerformanceModel">The model containing updated details for the UI performance entry.</param>
    /// <param name="key">The identifier key for the entry being updated.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> UpdateUiPerformance(UiPerformanceModel uiPerformanceModel, int key, bool suppressLogging = true)
    {
        // Constructs an update model using relevant UI performance properties
        var updateModel = new UiPerformanceUpdate()
        {
            Url = uiPerformanceModel.Url,
            UsedJSHeapSize = uiPerformanceModel.UsedJSHeapSize,
            TotalJSHeapSize = uiPerformanceModel.TotalJSHeapSize,
            JsHeapSizeLimit = uiPerformanceModel.JsHeapSizeLimit,
            UsedJSHeapSize2 = uiPerformanceModel.UsedJSHeapSize2,
            UsedJSHeapSizePercentage = uiPerformanceModel.UsedJSHeapSizePercentage
        };

        // Calls the API runner to execute the update operation using the provided key
        return await new UiPerformanceService()
            .UpdateUiPerformance(updateModel, key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Searches for UI performance entries based on criteria asynchronously.
    /// </summary>
    /// <param name="searchRequest">The search request model containing criteria for filtering UI performance entries.</param>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> SearchUiPerformances(UiPerformanceSearchRequest searchRequest, bool suppressLogging = true)
    {
        // Calls the API runner to execute the UiPerformanceService for searching UI performance entries
        return await new UiPerformanceService()
            .SearchUiPerformance(searchRequest)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves distinct repository names from UI performance entries asynchronously.
    /// </summary>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetUiPerformanceDistinctRepositoryNames(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve distinct repository names associated with UI performance data
        return await new UiPerformanceService()
            .GetUiPerformanceDistinctRepositoryNames()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves a snapshot of UI performance data asynchronously.
    /// </summary>
    /// <param name="suppressLogging">Will suppress console logging</param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetUiPerformanceSnapshot(bool suppressLogging = true)
    {
        // Calls the API runner to retrieve a snapshot of UI performance data
        return await new UiPerformanceService()
            .GetUiPerformanceSnapshot()
            .RunService(suppressLogging);
    }
}