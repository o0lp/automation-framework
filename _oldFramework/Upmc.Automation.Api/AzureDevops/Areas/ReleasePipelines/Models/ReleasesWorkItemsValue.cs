namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the details of a single work item associated with a release pipeline.
/// </summary>
public class ReleasesWorkItemsValue
{
    /// <summary>
    /// Gets or sets the unique identifier of the work item.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the URL to the work item resource.
    /// </summary>
    public string url { get; set; }
}