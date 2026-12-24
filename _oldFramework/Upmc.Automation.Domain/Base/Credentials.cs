namespace Upmc.Automation.Domain.Base;

/// <summary>
/// Represents user credentials with a username and password for authentication.
/// </summary>
public class Credentials(string userName, string password)
{
    /// <summary>
    /// Gets or sets the username for authentication.
    /// </summary>
    public string Username { get; set; } = userName;

    /// <summary>
    /// Gets or sets the password for authentication.
    /// </summary>
    public string Password { get; set; } = password;
}