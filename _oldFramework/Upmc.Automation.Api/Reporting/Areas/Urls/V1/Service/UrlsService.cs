using Upmc.Automation.Api.Reporting.Areas.Urls.V1.Models;

namespace Upmc.Automation.Api.Reporting.Areas.Urls.V1.Service;

/// <summary>
/// Service for interacting with the Urls API (version 1).
/// Provides methods to retrieve, insert, update, and delete URL entities.
/// </summary>
public class UrlsService
{
    /// <summary>
    /// Builds a <see cref="ServiceRequest"/> to retrieve all URL entities from the Urls API.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured for an HTTP GET request to the <c>/api/v1/urls</c> endpoint.
    /// </returns>
    public ServiceRequest GetUrls()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/urls",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Builds a <see cref="ServiceRequest"/> to delete a URL entity by its unique key.
    /// </summary>
    /// <param name="key">The unique identifier of the URL entity to delete.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured for an HTTP DELETE request to the <c>/api/v1/urls/{key}</c> endpoint.
    /// </returns>
    public ServiceRequest DeleteUrlsByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/urls/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Builds a <see cref="ServiceRequest"/> to insert a new URL entity into the Urls API.
    /// </summary>
    /// <param name="data">The <see cref="UrlsInsert"/> instance containing the URL entity data to insert.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured for an HTTP POST request to the <c>/api/v1/urls</c> endpoint, with the provided data as the request body.
    /// </returns>
    public ServiceRequest InsertUrls(UrlsInsert data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/urls",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Builds a <see cref="ServiceRequest"/> to update an existing URL entity in the Urls API.
    /// </summary>
    /// <param name="data">The <see cref="UrlsUpdate"/> instance containing the updated URL entity data.</param>
    /// <param name="key">The unique identifier of the URL entity to update.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured for an HTTP PUT request to the <c>/api/v1/urls/{key}</c> endpoint, with the provided data as the request body.
    /// </returns>
    public ServiceRequest UpdateUrls(UrlsUpdate data, int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/urls/{key}",
            Method = Method.Put,
            DataObject = data
        };
    }

    /// <summary>
    /// Builds a <see cref="ServiceRequest"/> to search for URL entities in the Urls API using the specified search criteria.
    /// </summary>
    /// <param name="searchRequest">
    /// The <see cref="UrlsSearchRequest"/> instance containing the search criteria for filtering URL entities.
    /// </param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> configured for an HTTP GET request to the <c>/api/v1/urls/search</c> endpoint,
    /// with the provided search criteria as query parameters.
    /// </returns>
    public ServiceRequest SearchUrls(UrlsSearchRequest searchRequest)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RepositoryName", searchRequest.RepositoryName },
            { "Environment", searchRequest.Environment },
            { "ServiceUri", searchRequest.ServiceUri },
            { "Url", searchRequest.Url },
            { "TokenUri", searchRequest.TokenUri },
            { "SwaggerUrl", searchRequest.SwaggerUrl },
            { "MonolithJsonLocation", searchRequest.MonolithJsonLocation },
            { "MonolithAdminJsonLocation", searchRequest.MonolithAdminJsonLocation }
        };
        return new ServiceRequest
        {
            Route = "/api/v1/urls/search",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}