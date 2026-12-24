namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents a filter for search requests, including the filter name and its possible values.
/// </summary>
public class Filter
{
    /// <summary>
    /// Gets or sets the name of the filter.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the array of values for the filter.
    /// </summary>
    public string[] values { get; set; }
}