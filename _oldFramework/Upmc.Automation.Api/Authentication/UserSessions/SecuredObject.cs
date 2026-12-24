namespace Upmc.Automation.Api.Authentication.UserSessions;

/// <summary>
/// Represents a secured object associated with a user or client.
/// </summary>
public class SecuredObject
{
    /// <summary>
    /// Gets or sets the unique key identifying the secured object.
    /// </summary>
    public int? SecuredObjectKey { get; set; }

    /// <summary>
    /// Gets or sets the description of the secured object.
    /// </summary>
    public string SecuredObjectDescription { get; set; }

    /// <summary>
    /// Gets or sets the type ID of the secured object.
    /// </summary>
    public int? SecuredObjectTypeId { get; set; }

    /// <summary>
    /// Gets or sets the type description of the secured object.
    /// </summary>
    public string SecuredObjectType { get; set; }

    /// <summary>
    /// Gets or sets the client ID associated with the secured object.
    /// </summary>
    public int? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the user ID associated with the secured object.
    /// </summary>
    public int? UserId { get; set; }
}