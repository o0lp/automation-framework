namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a collection of release pipeline releases and their count.
/// </summary>
public class Releases
{
    /// <summary>
    /// Gets or sets the total number of releases.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of release values.
    /// </summary>
    public ReleasesValue[] value { get; set; }
}