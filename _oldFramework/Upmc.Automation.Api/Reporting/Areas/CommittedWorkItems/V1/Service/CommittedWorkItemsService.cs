namespace Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Service;

/// <summary>
/// Provides service methods for interacting with Committed Work Items API endpoints.
/// </summary>
public class CommittedWorkItemsService
{
    // Not adding POST calls here as we don't want any test data in db

    /// <summary>
    /// Creates a service request configuration for retrieving committed work items by a specific key.
    /// </summary>
    /// <param name="key">The unique identifier key of the committed work item.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving the committed work item.
    /// </returns>
    public ServiceRequest GetCommittedWorkItemsByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/committedWorkItems/{key}",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for deleting committed work items by a specific key.
    /// </summary>
    /// <param name="key">The unique identifier key of the committed work item to delete.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for deleting the committed work item.
    /// </returns>
    public ServiceRequest DeleteCommittedWorkItemsByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/committedWorkItems/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving all committed work items.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving all committed work items.
    /// </returns>
    public ServiceRequest GetCommittedWorkItems()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/committedWorkItems",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving distinct artifact aliases from committed work items.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for retrieving distinct artifact aliases.
    /// </returns>
    public ServiceRequest GetCommittedWorkItemsDistinctArtifactAlias()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/committedWorkItems/distinctArtifactAlias",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving work items from a specific build.
    /// </summary>
    /// <param name="buildId">The unique identifier for the build to retrieve work items for.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for retrieving work items from the build.
    /// </returns>
    public ServiceRequest GetWorkItemsFromBuild(int buildId)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "buildId", buildId.ToString() }
        };
        return new ServiceRequest
        {
            Route = "/api/v1/committedWorkItems/workItemsFromBuild",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Creates a service request configuration for retrieving work items from a specific release.
    /// </summary>
    /// <param name="releaseDefinitionId">The unique identifier for the release definition.</param>
    /// <param name="environmentDefinitionId">The unique identifier for the environment definition within the release.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for retrieving work items from the release.
    /// </returns>
    public ServiceRequest GetWorkItemsFromRelease(int releaseDefinitionId, int environmentDefinitionId)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "releaseDefinitionId", releaseDefinitionId.ToString() },
            { "environmentDefinitionId", environmentDefinitionId.ToString() }
        };
        return new ServiceRequest
        {
            Route = "/api/v1/committedWorkItems/workItemsFromRelease",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}