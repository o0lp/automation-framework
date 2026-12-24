using Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Library;

/// <summary>
/// Provides library methods for Service Documentation operations in version 1.
/// </summary>
public static class ServiceDocumentationLibrary
{
    /// <summary>
    /// Retrieves service documentations by repository name asynchronously.
    /// </summary>
    /// <param name="repositoryName">The name of the repository containing the documentation.</param>
    /// <param name="suppressLogging"></param>
    /// <returns>
    /// A task that represents the asynchronous operation, returning a ReportingResponse object.
    /// </returns>
    public static async Task<ReportingResponse> GetServiceDocumentations(string repositoryName, bool suppressLogging = true)
    {
        // Calls the API runner to execute the ServiceDocumentationService using the provided repository name
        return await new ServiceDocumentationService()
            .GetServiceDocumentations(repositoryName)
            .RunService(suppressLogging);
    }
}