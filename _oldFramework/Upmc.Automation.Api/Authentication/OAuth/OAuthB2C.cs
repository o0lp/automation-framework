// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Authentication.OAuth;

/// <summary>
/// Provides OAuth 2.0 and Azure AD B2C authentication operations.
/// </summary>
public class OAuthB2C
{
    /// <summary>
    /// Gets or sets the Azure AD B2C base URL.
    /// </summary>
    public string BaseUrl { get; set; }

    /// <summary>
    /// Gets or sets the Azure AD B2C client ID.
    /// </summary>
    public string ClientId { get; set; }

    /// <summary>
    /// Gets or sets the HTTP method for the B2C request.
    /// </summary>
    public Method Method { get; set; } = Method.Post;

    /// <summary>
    /// Gets or sets the B2C user password.
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// Gets or sets the B2C policy name.
    /// </summary>
    public string PolicyName { get; set; }

    /// <summary>
    /// Gets or sets the Azure AD B2C prompt value.
    /// </summary>
    public string Prompt { get; set; }

    /// <summary>
    /// Gets or sets the Azure AD B2C redirect URI.
    /// </summary>
    public string RedirectUri { get; set; }

    /// <summary>
    /// Gets or sets the requested Azure AD B2C scope.
    /// </summary>
    public string Scope { get; set; }

    /// <summary>
    /// Gets or sets the B2C tenant ID.
    /// </summary>
    public string TenantId { get; set; }

    /// <summary>
    /// Gets or sets the Azure AD B2C username.
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// Requests an OAuth token using the Azure AD B2C password flow.
    /// </summary>
    /// <param name="b2c">The B2C configuration containing credentials, client ID, tenant ID, policy name, and scope.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - access_token: For API authorization
    /// - refresh_token: For obtaining new access tokens
    /// - id_token: Containing user identity claims
    /// - expires_in: Token expiration time
    /// </returns>
    /// <exception cref="TestException">Thrown if required parameters are missing or the token request fails.</exception>
    /// <remarks>
    /// This method constructs the standard OAuth 2.0 token endpoint URL for Azure AD B2C:
    /// /{tenantId}/oauth2/v2.0/token?p={policyName}
    /// The 'p' parameter specifies which B2C policy to execute during authentication.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> GetOAuthTokenB2C(
        OAuthB2C b2c,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        // Build the token endpoint URL with tenant ID and policy parameter
        var url = $"/{b2c.TenantId}/oauth2/v2.0/token?p={b2c.PolicyName}";

        // Build standard B2C password-flow query parameters.
        var queryParams = BuildQueryParams(b2c, OAuthQueryParamsType.StandardB2C);

