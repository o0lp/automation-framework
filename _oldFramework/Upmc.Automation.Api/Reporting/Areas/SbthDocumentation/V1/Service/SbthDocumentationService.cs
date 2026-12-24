using Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Models;

namespace Upmc.Automation.Api.Reporting.Areas.SbthDocumentation.V1.Service;

/// <summary>
/// Provides service methods for interacting with SBTH Documentation API endpoints.
/// </summary>
public class SbthDocumentationService
{
    /// <summary>
    /// Creates a service request configuration for retrieving SBTH documentation by a specific key.
    /// </summary>
    /// <param name="key">The unique identifier key of the SBTH documentation.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving the documentation.
    /// </returns>
    public ServiceRequest GetSbthDocumentationByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/sbthDocumentation/{key}",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for deleting SBTH documentation by a specific key.
    /// </summary>
    /// <param name="key">The unique identifier key of the SBTH documentation to delete.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for deleting the documentation.
    /// </returns>
    public ServiceRequest DeleteSbthDocumentationByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/sbthDocumentation/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving all SBTH documentation records.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving all documentation records.
    /// </returns>
    public ServiceRequest GetSbthDocumentations()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/sbthDocumentation",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for inserting a new SBTH documentation record.
    /// </summary>
    /// <param name="data">The documentation data to insert.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and data object for inserting the documentation.
    /// </returns>
    public ServiceRequest InsertSbthDocumentation(SbthDocumentationInsert data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/sbthDocumentation",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Creates a service request configuration for updating an existing SBTH documentation record by key.
    /// </summary>
    /// <param name="data">The documentation data to update.</param>
    /// <param name="key">The unique identifier key of the documentation to update.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and data object for updating the documentation.
    /// </returns>
    public ServiceRequest UpdateSbthDocumentation(SbthDocumentationUpdate data, int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/sbthDocumentation/{key}",
            Method = Method.Put,
            DataObject = data
        };
    }

    /// <summary>
    /// Creates a service request configuration for searching SBTH documentation records using the specified search request.
    /// </summary>
    /// <param name="searchRequest">The search request containing filter criteria.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for searching documentation records.
    /// </returns>
    public ServiceRequest SearchSbthDocumentation(SbthDocumentationSearchRequest searchRequest)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RepoName", searchRequest.RepoName},
            { "Environment", searchRequest.Environment},
            { "EndpointName", searchRequest.EndpointName},
            { "TestPath", searchRequest.TestPath},
        };
        return new ServiceRequest
        {
            Route = "/api/v1/sbthDocumentation/search",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving distinct repository names from SBTH documentation records.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving distinct repository names.
    /// </returns>
    public ServiceRequest GetSbthDocumentationDistinctRepositoryNames()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/sbthDocumentation/distinctRepositoryNames",
            Method = Method.Get
        };
    }
}