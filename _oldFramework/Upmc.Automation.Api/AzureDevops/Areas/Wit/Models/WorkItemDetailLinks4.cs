namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents the links related to a work item.
/// </summary>
public class WorkItemDetailLinks4
{
    /// <summary>Gets or sets the self link for the work item.</summary>
    public WorkItemDetailSelf self { get; set; }

    /// <summary>Gets or sets the link to work item updates.</summary>
    public WorkItemDetailWorkItemUpdates workItemUpdates { get; set; }

    /// <summary>Gets or sets the link to work item revisions.</summary>
    public WorkItemDetailWorkItemRevisions workItemRevisions { get; set; }

    /// <summary>Gets or sets the link to work item comments.</summary>
    public WorkItemDetailWorkItemComments workItemComments { get; set; }

    /// <summary>Gets or sets the link to the HTML representation of the work item.</summary>
    public WorkItemDetailHtml html { get; set; }

    /// <summary>Gets or sets the link to the work item type.</summary>
    public WorkItemDetailWorkItemType workItemType { get; set; }

    /// <summary>Gets or sets the link to the fields resource.</summary>
    public WorkItemDetailFields1 fields { get; set; }
}