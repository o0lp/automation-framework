namespace Upmc.Automation.Api.Authentication.UserSessions;

/// <summary>
/// Represents a test user's permission details, including roles and associated client information.
/// </summary>
public class UserSessionsPermission
{
    /// <summary>
    /// Gets or sets the unique key identifying the user's role.
    /// </summary>
    public int? RoleKey { get; set; }

    /// <summary>
    /// Gets or sets the role name assigned to the user.
    /// </summary>
    public string Role { get; set; }

    /// <summary>
    /// Gets or sets the unique key identifying the associated client.
    /// </summary>
    public int? ClientKey { get; set; }

    /// <summary>
    /// Gets or sets the name of the associated client.
    /// </summary>
    public object ClientName { get; set; }

    /// <summary>
    /// Gets or sets the unique key identifying the permission type.
    /// </summary>
    public int? PermissionTypeKey { get; set; }

    /// <summary>
    /// Gets or sets the type of permission assigned to the user.
    /// </summary>
    public string PermissionType { get; set; }

    /// <summary>
    /// Gets or sets the unique key identifying the resource type.
    /// </summary>
    public int? ResourceTypeKey { get; set; }

    /// <summary>
    /// Gets or sets the type of resource the permission applies to.
    /// </summary>
    public string ResourceType { get; set; }
}