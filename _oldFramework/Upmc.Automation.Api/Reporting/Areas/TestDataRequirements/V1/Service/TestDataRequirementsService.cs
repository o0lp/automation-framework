using Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Models;

namespace Upmc.Automation.Api.Reporting.Areas.TestDataRequirements.V1.Service;

/// <summary>
/// Provides service methods for Test Data Requirements operations in version 1.
/// </summary>
public class TestDataRequirementsService
{
    /// <summary>
    /// Gets Test Data Requirement by key.
    /// </summary>
    /// <param name="key">The unique key identifying the Test Data Requirement record.</param>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving the Test Data Requirement.</returns>
    public ServiceRequest GetTestDataRequirementByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/testDataRequirements/{key}",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Deletes Test Data Requirement by key.
    /// </summary>
    /// <param name="key">The unique key identifying the Test Data Requirement record to delete.</param>
    /// <returns>A <see cref="ServiceRequest"/> for deleting the Test Data Requirement.</returns>
    public ServiceRequest DeleteTestDataRequirementByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/testDataRequirements/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Gets all Test Data Requirements for a given repository name.
    /// </summary>
    /// <param name="repositoryName">The name of the repository to filter Test Data Requirements.</param>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving Test Data Requirements.</returns>
    public ServiceRequest GetTestDataRequirements(string repositoryName)
    {
        var queryParams = repositoryName.IsNullOrEmpty()
            ? null
            : new Dictionary<string, string> { { "RepositoryName", repositoryName } };

        return new ServiceRequest
        {
            Route = "/api/v1/testDataRequirements",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Inserts a new Test Data Requirement.
    /// </summary>
    /// <param name="data">The data object representing the Test Data Requirement to insert.</param>
    /// <returns>A <see cref="ServiceRequest"/> for inserting the Test Data Requirement.</returns>
    public ServiceRequest InsertTestDataRequirement(object data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/testDataRequirements",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Updates an existing Test Data Requirement.
    /// </summary>
    /// <param name="data">The data object representing the updated Test Data Requirement.</param>
    /// <returns>A <see cref="ServiceRequest"/> for updating the Test Data Requirement.</returns>
    public ServiceRequest UpdateTestDataRequirement(object data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/testDataRequirements",
            Method = Method.Put,
            DataObject = data
        };
    }

    /// <summary>
    /// Searches for Test Data Requirements using the provided search request.
    /// </summary>
    /// <param name="searchRequest">The search request containing filter criteria.</param>
    /// <returns>A <see cref="ServiceRequest"/> for searching Test Data Requirements.</returns>
    public ServiceRequest SearchTestDataRequirement(TestDataRequirementsSearchRequest searchRequest)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RepositoryName", searchRequest.RepositoryName},
            { "Environment", searchRequest.Environment},
            { "QueryText", searchRequest.QueryText}
        };
        return new ServiceRequest
        {
            Route = "/api/v1/testDataRequirements/search",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Gets distinct repository names for Test Data Requirements.
    /// </summary>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving distinct repository names.</returns>
    public ServiceRequest GetTestDataRequirementDistinctRepositoryNames()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/testDataRequirements/distinctRepositoryNames",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Gets a snapshot of Test Data Requirements.
    /// </summary>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving a snapshot of Test Data Requirements.</returns>
    public ServiceRequest GetTestDataRequirementSnapshot()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/testDataRequirements/snapshot",
            Method = Method.Get
        };
    }
}