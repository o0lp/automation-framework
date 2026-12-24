namespace Upmc.Automation.Api.AzureDevops.Areas.GroupEntitlements.Models;

/// <summary>
/// Represents links related to a group member item user.
/// </summary>
public class GroupMembers_Links1
{
    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public GroupMembersSelf1 self { get; set; }

    /// <summary>
    /// Gets or sets the memberships link.
    /// </summary>
    public GroupMembersMemberships1 memberships { get; set; }

    /// <summary>
    /// Gets or sets the membership state link.
    /// </summary>
    public GroupMembersMembershipstate1 membershipState { get; set; }

    /// <summary>
    /// Gets or sets the storage key link.
    /// </summary>
    public GroupMembersStoragekey1 storageKey { get; set; }

    /// <summary>
    /// Gets or sets the avatar link.
    /// </summary>
    public GroupMembersAvatar1 avatar { get; set; }
}