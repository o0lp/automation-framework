
namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents the response model for a search request in Azure DevOps.
/// </summary>
public class SearchResponseModel
{
    /// <summary>
    /// Gets or sets the total number of results returned by the search.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of search results.
    /// </summary>
    public Result[] results { get; set; }

    /// <summary>
    /// Gets or sets the information code for the search response.
    /// </summary>
    public int infoCode { get; set; }

    /// <summary>
    /// Gets or sets the facets information for the search response.
    /// </summary>
    public Facets facets { get; set; }
}