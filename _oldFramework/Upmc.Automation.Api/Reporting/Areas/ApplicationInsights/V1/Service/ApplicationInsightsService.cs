namespace Upmc.Automation.Api.Reporting.Areas.ApplicationInsights.V1.Service;

/// <summary>
/// Provides service methods for interacting with Application Insights API endpoints.
/// </summary>
public class ApplicationInsightsService
{
    /// <summary>
    /// Creates a service request configuration for running Application Insights for the specified correlation ID and application.
    /// </summary>
    /// <param name="correlationId">A unique identifier used to track the request.</param>
    /// <param name="application">The name of the application for which insights are being gathered.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for the Application Insights API.
    /// </returns>
    public ServiceRequest RunApplicationInsights(string correlationId, string application)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "correlationId", correlationId },
            { "application", application }
        };
        return new ServiceRequest
        {
            Route = "/api/v1/applicationInsights/run",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}