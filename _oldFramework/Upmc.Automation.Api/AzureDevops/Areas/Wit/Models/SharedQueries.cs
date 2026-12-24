namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a collection of shared queries and their count.
/// </summary>
public class SharedQueries
{
    /// <summary>
    /// Gets or sets the total number of shared queries.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of shared query values.
    /// </summary>
    public QueriesValue[] value { get; set; }
}