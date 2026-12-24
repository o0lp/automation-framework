namespace Upmc.Automation.Api.AzureDevops.Areas.Graph.Models;

/// <summary>
/// Represents the links related to a user.
/// </summary>
public class Users_Links
{
    /// <summary>
    /// Gets or sets the self link for the user.
    /// </summary>
    public UsersSelf self { get; set; }

    /// <summary>
    /// Gets or sets the memberships link for the user.
    /// </summary>
    public UsersMemberships memberships { get; set; }

    /// <summary>
    /// Gets or sets the membership state link for the user.
    /// </summary>
    public UsersMembershipstate membershipState { get; set; }

    /// <summary>
    /// Gets or sets the storage key link for the user.
    /// </summary>
    public UsersStoragekey storageKey { get; set; }

    /// <summary>
    /// Gets or sets the avatar link for the user.
    /// </summary>
    public UsersAvatar avatar { get; set; }
}