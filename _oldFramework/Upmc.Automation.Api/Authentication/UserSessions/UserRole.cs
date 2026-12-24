namespace Upmc.Automation.Api.Authentication.UserSessions;

/// <summary>
/// Represents a user's role within a client.
/// </summary>
public class UserRole
{
    /// <summary>
    /// Gets or sets the unique identifier of the client associated with the role.
    /// </summary>
    public int ClientId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the role.
    /// </summary>
    public int? RoleId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the user associated with the role.
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the role type.
    /// </summary>
    public int? RoleTypeId { get; set; }

    /// <summary>
    /// Gets or sets the type of the role.
    /// </summary>
    public string RoleType { get; set; }

    /// <summary>
    /// Gets or sets the name of the role.
    /// </summary>
    public string RoleName { get; set; }
}