using Upmc.Automation.Api.Reporting.Areas.ApplicationInsights.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.ApplicationInsights.V1.Library;

/// <summary>
/// Provides static methods for executing Application Insights service tests and retrieving results.
/// </summary>
public static class ApplicationInsightsLibrary
{
    /// <summary>
    /// Executes the Application Insights service test asynchronously for the specified correlation ID and application.
    /// </summary>
    /// <param name="correlationId">A unique identifier used to track the request.</param>
    /// <param name="application">The name of the application for which insights are being gathered.</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the Application Insights results.
    /// </returns>
    public static async Task<ReportingResponse> RunApplicationInsights(string correlationId, string application, bool suppressLogging = true)
    {
        // Calls the API runner to execute the ApplicationInsightsService with provided parameters
        return await new ApplicationInsightsService()
            .RunApplicationInsights(correlationId, application)
            .RunService(suppressLogging);
    }
}