        return await OAuthToken.GetOAuthToken(
            b2c.BaseUrl,
            url,
            queryParams,
            suppressLogging: suppressLogging,
            allowNullData: allowNullData,
            displayUrls: displayUrls);
    }

    /// <summary>
    /// Initiates the Azure AD B2C authorization flow.
    /// </summary>
    /// <param name="b2c">The B2C configuration containing credentials and policy details.</param>
    /// <param name="paramsType">The type of B2C query parameters to use. Defaults to AuthorizePasswordROPC if not specified.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - html: The HTML response from the authorization page with embedded security tokens (CSRF, state)
    /// - Cookies: Session cookies required for subsequent authentication steps
    /// - FinalUrl: The authorization endpoint URL
    /// </returns>
    /// <remarks>
    /// The authorize endpoint URL format for Azure AD B2C:
    /// /{tenantId}/{policyName}/oauth2/v2.0/authorize
    /// 
    /// This differs from the token endpoint by including the policy name in the path rather than as a query parameter.
    /// The response is typically HTML containing JavaScript with CSRF tokens and StateProperties needed for the next step.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> GetOAuthTokenAuthorizeB2C(
        OAuthB2C b2c,
        OAuthQueryParamsType paramsType,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        // Build the authorization endpoint URL with tenant ID and policy name in the path
        var url = $"/{b2c.TenantId}/{b2c.PolicyName}/oauth2/v2.0/authorize";

        // Build query parameters for the authorization request
        var queryParams = BuildQueryParams(b2c, paramsType);

        return await OAuthToken.GetOAuthToken(
            b2c.BaseUrl,
            url,
            queryParams,
            suppressLogging: suppressLogging,
            allowNullData: allowNullData,
            displayUrls: displayUrls);
    }

    /// <summary>
    /// Submits user input to an Azure AD B2C self-asserted page.
    /// </summary>
    /// <param name="b2c">The B2C configuration containing user credentials and authentication details.</param>
    /// <param name="oAuthQueryParamsType">The type of OAuth query parameters defining which self-assertion format to use (e.g., usernameOrEmail vs signInName).</param>
    /// <param name="stateProperties">The state properties extracted from the authorization response. This maintains the authentication flow context and prevents tampering.</param>
    /// <param name="headers">A dictionary of headers including CSRF token (x-csrf-token) and session cookies from the authorization step.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - Cookies: Updated session cookies to chain with the confirmation request
    /// - html: Response HTML which may contain validation errors or success indicators
    /// - FinalUrl: The self-asserted endpoint URL
    /// </returns>
    /// <remarks>
    /// The self-asserted endpoint URL format:
    /// /{tenantId}/{policyName}/SelfAsserted
    /// 
    /// This endpoint corresponds to the SelfAsserted technical profile in Azure AD B2C custom policies.
    /// The request must include StateProperties and CSRF token from the previous authorization step.
    /// Common parameter types include SelfAssertedUserNameOrEmail and SelfAssertedSignInName.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> GetSelfAssertedB2C(
        OAuthB2C b2c,
        OAuthQueryParamsType oAuthQueryParamsType,
        string stateProperties,
        Dictionary<string, string> headers,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true
        )
    {
        // Build the self-asserted endpoint URL
        var url = $"/{b2c.TenantId}/{b2c.PolicyName}/SelfAsserted";

        // Build query parameters specific to the self-asserted request type (includes credentials and state)
        var queryParams = BuildQueryParams(b2c, oAuthQueryParamsType, stateProperties);

        return await OAuthToken.GetOAuthToken(
            b2c.BaseUrl,
            url,
            queryParams,
            headers,
            suppressLogging: suppressLogging,
            allowNullData: allowNullData,
            displayUrls: displayUrls);
    }

    /// <summary>
    /// Confirms the Azure AD B2C self-asserted authentication flow.
    /// </summary>
    /// <param name="b2c">The B2C configuration used throughout the authentication flow.</param>
    /// <param name="stateProperties">The state properties tracking the authentication session across all steps.</param>
    /// <param name="headers">A dictionary of headers including CSRF token and the complete cookie chain from authorize + self-asserted steps.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - html: The final HTML response with the ID token embedded in a redirect URL (typically as a URL fragment: #id_token=...)
    /// - Cookies: Final session cookies
    /// - FinalUrl: The confirmation endpoint URL
    /// </returns>
    /// <remarks>
    /// The confirmation endpoint URL format:
    /// /{tenantId}/{policyName}/api/SelfAsserted/confirmed
    /// 
    /// This endpoint validates that all previous authentication steps were successful and issues tokens.
    /// The complete cookie chain from both authorization and self-asserted steps must be included.
    /// The response typically contains a JavaScript redirect with tokens in the URL fragment for security.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> GetSelfAssertedConfirmedB2C(
        OAuthB2C b2c,
        string stateProperties,
        Dictionary<string, string> headers,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        // Build the confirmation API endpoint URL
        var url = $"/{b2c.TenantId}/{b2c.PolicyName}/api/SelfAsserted/confirmed";

        // Build confirmation query parameters (includes StateProperties wrapped in 'tx' parameter)
        var queryParams = BuildQueryParams(b2c, OAuthQueryParamsType.SelfAssertedConfirmedB2C, stateProperties);

        return await OAuthToken.GetOAuthToken(
            b2c.BaseUrl,
            url,
            queryParams,
            headers,
            suppressLogging: suppressLogging,
            allowNullData: allowNullData,
            displayUrls: displayUrls);
    }

    /// <summary>
    /// Processes a SAML response from a federated identity provider.
    /// </summary>
    /// <param name="b2c">The B2C configuration containing policy and tenant information.</param>
    /// <param name="stateProperties">The state properties that correlate the SAML response with the original authentication request initiated by B2C.</param>
    /// <param name="samlResponse">The base64-encoded SAML response token from the external identity provider containing user assertions and authentication details.</param>
    /// <param name="cookies">The list of session cookies from previous authentication steps to maintain the B2C session.</param>
    /// <param name="referer">The referer URL (the page that initiated the SAML request), used by the endpoint for security validation.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - html: Response HTML with authentication results or token redirect
    /// - Cookies: Updated session cookies after SAML processing
    /// - FinalUrl: The SAML assertion consumer endpoint URL
    /// </returns>
    /// <remarks>
    /// The SAML assertion consumer endpoint URL format:
    /// /{tenantId}/{policyName}/samlp/sso/assertionconsumer
    /// 
    /// SAML federation flow:
    /// 1. B2C redirects user to external SAML IDP
    /// 2. User authenticates with external IDP
    /// 3. External IDP posts SAML response back to this B2C endpoint
    /// 4. B2C validates SAML token, transforms claims, and issues B2C tokens
    /// 
    /// The SAML response must be signed by the trusted IDP and contain valid assertions.
    /// StateProperties (sent as RelayState) ensures the response matches the original request.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> GetSamlpSsoAssertionsConsumerB2C(
        OAuthB2C b2c,
        string stateProperties,
        string samlResponse,
        List<string> cookies,
        string referer,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        // Build the SAML assertion consumer endpoint URL
        var url = $"/{b2c.TenantId}/{b2c.PolicyName}/samlp/sso/assertionconsumer";

        // Build query parameters with SAML response and RelayState (state properties)
        var queryParams = BuildQueryParams(b2c, OAuthQueryParamsType.SamlpSsoAssertionsConsumerB2C, stateProperties, samlResponse);

        // Prepare headers with referer and combined session cookies
        var headers = new Dictionary<string, string>
        {
            { "Referer", referer },
            { "Cookie", string.Join("; ", cookies) }
        };

        return await OAuthToken.GetOAuthToken(
            b2c.BaseUrl,
            url,
            queryParams,
            headers,
            suppressLogging: suppressLogging,
            allowNullData: allowNullData,
            displayUrls: displayUrls);
    }

    /// <summary>
    /// Builds query parameters for the specified Azure AD B2C flow.
    /// </summary>
    /// <param name="b2c">The B2C configuration containing credentials and OAuth settings.</param>
    /// <param name="queryParams">The type of query parameters to build, determining which OAuth flow or step to execute.</param>
    /// <param name="stateProperties">Optional state properties for multi-step flows (SelfAsserted, Confirmed, SAML). Maintains session continuity and prevents CSRF attacks.</param>
    /// <param name="samlResponse">Optional SAML response token for SAML federation flows. Base64-encoded XML assertion from external IDP.</param>
    /// <returns>A dictionary of query parameters formatted as key-value pairs to be sent in the OAuth request body or URL.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an unknown or unsupported query parameter type is specified.</exception>
    /// <remarks>
    /// Query Parameter Types:
    /// - StandardB2C: Direct B2C username/password exchange for tokens
    /// - AuthorizePasswordB2C: B2C authorization with credentials
    /// - AuthorizeDefaultNonceB2C: B2C authorization with nonce for replay protection
    /// - SelfAssertedUserNameOrEmailB2C: Self-asserted page using "usernameOrEmail" field
    /// - SelfAssertedSignInNameB2C: Self-asserted page using "signInName" field
    /// - SelfAssertedConfirmedB2C: Confirmation step after self-assertion
    /// - SamlpSsoAssertionsConsumerB2C: B2C SAML token processing
    /// - Default: Empty parameter set for custom scenarios
    /// </remarks>
    private static Dictionary<string, string> BuildQueryParams(
        OAuthB2C b2c,
        OAuthQueryParamsType queryParams,
        string stateProperties = null,
        string samlResponse = null)
    {
        return queryParams switch
        {
            // Standard B2C password flow: Direct token endpoint request with username and password
            // Used for simple authentication scenarios where tokens are issued immediately
            OAuthQueryParamsType.StandardROPC or OAuthQueryParamsType.StandardB2C => new Dictionary<string, string>
            {
                { "grant_type", "password" },                  // OAuth 2.0 password grant type
                { "scope", b2c.Scope },                        // Requested permissions/scopes
                { "client_id", b2c.ClientId },                // Application identifier
                { "username", b2c.UserName },                 // User's login identifier
                { "password", b2c.Password },                 // User's password (security risk - test only!)
                { "response_type", "token id_token" }          // Request both access and ID tokens
            },

            // Authorization endpoint with password: Initiates multi-step B2C flow
            // Used when B2C policy requires self-asserted pages or additional validation
            OAuthQueryParamsType.AuthorizePasswordROPC or OAuthQueryParamsType.AuthorizePasswordB2C => new Dictionary<string, string>
            {
                { "grant_type", "password" },                  // Password grant type
                { "scope", b2c.Scope },                        // Requested scopes
                { "client_id", b2c.ClientId },                // Application identifier
                { "username", b2c.UserName },                 // User's login identifier
                { "password", b2c.Password },                 // User's password
                { "response_type", "id_token" },               // Request ID token only (access token comes later)
                { "redirect_uri", b2c.RedirectUri },          // Where to send the response
                { "prompt", b2c.Prompt }                      // User interaction preference (login, none, consent)
            },

            // Authorization with nonce: Enhanced security with replay protection
            // Nonce is a random value that prevents token replay attacks
            OAuthQueryParamsType.AuthorizeDefaultNonceROPC or OAuthQueryParamsType.AuthorizeDefaultNonceB2C => new Dictionary<string, string>
            {
                { "client_id", b2c.ClientId },                // Application identifier
                { "redirect_uri", b2c.RedirectUri },          // Callback URL
                { "response_type", "id_token" },               // Request ID token
                { "scope", b2c.Scope },                        // Requested scopes
                { "nonce", "defaultNonce" },                   // Replay protection token (should be random in production)
                { "prompt", b2c.Prompt }                      // User interaction preference
            },

            // Self-asserted page with "usernameOrEmail" field name
            // Used in B2C policies where the login field accepts either username or email
            OAuthQueryParamsType.SelfAssertedUserNameOrEmail or OAuthQueryParamsType.SelfAssertedUserNameOrEmailB2C => new Dictionary<string, string>
            {
                { "StateProperties", stateProperties },        // Flow state from authorization step
                { "usernameOrEmail", b2c.UserName },          // Combined username/email field
                { "password", b2c.Password },                 // User's password
                { "request_type", "RESPONSE" }                 // Indicates this is a form submission response
            },

            // Self-asserted page with "signInName" field name
            // Used in B2C policies where the login field is specifically named "signInName"
            OAuthQueryParamsType.SelfAssertedSignInName or OAuthQueryParamsType.SelfAssertedSignInNameB2C => new Dictionary<string, string>
            {
                { "StateProperties", stateProperties },        // Flow state from authorization step
                { "signInName", b2c.UserName },               // Sign-in identifier field
                { "password", b2c.Password },                 // User's password
                { "request_type", "RESPONSE" }                 // Form submission indicator
            },

            // Confirmation step: Validates self-assertion and issues tokens
            // Final step in multi-step B2C flow after user input validation
            OAuthQueryParamsType.SelfAssertedConfirmed or OAuthQueryParamsType.SelfAssertedConfirmedB2C => new Dictionary<string, string>
            {
                { "tx", $"StateProperties={stateProperties}" } // Transaction/state parameter for confirmation
            },

            // SAML assertion consumer: Processes SAML tokens from federated IDPs
            // Used when B2C federates with external SAML-based identity providers
            OAuthQueryParamsType.SamlpSsoAssertionsConsumerROPC or OAuthQueryParamsType.SamlpSsoAssertionsConsumerB2C => new Dictionary<string, string>
            {
                { "RelayState", $"StateProperties={stateProperties}" }, // SAML relay state (correlates request/response)
                { "SAMLResponse", samlResponse }                         // Base64-encoded SAML assertion from IDP
            },

            // Unknown type: Throw exception to catch configuration errors early
            _ => throw new ArgumentOutOfRangeException(nameof(queryParams), queryParams, "Unknown OAuth query params type")
        };
    }
}