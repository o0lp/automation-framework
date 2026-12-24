namespace Upmc.Automation.Api.Authentication.OAuth;

/// <summary>
/// Represents the validation model for Azure authentication token requests.
/// </summary>
/// <remarks>
/// This class contains properties required for validating Azure authentication tokens,
/// including user credentials, client information, and authentication parameters.
/// </remarks>
internal class OAuthTokenValidation
{
    /// <summary>
    /// The username used for authentication.
    /// </summary>
    public string Username { get; set; }

    /// <summary>
    /// The password used for authentication.
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// The grant type used in authentication requests (password-based authentication).
    /// </summary>
    public string GrantType;

    /// <summary>
    /// The scope defining access permissions for the token request.
    /// </summary>
    public string Scope { get; set; }

    /// <summary>
    /// The client ID used to identify the application in Azure.
    /// </summary>
    public string ClientId { get; set; }

    /// <summary>
    /// The client secret used for application authentication.
    /// </summary>
    public string ClientSecret { get; set; }

    /// <summary>
    /// The response type specifying the desired output format (token-based authentication).
    /// </summary>
    public string ResponseType = "token";
}