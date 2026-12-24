namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents a collection of Git references (branches, tags, etc.) and their count.
/// </summary>
public class Refs
{
    /// <summary>
    /// Gets or sets the array of reference values.
    /// </summary>
    public RefsValue[] value { get; set; }

    /// <summary>
    /// Gets or sets the total number of references.
    /// </summary>
    public int count { get; set; }
}