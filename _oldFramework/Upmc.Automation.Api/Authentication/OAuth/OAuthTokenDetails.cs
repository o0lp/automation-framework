namespace Upmc.Automation.Api.Authentication.OAuth;

/// <summary>
/// Represents Azure authentication token information, including access, refresh, and ID tokens.
/// </summary>
public class OAuthTokenDetails
{
    /// <summary>
    /// The duration (in seconds) until the token expires.
    /// </summary>
    public int expires_in { get; set; }

    /// <summary>
    /// The duration, in seconds, for which the token remains valid beyond its initial expiration time.
    /// </summary>
    public int ext_expires_in { get; set; }

    /// <summary>
    /// The access token used for API authorization.
    /// </summary>
    public string access_token { get; set; }

    /// <summary>
    /// The ID token used for authentication.
    /// </summary>
    public string id_token { get; set; }

    /// <summary>
    /// The refresh token used to obtain a new access token.
    /// </summary>
    public string refresh_token { get; set; }

    /// <summary>
    /// The type of token issued by Azure.
    /// </summary>
    public string token_type { get; set; }

    /// <summary>
    /// the scope of the access token, indicating the permissions granted.
    /// </summary>
    public string html { get; set; }

    /// <summary>
    /// The cookie list for the OAuth request.
    /// </summary>
    public List<string> Cookies { get; set; }

    /// <summary>
    /// The final URL after successful authentication, which may be used for subsequent API calls or redirection.
    /// </summary>
    public string FinalUrl { get; set; }

    /// <summary>
    /// The absolute URI of the request, which can be used for logging or debugging purposes.
    /// </summary>
    public string AbsoluteUri { get; set; }

    /// <summary>
    /// Gets or sets the collection of HTTP headers to include with the request.
    /// </summary>
    /// <remarks>Header names are case-insensitive. Modifying this collection affects the headers sent with
    /// subsequent requests. Existing headers with the same name will be overwritten if a new value is
    /// assigned.</remarks>
    public Dictionary<string, string> Headers { get; set; }

    /// <summary>
    /// Gets or sets the response from the token request, which may include additional information such as status codes, error messages, or other relevant data returned by the authentication server.
    /// </summary>
    public Response<dynamic> Response { get; set; }
}