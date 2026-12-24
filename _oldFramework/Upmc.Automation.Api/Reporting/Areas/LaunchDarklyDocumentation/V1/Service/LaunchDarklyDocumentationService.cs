using Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Models;

namespace Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Service;

/// <summary>
/// Provides service methods for interacting with LaunchDarkly documentation API endpoints.
/// </summary>
public class LaunchDarklyDocumentationService
{
    /// <summary>
    /// Creates a service request configuration for retrieving LaunchDarkly documentation by a specific key.
    /// </summary>
    /// <param name="key">The unique identifier key of the documentation.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving the documentation.
    /// </returns>
    public ServiceRequest GetLaunchDarklyDocumentationByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/launchDarklyDocumentation/{key}",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for deleting LaunchDarkly documentation by a specific key.
    /// </summary>
    /// <param name="key">The unique identifier key of the documentation to delete.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for deleting the documentation.
    /// </returns>
    public ServiceRequest DeleteLaunchDarklyDocumentationByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/launchDarklyDocumentation/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving all LaunchDarkly documentation records.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving all documentation records.
    /// </returns>
    public ServiceRequest GetLaunchDarklyDocumentations()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/launchDarklyDocumentation",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for inserting a new LaunchDarkly documentation record.
    /// </summary>
    /// <param name="data">The documentation data to insert.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and data object for inserting the documentation.
    /// </returns>
    public ServiceRequest InsertLaunchDarklyDocumentation(LaunchDarklyDocumentationInsert data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/launchDarklyDocumentation",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Creates a service request configuration for updating an existing LaunchDarkly documentation record by key.
    /// </summary>
    /// <param name="data">The updated documentation data.</param>
    /// <param name="key">The unique identifier key of the documentation to update.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and data object for updating the documentation.
    /// </returns>
    public ServiceRequest UpdateLaunchDarklyDocumentation(LaunchDarklyDocumentationUpdate data, int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/launchDarklyDocumentation/{key}",
            Method = Method.Put,
            DataObject = data
        };
    }

    /// <summary>
    /// Creates a service request configuration for searching LaunchDarkly documentation using the provided search request.
    /// </summary>
    /// <param name="searchRequest">The search request containing filter criteria.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for searching documentation records.
    /// </returns>
    public ServiceRequest SearchLaunchDarklyDocumentation(LaunchDarklyDocumentationSearchRequest searchRequest)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RepositoryName", searchRequest.RepositoryName},
            { "Environment", searchRequest.Environment},
            { "FlagName", searchRequest.FlagName},
            { "TestPath", searchRequest.TestPath},
        };
        return new ServiceRequest
        {
            Route = "/api/v1/launchDarklyDocumentation/search",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving distinct repository names for LaunchDarkly documentation records.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving distinct repository names.
    /// </returns>
    public ServiceRequest GetLaunchDarklyDocumentationDistinctRepositoryNames()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/launchDarklyDocumentation/distinctRepositoryNames",
            Method = Method.Get
        };
    }
}