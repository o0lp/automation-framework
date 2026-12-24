namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents additional filter criteria for search requests, such as project filters.
/// </summary>
public class Searchfilters
{
    /// <summary>
    /// Gets or sets the array of project filters to apply to the search.
    /// </summary>
    public string[] ProjectFilters { get; set; }
}