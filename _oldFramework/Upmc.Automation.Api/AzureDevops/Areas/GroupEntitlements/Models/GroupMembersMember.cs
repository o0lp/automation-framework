namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;

/// <summary>
/// Represents a single group member and associated metadata.
/// </summary>
public class GroupMembersMember
{
    /// <summary>
    /// Gets or sets the user details for the group member.
    /// </summary>
    public GroupMembersUser user { get; set; }

    /// <summary>
    /// Gets or sets the extensions associated with the member.
    /// </summary>
    public object[] extensions { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the member.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the access level information for the member.
    /// </summary>
    public GroupMembersAccesslevel accessLevel { get; set; }

    /// <summary>
    /// Gets or sets the last accessed date for the member.
    /// </summary>
    public DateTime lastAccessedDate { get; set; }

    /// <summary>
    /// Gets or sets the date the member was created.
    /// </summary>
    public DateTime dateCreated { get; set; }

    /// <summary>
    /// Gets or sets the project entitlements for the member.
    /// </summary>
    public object[] projectEntitlements { get; set; }

    /// <summary>
    /// Gets or sets the group assignments for the member.
    /// </summary>
    public object[] groupAssignments { get; set; }
}