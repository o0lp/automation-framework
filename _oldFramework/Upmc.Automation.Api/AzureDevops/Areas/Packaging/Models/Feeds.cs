namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents a collection of artifact packaging feeds.
/// </summary>
public class Feeds
{
    /// <summary>
    /// Gets or sets the total number of feeds.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of feed values.
    /// </summary>
    public FeedsValue[] value { get; set; }
}