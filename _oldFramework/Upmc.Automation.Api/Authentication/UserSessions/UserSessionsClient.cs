namespace Upmc.Automation.Api.Authentication.UserSessions;

/// <summary>
/// Represents a client associated with a user.
/// </summary>
public class UserSessionsClient
{
    /// <summary>
    /// Gets or sets the unique key identifying the client.
    /// </summary>
    public int? ClientKey { get; set; }

    /// <summary>
    /// Gets or sets the name of the client.
    /// </summary>
    public string ClientName { get; set; }
}