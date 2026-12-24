namespace Upmc.Automation.Selenium.Interfaces;

/// <summary>
/// Represents an application user with authentication and profile information.
/// </summary>
public interface IApplicationUser
{
    /// <summary>
    /// Gets or sets a value indicating whether to skip the access code step.
    /// </summary>
    bool SkipAccessCode { get; set; }

    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    int Id { get; set; }

    /// <summary>
    /// Gets or sets the access token for authentication.
    /// </summary>
    string AccessToken { get; set; }

    /// <summary>
    /// Gets or sets the creation date and time of the user.
    /// </summary>
    string CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the user's first name.
    /// </summary>
    string FirstName { get; set; }

    /// <summary>
    /// Gets or sets the user's last name.
    /// </summary>
    string LastName { get; set; }

    /// <summary>
    /// Gets or sets the last sign-in date and time of the user.
    /// </summary>
    string LastSignIn { get; set; }

    /// <summary>
    /// Gets or sets the user's password.
    /// </summary>
    string Password { get; set; }

    /// <summary>
    /// Gets or sets the last update date and time of the user.
    /// </summary>
    string UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the user's username.
    /// </summary>
    string UserName { get; set; }

    /// <summary>
    /// Gets or sets the user's principal name.
    /// </summary>
    string UserPrincipalName { get; set; }
}