namespace Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Service;

/// <summary>
/// Provides service methods for Service Documentation operations in version 1.
/// </summary>
public class ServiceDocumentationService
{
    /// <summary>
    /// Gets all Service Documentations for a given repository name.
    /// </summary>
    /// <param name="repositoryName">The name of the repository to filter Service Documentation records.</param>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving Service Documentation records.</returns>
    public ServiceRequest GetServiceDocumentations(string repositoryName)
    {
        var queryParams = repositoryName.IsNullOrEmpty()
            ? null
            : new Dictionary<string, string> { { "RepositoryName", repositoryName } };

        return new ServiceRequest
        {
            Route = "/api/v1/serviceDocumentation",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}