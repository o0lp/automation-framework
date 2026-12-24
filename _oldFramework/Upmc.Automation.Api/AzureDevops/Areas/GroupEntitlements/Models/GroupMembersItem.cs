namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;

/// <summary>
/// Represents a group member item and associated metadata.
/// </summary>
public class GroupMembersItem
{
    /// <summary>
    /// Gets or sets the user details for the group member item.
    /// </summary>
    public GroupMembersUser1 user { get; set; }

    /// <summary>
    /// Gets or sets the extensions associated with the item.
    /// </summary>
    public object[] extensions { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the item.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the access level information for the item.
    /// </summary>
    public GroupMembersAccesslevel1 accessLevel { get; set; }

    /// <summary>
    /// Gets or sets the last accessed date for the item.
    /// </summary>
    public DateTime lastAccessedDate { get; set; }

    /// <summary>
    /// Gets or sets the date the item was created.
    /// </summary>
    public DateTime dateCreated { get; set; }

    /// <summary>
    /// Gets or sets the project entitlements for the item.
    /// </summary>
    public object[] projectEntitlements { get; set; }

    /// <summary>
    /// Gets or sets the group assignments for the item.
    /// </summary>
    public object[] groupAssignments { get; set; }
}