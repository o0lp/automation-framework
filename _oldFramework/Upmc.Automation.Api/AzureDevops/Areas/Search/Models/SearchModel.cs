using System.Text.Json.Serialization;

namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents the model for a search request in Azure DevOps, including search text, filters, sorting, and options.
/// </summary>
public class SearchModel
{
    /// <summary>
    /// The text to search for.
    /// </summary>
    public string searchText { get; set; }

    /// <summary>
    /// The number of results to skip (for pagination).
    /// </summary>
    [JsonPropertyName("$skip")]
    public int skip { get; set; }

    /// <summary>
    /// The number of results to take (for pagination).
    /// </summary>
    [JsonPropertyName("$top")]
    public int top { get; set; }

    /// <summary>
    /// The number of results to skip (for pagination).
    /// </summary>
    public int skipResults { get; set; }

    /// <summary>
    /// The number of results to take (for pagination).
    /// </summary>
    public int takeResults { get; set; }

    /// <summary>
    /// The array of filters to apply to the search.
    /// </summary>
    public Filter[] filters { get; set; }

    /// <summary>
    /// The search filters object containing additional filter criteria.
    /// </summary>
    public Searchfilters searchFilters { get; set; }

    /// <summary>
    /// The array of sort options to apply to the search results.
    /// </summary>
    public object[] sortOptions { get; set; }

    /// <summary>
    /// Indicates whether summarized hit counts are needed in the search response.
    /// </summary>
    public bool summarizedHitCountsNeeded { get; set; }

    /// <summary>
    /// Indicates whether suggestions should be included in the search response.
    /// </summary>
    public bool includeSuggestions { get; set; }

    /// <summary>
    /// Indicates whether the search should be performed as an instant search.
    /// </summary>
    public bool isInstantSearch { get; set; }
}