namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a collection of work items associated with release pipelines and their count.
/// </summary>
public class ReleasesWorkItems
{
    /// <summary>
    /// Gets or sets the total number of work items.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of work item values.
    /// </summary>
    public ReleasesWorkItemsValue[] value { get; set; }
}