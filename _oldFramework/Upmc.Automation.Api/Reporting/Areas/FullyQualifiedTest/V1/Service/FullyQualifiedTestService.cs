using Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;

namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Service;

/// <summary>
/// Provides service methods for interacting with Fully Qualified Test API endpoints.
/// </summary>
public class FullyQualifiedTestService
{
    /// <summary>
    /// Creates a service request configuration for retrieving a fully qualified test by a specific key.
    /// </summary>
    /// <param name="key">The unique identifier key of the test.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving the test.
    /// </returns>
    public ServiceRequest GetFullyQualifiedTestByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/fullyQualifiedTest/{key}",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for deleting a fully qualified test by a specific key.
    /// </summary>
    /// <param name="key">The unique identifier key of the test to delete.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for deleting the test.
    /// </returns>
    public ServiceRequest DeleteFullyQualifiedTestByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/fullyQualifiedTest/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving all fully qualified tests for a given repository name.
    /// </summary>
    /// <param name="repositoryName">The name of the repository to filter tests by.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for retrieving all tests.
    /// </returns>
    public ServiceRequest GetFullyQualifiedTests(string repositoryName)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RepositoryName", repositoryName}
        };
        return new ServiceRequest
        {
            Route = "/api/v1/fullyQualifiedTest",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Creates a service request configuration for inserting a new fully qualified test.
    /// </summary>
    /// <param name="data">The test data to insert.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and data object for inserting the test.
    /// </returns>
    public ServiceRequest InsertFullyQualifiedTest(object data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/fullyQualifiedTest",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Creates a service request configuration for updating an existing fully qualified test.
    /// </summary>
    /// <param name="data">The updated test data.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and data object for updating the test.
    /// </returns>
    public ServiceRequest UpdateFullyQualifiedTest(object data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/fullyQualifiedTest",
            Method = Method.Put,
            DataObject = data
        };
    }

    /// <summary>
    /// Creates a service request configuration for searching fully qualified tests using the provided search request.
    /// </summary>
    /// <param name="searchRequest">The search request containing filter criteria.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for searching tests.
    /// </returns>
    public ServiceRequest SearchFullyQualifiedTest(FullyQualifiedTestSearchRequest searchRequest)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RepositoryName", searchRequest.RepositoryName},
            { "TestTag", searchRequest.TestTag},
            { "TestPath", searchRequest.TestPath}
        };
        return new ServiceRequest
        {
            Route = "/api/v1/fullyQualifiedTest/search",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving distinct repository names for fully qualified tests.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving distinct repository names.
    /// </returns>
    public ServiceRequest GetFullyQualifiedTestDistinctRepositoryNames()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/fullyQualifiedTest/distinctRepositoryNames",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving a snapshot of fully qualified tests.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving the test snapshot.
    /// </returns>
    public ServiceRequest GetFullyQualifiedTestSnapshot()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/fullyQualifiedTest/snapshot",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for synchronizing fully qualified test data by triggering a refresh operation.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for the refresh operation.
    /// </returns>
    public ServiceRequest SyncFullyQualifiedTest()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/fullyQualifiedTest/refreshData",
            Method = Method.Post
        };
    }
}