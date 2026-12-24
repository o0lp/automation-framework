namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents the user assigned to a work item.
/// </summary>
public class WorkItemDetailSystemAssignedTo
{
    /// <summary>Gets or sets the display name of the assigned user.</summary>
    public string displayName { get; set; }

    /// <summary>Gets or sets the URL to the assigned user's profile.</summary>
    public string url { get; set; }

    /// <summary>Gets or sets the links related to the assigned user.</summary>
    public WorkItemDetailLinks _links { get; set; }

    /// <summary>Gets or sets the unique identifier of the assigned user.</summary>
    public string id { get; set; }

    /// <summary>Gets or sets the unique name of the assigned user.</summary>
    public string uniqueName { get; set; }

    /// <summary>Gets or sets the image URL of the assigned user.</summary>
    public string imageUrl { get; set; }

    /// <summary>Gets or sets the descriptor of the assigned user.</summary>
    public string descriptor { get; set; }
}