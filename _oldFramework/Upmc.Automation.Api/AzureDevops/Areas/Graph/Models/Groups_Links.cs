namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Represents the links related to a group.
/// </summary>
public class Groups_Links
{
    /// <summary>
    /// Gets or sets the self link for the group.
    /// </summary>
    public GroupsSelf self { get; set; }

    /// <summary>
    /// Gets or sets the memberships link for the group.
    /// </summary>
    public GroupsMemberships memberships { get; set; }

    /// <summary>
    /// Gets or sets the membership state link for the group.
    /// </summary>
    public GroupsMembershipstate membershipState { get; set; }

    /// <summary>
    /// Gets or sets the storage key link for the group.
    /// </summary>
    public GroupsStoragekey storageKey { get; set; }
}