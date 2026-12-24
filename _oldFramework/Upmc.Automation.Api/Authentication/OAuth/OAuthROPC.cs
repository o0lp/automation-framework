// ReSharper disable InconsistentNaming 
namespace Upmc.Automation.Api.Authentication.OAuth;

/// <summary>
/// Contains the configuration values required for OAuth resource owner password credential flows.
/// </summary>
public class OAuthROPC
{
    /// <summary>
    /// Gets or sets the base URL for the OAuth endpoint.
    /// </summary>
    public string BaseUrl { get; set; }

    /// <summary>
    /// Gets or sets the OAuth client identifier.
    /// </summary>
    public string ClientId { get; set; }

    /// <summary>
    /// Gets or sets the HTTP method used for the OAuth request.
    /// </summary>
    public Method Method { get; set; } = Method.Post;

    /// <summary>
    /// Gets or sets the user's password.
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// Gets or sets the name of the OAuth policy.
    /// </summary>
    public string PolicyName { get; set; }

    /// <summary>
    /// Gets or sets the prompt value included in the OAuth request.
    /// </summary>
    public string Prompt { get; set; }

    /// <summary>
    /// Gets or sets the redirect URI used by the OAuth flow.
    /// </summary>
    public string RedirectUri { get; set; }

    /// <summary>
    /// Gets or sets the OAuth scope requested by the client.
    /// </summary>
    public string Scope { get; set; }

    /// <summary>
    /// Gets or sets the tenant identifier for the OAuth authority.
    /// </summary>
    public string TenantId { get; set; }

    /// <summary>
    /// Gets or sets the user's username.
    /// </summary>
    public string UserName { get; set; }

    [Obsolete("This method is obsolete. Use GetOAuthTokenB2C instead.")]
    internal static async Task<OAuthTokenDetails> GetOAuthTokenROPC(
        OAuthROPC ropc,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        return await OAuthB2C.GetOAuthTokenB2C(ToOAuthB2C(ropc), suppressLogging, allowNullData, displayUrls);
    }

    [Obsolete("This method is obsolete. Use OAuthB2C.GetOAuthTokenAuthorizeB2C instead.")]
    internal static async Task<OAuthTokenDetails> GetOAuthTokenAuthorizeROPC(
        OAuthROPC ropc,
        OAuthQueryParamsType paramsType,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        return await OAuthB2C.GetOAuthTokenAuthorizeB2C(ToOAuthB2C(ropc), paramsType, suppressLogging, allowNullData, displayUrls);
    }

    [Obsolete("This method is obsolete. Use OAuthB2C.GetSelfAssertedB2C instead.")]
    internal static async Task<OAuthTokenDetails> GetSelfAssertedROPC(
        OAuthROPC ropc,
        OAuthQueryParamsType oAuthQueryParamsType,
        string stateProperties,
        Dictionary<string, string> headers,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true
        )
    {
        return await OAuthB2C.GetSelfAssertedB2C(ToOAuthB2C(ropc), oAuthQueryParamsType, stateProperties, headers, suppressLogging, allowNullData, displayUrls);
    }

    [Obsolete("This method is obsolete. Use OAuthB2C.GetSelfAssertedConfirmedB2C instead.")]
    internal static async Task<OAuthTokenDetails> GetSelfAssertedConfirmedROPC(
        OAuthROPC ropc,
        string stateProperties,
        Dictionary<string, string> headers,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        return await OAuthB2C.GetSelfAssertedConfirmedB2C(ToOAuthB2C(ropc), stateProperties, headers, suppressLogging, allowNullData, displayUrls);
    }

    [Obsolete("This method is obsolete. Use OAuthB2C.GetSamlpSsoAssertionsConsumerB2C instead.")]
    internal static async Task<OAuthTokenDetails> GetSamlpSsoAssertionsConsumerROPC(
        OAuthROPC ropc,
        string stateProperties,
        string samlResponse,
        List<string> cookies,
        string referer,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        return await OAuthB2C.GetSamlpSsoAssertionsConsumerB2C(
            ToOAuthB2C(ropc),
            stateProperties,
            samlResponse,
            cookies,
            referer,
            suppressLogging,
            allowNullData,
            displayUrls);
    }

    private static OAuthB2C ToOAuthB2C(OAuthROPC ropc)
    {
        return new OAuthB2C
        {
            BaseUrl = ropc.BaseUrl,
            ClientId = ropc.ClientId,
            UserName = ropc.UserName,
            Password = ropc.Password,
            Scope = ropc.Scope,
            RedirectUri = ropc.RedirectUri,
            Prompt = ropc.Prompt,
            TenantId = ropc.TenantId,
            PolicyName = ropc.PolicyName
        };
    }
}