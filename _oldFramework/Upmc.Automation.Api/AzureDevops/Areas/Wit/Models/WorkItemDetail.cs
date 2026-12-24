namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents the details of a single Azure DevOps work item.
/// </summary>
public class WorkItemDetail
{
    /// <summary>
    /// Gets or sets the unique identifier of the work item.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the revision number of the work item.
    /// </summary>
    public int rev { get; set; }

    /// <summary>
    /// Gets or sets the fields associated with the work item.
    /// </summary>
    public WorkItemDetailFields fields { get; set; }

    /// <summary>
    /// Gets or sets the links related to the work item.
    /// </summary>
    public WorkItemDetailLinks4 _links { get; set; }

    /// <summary>
    /// Gets or sets the URL to the work item resource.
    /// </summary>
    public string url { get; set; }
}