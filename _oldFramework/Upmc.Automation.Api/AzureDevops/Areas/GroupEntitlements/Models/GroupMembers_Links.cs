namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;

/// <summary>
/// Represents links related to a group member user.
/// </summary>
public class GroupMembers_Links
{
    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public GroupMembersSelf self { get; set; }

    /// <summary>
    /// Gets or sets the memberships link.
    /// </summary>
    public GroupMembersMemberships memberships { get; set; }

    /// <summary>
    /// Gets or sets the membership state link.
    /// </summary>
    public GroupMembersMembershipstate membershipState { get; set; }

    /// <summary>
    /// Gets or sets the storage key link.
    /// </summary>
    public GroupMembersStoragekey storageKey { get; set; }

    /// <summary>
    /// Gets or sets the avatar link.
    /// </summary>
    public GroupMembersAvatar avatar { get; set; }
}