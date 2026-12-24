using Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.ServiceDocumentation.V1.Models;

namespace Upmc.Automation.Api.Reporting.Areas.NsbPretestDocumentation.V1.Service;

/// <summary>
/// Provides service methods for NSB Pretest Documentation operations.
/// </summary>
public class NsbPretestDocumentationService
{
    /// <summary>
    /// Gets NSB Pretest Documentation by key.
    /// </summary>
    /// <param name="key">The unique key of the documentation.</param>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving the documentation.</returns>
    public ServiceRequest GetNsbPretestDocumentationByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/nsbPretestDocumentation/{key}",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Deletes NSB Pretest Documentation by key.
    /// </summary>
    /// <param name="key">The unique key of the documentation to delete.</param>
    /// <returns>A <see cref="ServiceRequest"/> for deleting the documentation.</returns>
    public ServiceRequest DeleteNsbPretestDocumentationByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/nsbPretestDocumentation/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Gets all NSB Pretest Documentations for a given repository name.
    /// </summary>
    /// <param name="repositoryName">The name of the repository.</param>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving all documentations.</returns>
    public ServiceRequest GetNsbPretestDocumentations(string repositoryName)
    {
        var queryParams = repositoryName.IsNullOrEmpty()
            ? null
            : new Dictionary<string, string> { { "RepositoryName", repositoryName } };

        return new ServiceRequest
        {
            Route = "/api/v1/nsbPretestDocumentation",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Inserts a new NSB Pretest Documentation.
    /// </summary>
    /// <param name="data">The documentation data to insert.</param>
    /// <returns>A <see cref="ServiceRequest"/> for inserting the documentation.</returns>
    public ServiceRequest InsertNsbPretestDocumentation(object data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/nsbPretestDocumentation",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Updates an existing NSB Pretest Documentation by key.
    /// </summary>
    /// <param name="data">The updated documentation data.</param>
    /// <param name="key">The unique key of the documentation to update.</param>
    /// <returns>A <see cref="ServiceRequest"/> for updating the documentation.</returns>
    public ServiceRequest UpdateNsbPretestDocumentation(object data, int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/nsbPretestDocumentation/{key}",
            Method = Method.Put,
            DataObject = data
        };
    }

    /// <summary>
    /// Searches for NSB Pretest Documentations using the provided search request.
    /// </summary>
    /// <param name="searchRequest">The search request containing filter criteria.</param>
    /// <returns>A <see cref="ServiceRequest"/> for searching documentations.</returns>
    public ServiceRequest SearchNsbPretestDocumentation(NsbPretestDocumentationSearchRequest searchRequest)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RepositoryName", searchRequest.RepositoryName},
            { "Environment", searchRequest.Environment},
            { "TokenName", searchRequest.TokenName},
            { "PortNumber", searchRequest.PortNumber}
        };
        return new ServiceRequest
        {
            Route = "/api/v1/nsbPretestDocumentation/search",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Gets distinct repository names for NSB Pretest Documentation.
    /// </summary>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving distinct repository names.</returns>
    public ServiceRequest GetNsbPretestDocumentationDistinctRepositoryNames()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/nsbPretestDocumentation/distinctRepositoryNames",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Gets a snapshot of NSB Pretest Documentations.
    /// </summary>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving the documentation snapshot.</returns>
    public ServiceRequest GetNsbPretestDocumentationSnapshot()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/nsbPretestDocumentation/snapshot",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Runs the NSB Pretest Documentation refresh data operation.
    /// </summary>
    /// <param name="data">The <see cref="DocumentationSync"/> object containing documentation sync information.</param>
    /// <param name="runAllUrls">If set to <c>true</c>, runs refresh for all URLs. Default is <c>false</c>.</param>
    /// <param name="deleteData">If set to <c>true</c>, deletes existing data before refresh. Default is <c>false</c>.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> for running the refresh data operation.
    /// </returns>
    public ServiceRequest RunNsbPretestDocumentationRefreshData(DocumentationSync data, bool runAllUrls = false, bool deleteData = false)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "RunAllUrls", runAllUrls.ToString()},
            { "DeleteData", deleteData.ToString()}
        };
        return new ServiceRequest
        {
            Route = "/api/v1/nsbPretestDocumentation/refreshData",
            Method = Method.Post,
            DataObject = data,
            QueryParams = queryParams
        };
    }
}