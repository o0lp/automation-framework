using Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Library;

/// <summary>
/// Provides static helper methods for Testing Page operations in version 1,
/// including retrieval, insertion, update, and deletion of testing page records.
/// </summary>
public static class TestingPageLibrary
{
    /// <summary>
    /// Retrieves a single testing page record by its unique key.
    /// </summary>
    /// <param name="key">The unique key identifying the testing page record.</param>
    /// <param name="suppressLogging">If <c>true</c>, suppresses logging during the request. Default is <c>true</c>.</param>
    /// <returns>
    /// An asynchronous task that returns a <see cref="ReportingResponse"/> containing the result of the retrieval operation.
    /// </returns>
    public static async Task<ReportingResponse> GetTestingPageByKeyTest(int key, bool suppressLogging = true)
    {
        return await new TestingPageService()
            .GetTestingPageByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Retrieves all testing page records.
    /// </summary>
    /// <param name="suppressLogging">If <c>true</c>, suppresses logging during the request. Default is <c>true</c>.</param>
    /// <returns>
    /// An asynchronous task that returns a <see cref="ReportingResponse"/> containing the result of the retrieval operation.
    /// </returns>
    public static async Task<ReportingResponse> GetTestingPagesTest(bool suppressLogging = true)
    {
        return await new TestingPageService()
            .GetTestingPages()
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Inserts a new testing page record with default text.
    /// </summary>
    /// <param name="suppressLogging">If <c>true</c>, suppresses logging during the request. Default is <c>true</c>.</param>
    /// <returns>
    /// An asynchronous task that returns a <see cref="ReportingResponse"/> containing the result of the insertion operation.
    /// </returns>
    public static async Task<ReportingResponse> InsertTestingPageTest(bool suppressLogging = true)
    {
        return await new TestingPageService()
            .InsertTestingPage(new TestingPageInsert
            {
                Text = $"Text Insert {DateTime.Now}"
            })
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Deletes a testing page record by its unique key.
    /// </summary>
    /// <param name="key">The unique key identifying the testing page record to delete.</param>
    /// <param name="suppressLogging">If <c>true</c>, suppresses logging during the request. Default is <c>true</c>.</param>
    /// <returns>
    /// An asynchronous task that returns a <see cref="ReportingResponse"/> containing the result of the deletion operation.
    /// </returns>
    public static async Task<ReportingResponse> DeleteTestingPageByKeyTest(int key, bool suppressLogging = true)
    {
        return await new TestingPageService()
            .DeleteTestingPageByKey(key)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Updates an existing testing page record by its unique key.
    /// </summary>
    /// <param name="testingPageModel">The updated testing page data.</param>
    /// <param name="key">The unique key identifying the testing page record to update.</param>
    /// <param name="suppressLogging">If <c>true</c>, suppresses logging during the request. Default is <c>true</c>.</param>
    /// <returns>
    /// An asynchronous task that returns a <see cref="ReportingResponse"/> containing the result of the update operation.
    /// </returns>
    public static async Task<ReportingResponse> UpdateTestingPageTest(TestingPageModel testingPageModel, int key, bool suppressLogging = true)
    {
        return await new TestingPageService()
            .UpdateTestingPage(testingPageModel, key)
            .RunService(suppressLogging);
    }
}