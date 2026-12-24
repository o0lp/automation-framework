namespace Upmc.Automation.Api.Authentication.UserSessions;

/// <summary>
/// Represents user-related data, including personal and session details.
/// </summary>
public class UserSessionsData
{
    /// <summary>
    /// Gets or sets the unique key identifying the user.
    /// </summary>
    public int? UserKey { get; set; }

    /// <summary>
    /// Gets or sets the username of the user.
    /// </summary>
    public string Username { get; set; }

    /// <summary>
    /// Gets or sets the first name of the user.
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Gets or sets the last name of the user.
    /// </summary>
    public string LastName { get; set; }

    /// <summary>
    /// Gets or sets the full name of the user.
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// Gets or sets the middle name of the user.
    /// </summary>
    public object MiddleName { get; set; }

    /// <summary>
    /// Gets or sets the key identifying the user's staff type.
    /// </summary>
    public int? StaffTypeKey { get; set; }

    /// <summary>
    /// Gets or sets the description of the user's staff type.
    /// </summary>
    public string StaffType { get; set; }

    /// <summary>
    /// Gets or sets the session ID associated with the user.
    /// </summary>
    public string UserSessionId { get; set; }

    /// <summary>
    /// Gets or sets the idle time for the user session in seconds.
    /// </summary>
    public double? IdleTimeInSeconds { get; set; }

    /// <summary>
    /// Gets or sets the application key associated with the user.
    /// </summary>
    public int? ApplicationKey { get; set; }

    /// <summary>
    /// Gets or sets the permissions assigned to the user.
    /// </summary>
    public UserSessionsPermission[] Permissions { get; set; }

    /// <summary>
    /// Gets or sets the active client details associated with the user.
    /// </summary>
    public ActiveClient ActiveClient { get; set; }

    /// <summary>
    /// Gets or sets the list of user clients associated with the user.
    /// </summary>
    public UserSessionsClient[] UserClients { get; set; }
}