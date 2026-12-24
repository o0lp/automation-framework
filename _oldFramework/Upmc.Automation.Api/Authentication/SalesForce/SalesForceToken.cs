#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Authentication.OAuth;
using Upmc.Automation.Domain.Totp;

// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Authentication.SalesForce;

/// <summary>
/// Provides Salesforce-specific OAuth and SAML authentication methods for acquiring tokens and managing authentication flows.
/// This class handles the complex multi-step authentication process required when integrating Salesforce with Azure AD B2C
/// through SAML federation, which involves coordinating between multiple endpoints across Salesforce IDP and B2C trust frameworks.
/// </summary>
/// <remarks>
/// Salesforce Authentication Architecture:
/// This implementation supports Salesforce authentication in scenarios where:
/// - Salesforce acts as a SAML Identity Provider (IDP)
/// - Azure AD B2C acts as a SAML Service Provider (SP) consuming Salesforce assertions
/// - Multi-step flow involves SAML requests/responses, cookies, and state management
/// 
/// Authentication Flow Overview (6 steps):
/// 1. Azure B2C Authorization: Initiate OAuth flow and receive SAML request
/// 2. Salesforce IDP Endpoint: POST SAML request to Salesforce IDP
/// 3. Salesforce Start URL: Navigate to authentication entry point
/// 4. Salesforce Login: Submit user credentials (ROPC-style)
/// 5. Salesforce IDP Login: Retrieve SAML response with user assertions
/// 6. Azure B2C Token Endpoint: Exchange SAML response for B2C ID token
/// 
/// Use Cases:
/// - Automated testing of Salesforce-integrated applications
/// - Integration testing for SAML federation between Salesforce and Azure AD B2C
/// - Programmatic authentication for Salesforce-connected services
/// - DevOps pipelines requiring Salesforce token acquisition
/// 
/// Security Considerations:
/// - Uses ROPC-style authentication (username/password) - test environments only
/// - Handles sensitive SAML tokens and cookies across multiple requests
/// - Maintains session state through cookie chaining
/// - All authentication traffic should use HTTPS
/// 
/// Dependencies:
/// - Requires Salesforce IDP configuration
/// - Requires Azure AD B2C trust framework policy configured for SAML federation
/// - Requires proper SAML metadata exchange between Salesforce and B2C
/// </remarks>
public class SalesForceToken
{
    /// <summary>
    /// Core internal method for executing Salesforce OAuth and SAML authentication requests.
    /// This is the Salesforce-specific equivalent of <see cref="OAuthToken.GetOAuthToken"/>, handling HTTP communication,
    /// response parsing, cookie management, and special Salesforce response formats.
    /// </summary>
    /// <param name="baseUri">The base URI of the Salesforce service (e.g., https://login.salesforce.com or https://your-org.my.salesforce.com).</param>
    /// <param name="url">The relative URL path for the Salesforce endpoint (e.g., /idp/login, /idp/endpoint/HttpPost).</param>
    /// <param name="queryParams">A dictionary of parameters to include in the request body (sent as application/x-www-form-urlencoded). Keys and values are URL-encoded automatically.</param>
    /// <param name="headers">Optional HTTP headers to include in the request (e.g., Cookie, Referer). If null, no additional headers are sent.</param>
    /// <param name="method">The HTTP method to use (GET or POST). Defaults to POST for most Salesforce authentication endpoints.</param>
    /// <param name="content">Optional additional content dictionary for specialized request scenarios. Typically null for standard authentication flows.</param>
    /// <param name="allowAutoRedirects">Whether to automatically follow HTTP redirects. Set false to capture redirect responses for manual processing.</param>
    /// <param name="cookieContainer">Optional shared cookie storage for form POST requests, including intermediate redirects.</param>
    /// <returns>
    /// A dynamic object that may contain:
    /// - For JSON token responses: Deserialized token data
    /// - For HTML responses (SAML pages): OAuthTokenDetails with HTML content and cookies
    /// - For binary-encoded responses: Decoded UTF-8 string (Salesforce-specific encoding)
    /// - For redirects: OAuthTokenDetails with cookies, final URL, and headers
    /// The dynamic return type accommodates various Salesforce response formats.
    /// </returns>
    /// <exception cref="TestException">
    /// Thrown when:
    /// - The response content is empty
    /// - The response indicates an authentication error
    /// - The HTTP status code indicates failure (4xx, 5xx)
    /// Exception includes detailed error information: content, URL, and request parameters.
    /// </exception>
    /// <remarks>
    /// Response Type Handling:
    /// 1. **Binary-encoded response**: Salesforce sometimes returns binary-encoded data (8-bit chunks)
    ///    - Decoded from base-2 binary to UTF-8 text
    ///    - Typically used for certain token or state data
    /// 2. **HTML response**: SAML pages, login forms, redirect pages
    ///    - Returned as OAuthTokenDetails with HTML for parsing (SAML tokens, state properties)
    /// 3. **JSON success response**: {"status":"200"}
    ///    - Returned as OAuthTokenDetails with cookies and URL information
    /// 4. **Error responses**: Any response containing "error"
    ///    - Triggers detailed exception with full context
    /// 
    /// Cookie Management:
    /// Cookies are extracted from response headers and included in return value for cookie chaining.
    /// This is critical for maintaining Salesforce session state across multi-step authentication.
    /// 
    /// Security:
    /// Logging is suppressed to avoid exposing credentials in logs.
    /// URLs are displayed for debugging authentication flow issues.
    /// </remarks>
    public static async Task<dynamic> GetSalesforceToken(
        string baseUri,
        string url,
        Dictionary<string, string> queryParams,
        Dictionary<string, string>? headers = null,
        Method method = Method.Post,
        Dictionary<string, string>? content = null,
        bool allowAutoRedirects = true,
        CookieContainer? cookieContainer = null
    )
    {
        // Initialize headers to empty dictionary if not provided
        headers ??= [];

        // Execute HTTP request to Salesforce endpoint with specified parameters
        // GET requests use QueryString parameters (appended to URL) so they route through the JsonApiClient
        // path in SendRequest, which honours request.Method correctly.
        // POST requests use RequestBody (form-url-encoded) which routes through the HttpClient path.
        var requestParameters = method == Method.Get
            ? queryParams
                .Select(kvp => new Parameter { Name = kvp.Key, Value = kvp.Value, ParameterType = ParameterType.QueryString })
                .ToList()
            : (List<Parameter>)
            [
                new Parameter
                {
                    Name = "application/x-www-form-urlencoded",
                    Value = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}")),
                    ParameterType = ParameterType.RequestBody
                }
            ];

        var salesForceResponse = await new ServiceRequest
        {
            BaseUrl = baseUri,
            Route = url,
            Method = method,
            Headers = headers,
            RequestParameters = requestParameters,
            Content = content,
            AllowAutoRedirect = allowAutoRedirects,
            CookieContainer = cookieContainer
        }.Execute<dynamic> (
            suppressLogging: true, // Suppress logging to protect credentials
            allowNullData: true, // Allow null response data for certain endpoints
            displayUrls: cookieContainer == null); // Display URLs for debugging authentication flow

        if (cookieContainer != null && (!salesForceResponse.Result.Response.IsSuccessStatusCode
            || string.IsNullOrWhiteSpace(salesForceResponse.Content)))
        {
            throw new TestException($"Salesforce login request failed: HTTP {(int)salesForceResponse.Result.Response.StatusCode}. Expected a successful response with content.");
        }

        // Process successful HTTP responses (200 OK)
        if (salesForceResponse.Result.Response.IsSuccessStatusCode)
        {
            // Extract cookies from response headers for session management
            var responseHeaders = salesForceResponse.Result.Response.Headers
                  .Select(h => new KeyValuePair<string, IEnumerable<string>>(h.Key, h.Value))
                  .ToList();
            var cookies = cookieContainer == null
                ? responseHeaders.FilterAndTruncateValues()
                : cookieContainer.GetCookies(new Uri(baseUri)).Cast<Cookie>()
                    .Select(cookie => $"{cookie.Name}={cookie.Value}").ToList();

            // Validate that response has content
            if (salesForceResponse.Content.IsNullOrEmpty())
            {
                throw new TestException(salesForceResponse.GetJsonFromModel());
            }

            // Case 1: Binary-encoded response (Salesforce-specific encoding)
            // Check that response is NOT HTML and NOT an error
            if (!salesForceResponse.Content.Contains("html", StringComparison.OrdinalIgnoreCase) && !salesForceResponse.Content.Contains("error", StringComparison.OrdinalIgnoreCase))
            {
                // Decode binary response: Salesforce sometimes returns data as 8-bit binary chunks
                // Convert each 8-character binary string (e.g., "01000001") to a byte
                var byteList = new List<byte>();
                for (var i = 0; i < salesForceResponse.Content.Length; i += 8)
                {
                    // Convert each 8-bit chunk to a byte using base 2
                    byteList.Add(Convert.ToByte(salesForceResponse.Content.Substring(i, 8), 2));
                }
                // Convert byte array to UTF-8 string
                var result = Encoding.UTF8.GetString(byteList.ToArray());

                return result;
            }

            // Case 2: Success status response (200 OK confirmation)
            if (salesForceResponse.Content.Equals("{\"status\":\"200\"}", StringComparison.OrdinalIgnoreCase))
            {
                return new OAuthTokenDetails
                {
                    Cookies = cookies,
                    FinalUrl = salesForceResponse.FinalUrl,
                    AbsoluteUri = salesForceResponse.HttpResponseMessage.RequestMessage?.RequestUri?.AbsoluteUri,
                    Headers = salesForceResponse.Headers,
                    Response = salesForceResponse
                };
            }

            // Case 3: HTML response (SAML pages, login forms, redirect pages)
            // These contain SAML tokens, state properties, or form data that needs parsing
            if (salesForceResponse.Content.Contains("html", StringComparison.OrdinalIgnoreCase))
            {
                return new OAuthTokenDetails
                {
                    html = salesForceResponse.Content,
                    Cookies = cookies,
                    FinalUrl = salesForceResponse.FinalUrl,
                    AbsoluteUri = salesForceResponse.HttpResponseMessage.RequestMessage?.RequestUri?.AbsoluteUri,
                    Headers = salesForceResponse.Headers,
                    Response = salesForceResponse
                };
            }

            // Case 4: Unexpected response format - throw detailed error
            var errorMessage = new StringBuilder()
                .AppendLine($"STATUS CODE: {salesForceResponse.Result.Response.StatusCode}")
                .AppendLine($"REASON: {salesForceResponse.Result.Response.ReasonPhrase}")
                .AppendLine($"BASE URI: {baseUri}")
                .AppendLine($"ROUTE: {url}")
                .AppendLine($"URL: {method} - {salesForceResponse.FinalUrl}")
                .AppendLine($"CONTENT: {salesForceResponse.Content}")
                .AppendLine($"PARAMETERS: {salesForceResponse.ServiceRequest.RequestParameters.GetJsonFromModel()}");

            throw new TestException(errorMessage.ToString());
        } else
        {
            // HTTP error response (4xx or 5xx status codes)
            // Provide detailed error information for troubleshooting Salesforce authentication issues
            var errorMessage = new StringBuilder()
                .AppendLine($"STATUS CODE: {salesForceResponse.Result.Response.StatusCode}")
                .AppendLine($"REASON: {salesForceResponse.Result.Response.ReasonPhrase}")
                .AppendLine($"BASE URI: {baseUri}")
                .AppendLine($"ROUTE: {url}")
                .AppendLine($"URL: {method} - {salesForceResponse.FinalUrl}")
                .AppendLine($"CONTENT: {salesForceResponse.Content}")
                .AppendLine($"PARAMETERS: {salesForceResponse.ServiceRequest.RequestParameters.GetJsonFromModel()}");

            throw new TestException(errorMessage.ToString());
        }
    }

    /// <summary>
    /// Retrieves an ID token from Salesforce using a complex multi-step SAML federation flow.
    /// This is the primary public entry point for Salesforce authentication, orchestrating the complete
    /// 6-step authentication process involving Salesforce IDP, Azure AD B2C, and SAML token exchange.
    /// </summary>
    /// <param name="b2c">Optional Salesforce B2C configuration containing user credentials and Salesforce-specific settings. If null, default settings from SalesForceSettings are used.</param>
    /// <param name="trustb2c">Optional Azure AD B2C trust framework configuration for the final token exchange. If null, default trust framework settings are used.</param>
    /// <param name="employerPlaceType">The default Employer Place configuration to use when <paramref name="b2c"/> is null. Defaults to ACA.</param>
    /// <returns>
    /// The ID token as a JWT string containing user identity claims from both Salesforce and Azure AD B2C.
    /// This token can be used to authenticate with applications that trust the B2C tenant.
    /// </returns>
    /// <remarks>
    /// Two-Configuration Approach:
    /// - **b2c**: Salesforce-side configuration (credentials, Salesforce endpoints, B2C policy initiating SAML request)
    /// - **trustb2c**: B2C trust framework configuration (for consuming SAML response and issuing B2C tokens)
    /// 
    /// Authentication Architecture:
    /// 1. Salesforce acts as the Identity Provider (IDP) - validates user credentials
    /// 2. Azure AD B2C acts as the Service Provider (SP) - consumes SAML assertions and issues OAuth tokens
    /// 3. SAML 2.0 protocol bridges the two systems
    /// 
    /// Default Configuration Sources:
    /// - Salesforce settings: SalesForceSettings.SALES_FORCE_OAUTH_ROPC_*
    /// - Trust framework settings: SalesForceSettings.TRUST_FRAMEWORK_OAUTH_ROPC_*
    /// 
    /// Use Cases:
    /// - Automated testing of Salesforce-integrated applications
    /// - CI/CD pipelines requiring Salesforce authentication
    /// - Integration testing for SAML federation scenarios
    /// 
    /// Security Note:
    /// This method uses ROPC-style authentication (username/password) and should only be used in test environments.
    /// </remarks>
    public static async Task<string> GetIdToken(
        OAuthB2C? b2c = null,
        OAuthB2C? trustb2c = null,
        EmployerPlaceType employerPlaceType = EmployerPlaceType.Aca)
    {
        // Initialize Salesforce B2C configuration with default settings if not provided
        b2c ??= CreateEmployerPlaceB2CSettings(employerPlaceType);

        // Initialize trust framework ROPC configuration for B2C SAML consumer endpoint
        trustb2c ??= new OAuthB2C
        {
            BaseUrl = SalesForceSettings.TRUST_FRAMEWORK_OAUTH_B2C_BASE_URL,
            TenantId = SalesForceSettings.TRUST_FRAMEWORK_OAUTH_B2C_TENANT_ID,
            PolicyName = SalesForceSettings.TRUST_FRAMEWORK_OAUTH_B2C_POLICY_NAME
        };

        // Execute the complete 6-step Salesforce login flow
        return await RunSalesForceLogin(b2c, trustb2c);
    }

    /// <summary>
    /// Creates the OAuth B2C settings for an Employer Place instance.
    /// </summary>
    /// <param name="employerPlaceType">The Employer Place type used to select the OAuth B2C settings.</param>
    /// <returns>The OAuth B2C settings configured for the specified Employer Place type.</returns>
    public static OAuthB2C CreateEmployerPlaceB2CSettings(EmployerPlaceType employerPlaceType)
    {
        if (employerPlaceType == EmployerPlaceType.Muw)
        {
            return new OAuthB2C
            {
                ClientId = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_CLIENT_ID,
                Password = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_PASSWORD,
                RedirectUri = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_REDIRECT_URL,
                PolicyName = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_POLICY_NAME,
                BaseUrl = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_BASE_URL,
                UserName = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_USERNAME,
                TenantId = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_TENANT_ID,
                Prompt = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_PROMPT,
                Scope = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_SCOPE,
                Method = Method.Get
            };
        }

        return new OAuthB2C
        {
            ClientId = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_CLIENT_ID,
            Password = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_PASSWORD,
            RedirectUri = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_REDIRECT_URL,
            PolicyName = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_POLICY_NAME,
            BaseUrl = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_BASE_URL,
            UserName = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_USERNAME,
            TenantId = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_TENANT_ID,
            Prompt = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_PROMPT,
            Scope = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_SCOPE,
            Method = Method.Get
        };
    }

    /// <summary>
    /// Runs Steps 1–4 of the Salesforce SAML flow and returns the session cookies from Step 4.
    /// </summary>
    /// <remarks>
    /// The returned cookies include the <c>sid</c> needed to authenticate a Playwright browser context.
    /// This is a subset of the full <see cref="GetIdToken"/> flow, stopping after user credentials are
    /// submitted to Salesforce and the authenticated session cookies are established.
    ///
    /// Steps executed:
    /// 1. Azure AD B2C Authorization — obtain <c>StateProperties</c> and <c>SAMLRequest</c> from the HTML response.
    /// 2. POST SAMLRequest to Salesforce IDP — extract <c>app</c>, <c>inResponseTo</c>, and <c>startUrl</c> from the redirect.
    /// 3. GET Salesforce start URL — establish Salesforce session context.
    /// 4. POST user credentials to Salesforce and complete a TOTP challenge when required.
    /// </remarks>
    /// <param name="b2c">Optional Salesforce B2C configuration containing user credentials and B2C policy information.</param>
    /// <param name="employerPlaceType">The default Employer Place configuration to use when <paramref name="b2c"/> is null. Defaults to ACA.</param>
    /// <returns>
    /// The list of Salesforce session cookies returned by Step 4, including the <c>sid</c> session identifier.
    /// </returns>
    public static async Task<List<string>> GetSalesforceSidCookies(OAuthB2C? b2c = null, EmployerPlaceType employerPlaceType = EmployerPlaceType.Aca)
    {
        // Validate that SALES_FORCE_BASE_URL is configured before attempting the Salesforce IDP request.
        if (string.IsNullOrWhiteSpace(SalesForceSettings.SALES_FORCE_BASE_URL))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 2 FAILED: SalesForceSettings.SALES_FORCE_BASE_URL is null or empty.")
                    .AppendLine("The Salesforce base URL must be configured before the IDP request can be made.")
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- SALES_FORCE_BASE_URL is missing or not set in your .runsettings file")
                    .AppendLine("- The setting was not loaded from the environment or configuration source")
                    .AppendLine()
                    .AppendLine("Resolution:")
                    .AppendLine("- Ensure SALES_FORCE_BASE_URL is defined in your .runsettings file")
                    .AppendLine("- Example value: https://login.salesforce.com")
                    .ToString());
        }
        // Initialize Salesforce B2C configuration with default settings if not provided
        b2c ??= CreateEmployerPlaceB2CSettings(employerPlaceType);

        // Step 1 — B2C authorize: get StateProperties and SAMLRequest from the HTML response.
        var step1 = await OAuthB2C.GetOAuthTokenAuthorizeB2C(b2c, OAuthQueryParamsType.AuthorizeDefaultNonceROPC);
        var stateProperties = step1.html.Between("StateProperties=", "'/></div>", 0);
        var samlRequest = step1.html.Between("SAMLRequest' value='", "'/><input", 0);

        // Step 2 — POST SAMLRequest to Salesforce IDP; extract app, inResponseTo, and startUrl.
        var step2 = await RunIdpEndpointHttpPost(SalesForceSettings.SALES_FORCE_BASE_URL, stateProperties, samlRequest);
        var idpIndex = step2.AbsoluteUri?.IndexOf("/idp/", StringComparison.Ordinal) ?? -1;
        var startUrl = idpIndex >= 0 ? step2.AbsoluteUri![idpIndex..] : string.Empty;

        // Step 3 — GET Salesforce start URL to establish session context.
        await RunSalesForce(startUrl, step2.AbsoluteUri!);

        // Step 4 — POST credentials and complete TOTP verification when required.
        var step4 = await RunSalesForcePassword(b2c, startUrl);
        return step4.Cookies.Any(cookie => cookie.StartsWith("sid=",
            StringComparison.OrdinalIgnoreCase))
            ? step4.Cookies
            : throw new TestException(
                "STEP 4 FAILED: Salesforce did not establish an authenticated sid session. Login may require another verification method.");
    }

    /// <summary>
    /// Orchestrates the complete 6-step SAML-based authentication flow between Azure AD B2C and Salesforce IDP.
    /// This method coordinates multiple HTTP requests across different systems to exchange user credentials for a B2C ID token.
    /// </summary>
    /// <param name="b2c">The Salesforce B2C configuration containing user credentials and B2C policy information for initiating the SAML request.</param>
    /// <param name="trustb2c">The Azure AD B2C trust framework configuration for consuming the SAML response and issuing the final ID token.</param>
    /// <returns>The ID token as a JWT string from Azure AD B2C, containing user claims validated by Salesforce.</returns>
    /// <remarks>
    /// Complete Authentication Flow:
    /// 
    /// Step 1: Initiate SAML Request at Azure AD B2C
    ///   - Endpoint: B2C authorize endpoint (/{tenantId}/{policyName}/oauth2/v2.0/authorize)
    ///   - Method: GET with OAuth parameters and nonce
    ///   - Receives: HTML page with embedded StateProperties and SAMLRequest
    ///   - Purpose: B2C acts as SAML Service Provider (SP) and generates SAML AuthnRequest for Salesforce IDP
    /// 
    /// Step 2: POST SAML Request to Salesforce IDP Endpoint
    ///   - Endpoint: Salesforce /idp/endpoint/HttpPost
    ///   - Method: POST with SAMLRequest and RelayState (StateProperties)
    ///   - Redirects to: Salesforce /idp/login endpoint
    ///   - Receives: Redirect URL containing 'app' and 'InResponseTo' parameters
    ///   - Purpose: Salesforce IDP receives and processes the SAML authentication request
    /// 
    /// Step 3: Access Salesforce Start URL
    ///   - Endpoint: Salesforce root with 'ec' and 'startURL' parameters
    ///   - Method: GET
    ///   - Purpose: Establish Salesforce session context for authentication
    /// 
    /// Step 4: Submit Salesforce Credentials
    ///   - Endpoint: Salesforce root with extensive login parameters
    ///   - Method: POST with username and password
    ///   - Receives: Session cookies establishing authenticated Salesforce session
    ///   - Purpose: Authenticate user against Salesforce user database
    /// 
    /// Step 5: Retrieve SAML Response from Salesforce IDP
    ///   - Endpoint: Salesforce /idp/login
    ///   - Method: GET with app, RelayState, binding, InResponseTo, and session cookies
    ///   - Receives: HTML page with embedded SAMLResponse containing user assertions
    ///   - Purpose: Salesforce IDP generates SAML response with authenticated user claims
    /// 
    /// Step 6: Exchange SAML Response for B2C ID Token
    ///   - Endpoint: B2C SAML assertion consumer (/{tenantId}/{policyName}/samlp/sso/assertionconsumer)
    ///   - Method: POST with SAMLResponse and RelayState
    ///   - Receives: HTML redirect with ID token in URL fragment (#id_token=...)
    ///   - Purpose: B2C validates SAML assertion, transforms claims, and issues OAuth ID token
    /// 
    /// Key Artifacts:
    /// - **StateProperties**: Session state maintained across B2C and Salesforce (prevents CSRF)
    /// - **SAMLRequest**: SAML authentication request from B2C to Salesforce
    /// - **SAMLResponse**: SAML assertion from Salesforce back to B2C with user claims
    /// - **InResponseTo**: Correlation ID linking SAML response to original request
    /// - **Cookies**: Salesforce session cookies maintaining authenticated state
    /// 
    /// SAML Protocol:
    /// - Follows SAML 2.0 Web Browser SSO Profile
    /// - Uses HTTP-POST binding for SAML message exchange
    /// - RelayState maintains state across requests (carries StateProperties)
    /// - InResponseTo ensures response matches original request (prevents replay attacks)
    /// </remarks>
    private static async Task<string> RunSalesForceLogin(OAuthB2C b2c, OAuthB2C trustb2c)
    {
        // ═══════════════════════════════════════════════════════════════════════════════
        // STEP 1: Azure AD B2C Authorization - Initiate SAML Request
        // ═══════════════════════════════════════════════════════════════════════════════
        // Endpoint: /{tenantId}/{policyName}/oauth2/v2.0/authorize
        // Purpose: B2C generates SAML AuthnRequest to send to Salesforce IDP
        // Returns: HTML with embedded StateProperties and SAMLRequest

        var oAuthSalesForceSignInResponseStep1 = await OAuthB2C.GetOAuthTokenAuthorizeB2C(b2c, OAuthQueryParamsType.AuthorizeDefaultNonceROPC);

        // Extract StateProperties from HTML response (used as SAML RelayState throughout flow)
        // StateProperties maintains session state and prevents CSRF attacks
        var stateProperties = oAuthSalesForceSignInResponseStep1.html.Between("StateProperties=", "'/></div>", 0);

        // Extract SAMLRequest from HTML response (SAML authentication request to send to Salesforce)
        // This is a base64-encoded SAML AuthnRequest XML document
        var samlRequest = oAuthSalesForceSignInResponseStep1.html.Between("SAMLRequest' value='", "'/><input", 0);

        // ═══════════════════════════════════════════════════════════════════════════════
        // STEP 2: Salesforce IDP Endpoint - POST SAML Request
        // ═══════════════════════════════════════════════════════════════════════════════
        // Endpoint: /idp/endpoint/HttpPost
        // Purpose: Submit SAML AuthnRequest to Salesforce IDP for processing
        // Redirects to: /idp/login with 'app' and 'inresponseto' parameters

        var idpEndpointHttpPostLoginResponseStep2 = await RunIdpEndpointHttpPost(SalesForceSettings.SALES_FORCE_BASE_URL, stateProperties, samlRequest);

        // Extract 'app' parameter from redirect URL (Salesforce application identifier)
        var app = idpEndpointHttpPostLoginResponseStep2.FinalUrl.Between("app=", "&RelayState", 0);
        if (string.IsNullOrWhiteSpace(app))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 2 FAILED: Unable to extract 'app' parameter from Salesforce IDP redirect URL.")
                    .AppendLine("Expected to find text between 'app=' and '&RelayState'.")
                    .Append("Final URL: ")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.FinalUrl)
                    .Append("Absolute URI: ")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.AbsoluteUri)
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- Salesforce IDP endpoint did not process the SAML request correctly")
                    .AppendLine("- The redirect URL format is different than expected")
                    .AppendLine("- Salesforce connected app configuration is incorrect")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.Response.GetJsonFromModel())
                    .ToString());
        }

        // Extract 'InResponseTo' from redirect URL (correlation ID for SAML response)
        // This links the SAML response back to the original SAML request
        var inResponseTo = idpEndpointHttpPostLoginResponseStep2.FinalUrl.Between("inresponseto=", "?SAMLRequest", 0);
        if (string.IsNullOrWhiteSpace(inResponseTo))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine(
                        "STEP 2 FAILED: Unable to extract 'InResponseTo' correlation ID from Salesforce IDP redirect URL.")
                    .AppendLine("Expected to find text between 'inresponseto=' and '?SAMLRequest'.")
                    .AppendLine("Final URL: ")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.FinalUrl)
                    .AppendLine("Absolute URI: ")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.AbsoluteUri)
                    .AppendLine("This usually indicates:")
                    .AppendLine("- Salesforce IDP did not include the correlation ID in the redirect")
                    .AppendLine("- The SAML request was not properly processed")
                    .AppendLine("- URL format has changed")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.Response.GetJsonFromModel())
                    .ToString());
        }

        // Extract the start URL path from the absolute URI (entry point for Salesforce authentication)
        var idpIndex = idpEndpointHttpPostLoginResponseStep2.AbsoluteUri?.IndexOf("/idp/", StringComparison.Ordinal) ?? -1;
        if (idpIndex == -1)
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 2 FAILED: Unable to locate '/idp/' path in Salesforce redirect absolute URI.")
                    .AppendLine("Absolute URI: ")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.AbsoluteUri ?? "NULL")
                    .AppendLine("This usually indicates:")
                    .AppendLine("- Salesforce redirected to an unexpected URL")
                    .AppendLine("- The IDP endpoint response format has changed")
                    .AppendLine("- Salesforce configuration is incorrect")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.Response.GetJsonFromModel())
                    .ToString());
        }
        var startUrl = idpEndpointHttpPostLoginResponseStep2.AbsoluteUri![idpIndex..];
        if (string.IsNullOrWhiteSpace(startUrl))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 2 FAILED: Start URL extracted from absolute URI is null or empty.")
                    .AppendLine("Absolute URI: ")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.AbsoluteUri)
                    .AppendLine("IDP Index: ")
                    .AppendLine(idpIndex.ToString())
                    .AppendLine("This is an unexpected error in URL parsing.")
                    .AppendLine(idpEndpointHttpPostLoginResponseStep2.Response.GetJsonFromModel())
                    .ToString());
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // STEP 3: Salesforce Start URL - Establish Session Context
        // ═══════════════════════════════════════════════════════════════════════════════
        // Endpoint: / with 'ec=302' and 'startURL' parameters
        // Purpose: Navigate to Salesforce authentication entry point

        var step3Response = await RunSalesForce(startUrl, idpEndpointHttpPostLoginResponseStep2.AbsoluteUri);

        // Validate that Step 3 populated the hidden startURL field in the Salesforce login form.
        // A missing or empty value means Salesforce did not receive the session context and the
        // subsequent credential POST will not redirect correctly.
        var loginStartUrlValue = step3Response.html?.Between("id=\"login_startUrl\" name=\"startURL\" value=\"", "\"", 0);
        if (string.IsNullOrWhiteSpace(loginStartUrlValue))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 3 FAILED: The Salesforce login page returned an empty 'startURL' hidden field.")
                    .AppendLine("Expected a non-empty value such as '/idp/login?app=...' in the form field:")
                    .AppendLine("  <input id=\"login_startUrl\" name=\"startURL\" value=\"...\" />")
                    .AppendLine()
                    .AppendLine("This means Salesforce did not carry the IDP session context into the login page.")
                    .AppendLine("Possible causes:")
                    .AppendLine("- The GET request to '/?ec=302&startURL=...' was missing required cookies")
                    .AppendLine("- The startURL parameter was not URL-encoded correctly")
                    .AppendLine("- Salesforce session state was not established from Step 2")
                    .AppendLine()
                    .AppendLine("HTML Response:")
                    .AppendLine(step3Response.html)
                    .ToString());
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // STEP 4: Salesforce Login - Submit User Credentials
        // ═══════════════════════════════════════════════════════════════════════════════
        // Endpoint: / with extensive login parameters including username and password
        // Purpose: Authenticate user against Salesforce and establish session
        // Returns: Session cookies proving authenticated state

        var salesForceResponseStep4 = await RunSalesForcePassword(b2c, startUrl);

        if (salesForceResponseStep4.html?.Contains("<title>Verify Your Identity | Salesforce</title>", StringComparison.OrdinalIgnoreCase) == true
            || salesForceResponseStep4.FinalUrl?.Contains("/_ui/identity/verification/", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw new TestException("STEP 4 FAILED: Salesforce requires an identity verification method other than the supported TOTP challenge. Check the user's MFA configuration and org login policies.");
        }

        // Validate that Step 4 returned authentication session cookies
        if (salesForceResponseStep4.Cookies == null || salesForceResponseStep4.Cookies.Count == 0)
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 4 FAILED: No session cookies returned from Salesforce login.")
                    .AppendLine("Salesforce did not establish an authenticated session after credential submission.")
                    .AppendLine()
                    .AppendLine("Final URL: ")
                    .AppendLine(salesForceResponseStep4.FinalUrl)
                    .AppendLine("Absolute URI: ")
                    .AppendLine(salesForceResponseStep4.AbsoluteUri)
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- Invalid username or password")
                    .AppendLine("- User account is locked, disabled, or requires password reset")
                    .AppendLine("- IP restrictions blocking the authentication source")
                    .AppendLine("- Two-factor authentication (MFA) is required but cannot be satisfied programmatically")
                    .AppendLine("- Salesforce security policies preventing programmatic login")
                    .AppendLine()
                    .AppendLine("Response Details:")
                    .AppendLine(salesForceResponseStep4.Response.GetJsonFromModel())
                    .ToString()
            );
        }

        // Validate that cookies contain a Salesforce session identifier (sid)
        // Salesforce session cookies typically contain 'sid=' which is the authenticated session ID
        var hasSalesforceSessionCookie = salesForceResponseStep4.Cookies.Any(cookie =>
            cookie.Contains("sid=", StringComparison.OrdinalIgnoreCase));

        if (!hasSalesforceSessionCookie)
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 4 FAILED: Salesforce session cookie (sid) not found in login response.")
                    .AppendLine("Cookies were returned but do not contain a valid Salesforce session identifier.")
                    .AppendLine()
                    .AppendLine($"Number of cookies received: {salesForceResponseStep4.Cookies.Count}")
                    .AppendLine("Cookies received:")
                    .AppendLine(string.Join("\n", salesForceResponseStep4.Cookies.Select((c, i) => $"  [{i}] {c}")))
                    .AppendLine()
                    .AppendLine("Final URL: ")
                    .AppendLine(salesForceResponseStep4.FinalUrl)
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- Authentication succeeded but Salesforce did not create a session")
                    .AppendLine("- Response format has changed (Salesforce update?)")
                    .AppendLine("- Session creation was blocked by Salesforce security policies")
                    .AppendLine("- Cookie extraction logic needs updating")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("- Compare cookies from successful local run vs pipeline run")
                    .AppendLine("- Check Salesforce login history for the test user")
                    .AppendLine("- Verify no IP restrictions or security policies differ between local and pipeline")
                    .AppendLine("- Check if user account has 'API Enabled' permission in Salesforce")
                    .AppendLine()
                    .AppendLine("Response Details:")
                    .AppendLine(salesForceResponseStep4.Response.GetJsonFromModel())
                    .ToString()
            );
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // STEP 5: Salesforce IDP Login - Retrieve SAML Response
        // ═══════════════════════════════════════════════════════════════════════════════
        // Endpoint: /idp/login with authenticated session cookies
        // Purpose: Salesforce IDP generates SAML response with user assertions
        // Returns: HTML with embedded SAMLResponse (base64-encoded SAML assertion)

        var idpLoginResponseStep5 = await RunIdpLogin(stateProperties, app, inResponseTo, SalesForceSettings.SALES_FORCE_BASE_URL, salesForceResponseStep4.Cookies);

        // Extract SAMLResponse from HTML (contains authenticated user claims from Salesforce)
        var samlResponse = idpLoginResponseStep5.html.Between("name=\"SAMLResponse\" value=\"", "\"", 0);
        if (string.IsNullOrWhiteSpace(samlResponse))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 5 FAILED: Unable to extract SAMLResponse from Salesforce IDP login response.")
                    .AppendLine(idpLoginResponseStep5.FinalUrl)
                    .AppendLine("Expected to find text between 'name=\"SAMLResponse\" value=\"' and '\"'.")
                    .AppendLine($"HTML Response Length: {idpLoginResponseStep5.html?.Length ?? 0} characters")
                    .AppendLine()
                    .AppendLine("IMPORTANT: The HTML response shows a redirect back to the login page.")
                    .AppendLine("This indicates Salesforce did not recognize the session cookies from Step 4.")
                    .AppendLine()
                    .AppendLine("Session Cookies Sent to Step 5:")
                    .AppendLine($"  Cookie count: {salesForceResponseStep4.Cookies?.Count ?? 0}")
                    .AppendLine(salesForceResponseStep4.Cookies != null && salesForceResponseStep4.Cookies.Count > 0
                        ? string.Join("\n", salesForceResponseStep4.Cookies.Select((c, i) => $"  [{i}] {c}"))
                        : "  (No cookies sent)")
                    .AppendLine()
                    .AppendLine("This usually indicates:")
                    .AppendLine("- User authentication failed at Salesforce (invalid credentials?)")
                    .AppendLine("- Session cookies from Step 4 were invalid or expired")
                    .AppendLine("- Session cookies were not properly included in the Step 5 request")
                    .AppendLine("- Salesforce IDP did not generate a SAML assertion")
                    .AppendLine("- The connected app configuration is incorrect")
                    .AppendLine("- User account is locked or disabled in Salesforce")
                    .AppendLine("- IP restrictions or session security policies blocking the request")
                    .AppendLine()
                    .AppendLine("Environment Differences (Local vs Pipeline):")
                    .AppendLine("- Pipeline agent may have different IP address (check IP restrictions in Salesforce)")
                    .AppendLine("- Pipeline may be using different HTTP client configuration")
                    .AppendLine("- Cookie handling may differ between environments")
                    .AppendLine("- Salesforce may have IP-based session pinning enabled")
                    .AppendLine()
                    .AppendLine("Troubleshooting Steps:")
                    .AppendLine("1. Compare Step 4 cookies from successful local run vs failed pipeline run")
                    .AppendLine("2. Check Salesforce Login History for the test user to see if login succeeded")
                    .AppendLine("3. Verify pipeline agent IP is not blocked by Salesforce IP restrictions")
                    .AppendLine("4. Check if 'Lock sessions to the IP address from which they originated' is enabled")
                    .AppendLine("5. Verify test user has 'API Enabled' permission in Salesforce profile")
                    .AppendLine()
                    .AppendLine("HTML Response:")
                    .AppendLine(idpLoginResponseStep5.html)
                    .AppendLine()
                    .AppendLine("Full Response Details:")
                    .AppendLine(idpLoginResponseStep5.Response.GetJsonFromModel())
                    .ToString()
            );
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // STEP 6: Azure AD B2C SAML Consumer - Exchange for ID Token
        // ═══════════════════════════════════════════════════════════════════════════════
        // Endpoint: /{tenantId}/{policyName}/samlp/sso/assertionconsumer
        // Purpose: B2C validates SAML assertion and issues OAuth ID token
        // Returns: HTML redirect with ID token in URL fragment

        var oauthTrustFrameworkResponseStep6 = await OAuthB2C.GetSamlpSsoAssertionsConsumerB2C(trustb2c, stateProperties, samlResponse, oAuthSalesForceSignInResponseStep1.Cookies, SalesForceSettings.SALES_FORCE_FILE_URL);

        // Extract ID token from HTML response (typically in URL fragment: #id_token=...)
        var idToken = oauthTrustFrameworkResponseStep6.html.Between("#id_token=", "\"", 0);
        if (string.IsNullOrWhiteSpace(idToken))
        {
            throw new TestException(
                new StringBuilder()
                    .AppendLine("STEP 6 FAILED: Unable to extract ID token from Azure AD B2C SAML assertion consumer response.")
                    .AppendLine("Expected to find text between '#id_token=' and '\"'.")
                    .AppendLine("HTML Response Length: " + (oauthTrustFrameworkResponseStep6.html?.Length ?? 0) + " characters")
                    .AppendLine("This usually indicates:")
                    .AppendLine("- B2C trust framework policy failed to process the SAML response")
                    .AppendLine("- SAML signature validation failed (certificate mismatch?)")
                    .AppendLine("- Claims transformation failed in B2C policy")
                    .AppendLine("- Token issuance was blocked by B2C policy logic")
                    .AppendLine("- The SAMLResponse was invalid or tampered with")
                    .AppendLine("- B2C policy returned an error instead of a token")
                    .AppendLine("HTML:")
                    .AppendLine(oauthTrustFrameworkResponseStep6.html)
                    .AppendLine(oauthTrustFrameworkResponseStep6.Response.GetJsonFromModel())
                    .ToString()
            );
        }

        return idToken;
    }

    /// <summary>
    /// Executes Step 2 of the Salesforce authentication flow: POST the SAML authentication request to Salesforce IDP.
    /// This endpoint receives the SAML AuthnRequest from Azure AD B2C and processes it, redirecting to the Salesforce login page.
    /// </summary>
    /// <param name="baseUri">The base URI of the Salesforce IDP service (e.g., https://login.salesforce.com or your org URL).</param>
    /// <param name="stateProperties">The StateProperties from B2C authorization response, passed as SAML RelayState to maintain session context across the SAML flow.</param>
    /// <param name="samlRequest">The base64-encoded SAML AuthnRequest XML document generated by Azure AD B2C, requesting user authentication from Salesforce.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - FinalUrl: The redirect URL to Salesforce /idp/login with 'app' and 'InResponseTo' parameters
    /// - AbsoluteUri: The complete URI including the start URL path
    /// - Cookies: Any session cookies from the IDP endpoint
    /// </returns>
    /// <remarks>
    /// SAML Protocol Details:
    /// - Uses HTTP-POST binding for SAML message transmission
    /// - RelayState carries the StateProperties to maintain B2C session state
    /// - The IDP processes the SAMLRequest and redirects to /idp/login for user authentication
    /// - The redirect URL contains 'app' (Salesforce app ID) and 'InResponseTo' (correlation ID)
    /// 
    /// Flow Position: Step 2 of 6 in the complete authentication sequence.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> RunIdpEndpointHttpPost(string baseUri, string stateProperties, string samlRequest)
    {
        const string url = "/idp/endpoint/HttpPost";

        // Build SAML POST parameters
        var queryParams = new Dictionary<string, string>
        {
            { "SAMLRequest", samlRequest },                              // SAML AuthnRequest from B2C
            { "RelayState", $"StateProperties={stateProperties}"},      // B2C session state
        };

        return await GetSalesforceToken(baseUri, url, queryParams, method: Method.Post);
    }

    /// <summary>
    /// Executes Step 5 of the Salesforce authentication flow: Retrieve the SAML response from Salesforce IDP after successful authentication.
    /// This endpoint generates the SAML assertion containing authenticated user claims to send back to Azure AD B2C.
    /// </summary>
    /// <param name="stateProperties">The StateProperties from the original B2C request, passed as RelayState throughout the SAML flow.</param>
    /// <param name="app">The Salesforce application identifier extracted from Step 2's redirect URL.</param>
    /// <param name="inResponseTo">The correlation ID that links the SAML response to the original SAML request, ensuring request/response integrity.</param>
    /// <param name="referrer">The referrer URL for the request, used for Salesforce security validation.</param>
    /// <param name="cookies">The authenticated session cookies from Step 4 (after password submission), proving the user is authenticated.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - html: HTML response with embedded SAMLResponse in a form field
    /// - Cookies: Updated session cookies
    /// The SAMLResponse is a base64-encoded SAML assertion XML containing user claims from Salesforce.
    /// </returns>
    /// <remarks>
    /// SAML Assertion Generation:
    /// - Salesforce IDP validates the authenticated session (via cookies)
    /// - Generates SAML assertion with user attributes (user ID, email, name, etc.)
    /// - Signs the SAML assertion with Salesforce's signing certificate
    /// - Embeds the assertion in HTML for POST back to B2C
    /// 
    /// Parameters Explained:
    /// - **app**: Identifies which Salesforce connected app is being accessed
    /// - **RelayState**: Maintains B2C StateProperties across the entire SAML flow
    /// - **binding**: "HttpPost" indicates SAML HTTP-POST binding protocol
    /// - **inresponseto**: Correlation ID from the original SAMLRequest's ID attribute
    /// 
    /// Flow Position: Step 5 of 6 in the complete authentication sequence.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> RunIdpLogin(
        string stateProperties,
        string app,
        string inResponseTo,
        string referrer,
        List<string> cookies)
    {
        const string url = "/idp/login";

        // Build IDP login parameters
        var queryParams = new Dictionary<string, string>
        {
            { "app", app },                                               // Salesforce connected app ID
            { "RelayState", $"StateProperties={stateProperties}" },      // B2C session state
            { "binding", "HttpPost" },                                   // SAML HTTP-POST binding
            { "inresponseto", inResponseTo }                             // Correlation ID linking response to request
        };

        // Include authenticated session cookies and referer for security validation
        var headers = new Dictionary<string, string>
        {
            { "Referer", referrer },
            { "Cookie", string.Join("; ", cookies) }                    // Authenticated Salesforce session
        };

        return await GetSalesforceToken(SalesForceSettings.SALES_FORCE_BASE_URL, url, queryParams, headers, method: Method.Get);
    }

    /// <summary>
    /// Executes Step 3 of the Salesforce authentication flow: Navigate to the Salesforce authentication entry point to establish session context.
    /// This step prepares Salesforce for the upcoming credential submission by setting up the necessary session state.
    /// </summary>
    /// <param name="startUrl">The start URL path extracted from Step 2's redirect, typically beginning with "/idp/". This is where the user should be redirected after successful login.</param>
    /// <param name="referrer">The referrer URL from the previous step (Step 2's absolute URI), used for Salesforce security validation.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing cookies and response details.
    /// This step typically returns minimal data but establishes important session context.
    /// </returns>
    /// <remarks>
    /// Parameters Explained:
    /// - **ec**: "302" indicates an expected redirect code (Salesforce internal parameter)
    /// - **startURL**: The URL to redirect to after successful authentication
    /// 
    /// Purpose:
    /// This step establishes the Salesforce session context and prepares for credential submission.
    /// It's similar to loading a login page before submitting credentials.
    /// 
    /// Flow Position: Step 3 of 6 in the complete authentication sequence.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> RunSalesForce(string startUrl, string referrer)
    {
        const string url = "/";

        // Build start URL parameters
        var queryParams = new Dictionary<string, string>
        {
            { "ec", "302"},              // Expected redirect code
            { "startURL", startUrl }     // Post-authentication redirect target
        };

        // Include referer for security validation
        var headers = new Dictionary<string, string>
        {
            { "Referer", referrer }
        };

        return await GetSalesforceToken(
            baseUri: SalesForceSettings.SALES_FORCE_BASE_URL,
            url: url,
            queryParams: queryParams,
            headers: headers,
            method: Method.Get,
            allowAutoRedirects: false);
    }

    /// <summary>
    /// Executes Step 4 of the Salesforce authentication flow: Submit user credentials to Salesforce for authentication.
    /// This step authenticates the user and submits the TOTP verification form when Salesforce requires MFA.
    /// </summary>
    /// <param name="b2c">The Salesforce B2C configuration containing the user's credentials (UserName and Password).</param>
    /// <param name="startUrl">The start URL path from Step 2, used to construct the post-authentication redirect parameter.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - Cookies: Authenticated Salesforce session cookies (critical for Step 5)
    /// - Response details from the login submission
    /// These cookies prove the user is authenticated and must be included in subsequent requests.
    /// </returns>
    /// <remarks>
    /// Salesforce Login Parameters:
    /// This method includes numerous Salesforce-specific login parameters that mimic a browser-based login:
    /// 
    /// Core Authentication Parameters:
    /// - **username**: The user's Salesforce login identifier (email or username)
    /// - **pw**: The user's Salesforce password
    /// - **login**: Empty in programmatic flow (would contain "Log In" in browser submission)
    /// 
    /// Session/Navigation Parameters:
    /// - **pqs**: Query string with startURL and ec parameters
    /// - **StartUrl**: Where to redirect after successful login
    /// - **LoginURL**: Custom login URL (empty for standard login)
    /// - **oauth_token/oauth_callback**: OAuth parameters (empty in this SAML flow)
    /// 
    /// Client Environment Parameters:
    /// - **width/height**: Browser viewport dimensions (1920x1080 for automation)
    /// - **locale**: User locale/language preference
    /// - **display**: "page" indicates full page display mode
    /// 
    /// Security/Configuration Parameters:
    /// - **useSecure**: "true" enforces HTTPS
    /// - **hasRememberUn**: "true" indicates remember username capability
    /// - **LoginType**: Authentication type (empty for standard)
    /// - **serverid**: Salesforce server/pod identifier
    /// - **lt**: Login type "standard"
    /// 
    /// B2C Security Warning:
    /// This method sends username and password directly to Salesforce (B2C-style).
    /// Only use in test environments where this authentication method is acceptable.
    /// Production applications should use interactive login flows or OAuth web flows.
    /// 
    /// Flow Position: Step 4 of 6 in the complete authentication sequence.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> RunSalesForcePassword(OAuthB2C b2c, string startUrl)
    {
        const string url = "/";

        // Build comprehensive Salesforce login parameters
        // These mimic a browser-based login form submission
        var queryParams = new Dictionary<string, string>
        {
            { "pqs", $"?startURL={startUrl}&ec=302"},  // Post-query string with start URL
            { "un", b2c.UserName},                     // Username (legacy parameter name)
            { "width", "1920"},                         // Browser width (for responsive design)
            { "height", "1080"},                        // Browser height
            { "hasRememberUn", "true"},                // Remember username capability
            { "StartUrl", startUrl },                   // Post-login redirect URL
            { "LoginURL", ""},                          // Custom login URL (empty = default)
            { "LoginType", ""},                         // Authentication type (empty = standard)
            { "useSecure", "true"},                     // Enforce HTTPS
            { "local", ""},                             // Locale override (empty = default)
            { "It", "standard"},                        // Login type: standard
            { "qs", ""},                                // Additional query string (empty)
            { "locale", ""},                            // Language/locale (empty = user default)
            { "oauth_token", ""},                       // OAuth token (not used in SAML flow)
            { "oauth_callback", ""},                    // OAuth callback (not used in SAML flow)
            { "login", ""},                             // Login button value (empty in automation)
            { "serverid", ""},                          // Salesforce server/pod ID
            { "display", "page"},                       // Display mode: full page
            { "username", b2c.UserName},               // Username (standard parameter)
            { "pw", b2c.Password}                      // Password (SENSITIVE!)
        };

        // Keep cookies from login and its redirects so the MFA POST uses the same session.
        var cookies = new CookieContainer();
        OAuthTokenDetails response = await GetSalesforceToken(
            SalesForceSettings.SALES_FORCE_BASE_URL, url, queryParams, [], method: Method.Post, cookieContainer: cookies);

        // Submit a verification code only for the TOTP challenge, not other verification methods.
        const string totpPath = "/_ui/identity/verification/method/TotpVerificationUi/e";
        if (response.html?.Contains(totpPath, StringComparison.OrdinalIgnoreCase) != true
            && response.FinalUrl?.Contains(totpPath, StringComparison.OrdinalIgnoreCase) != true)
        {
            return response;
        }

        return await CompleteTotpVerification(response, challenge => SubmitTotpVerificationAttempt(challenge, cookies));
    }

    /// <summary>
    /// Submits a TOTP challenge once and validates the response without consuming additional attempts.
    /// </summary>
    /// <param name="challenge">The Salesforce TOTP challenge to submit.</param>
    /// <param name="submit">Submits the challenge using its current session.</param>
    /// <returns>The verified Salesforce response.</returns>
    public static async Task<OAuthTokenDetails> CompleteTotpVerification(
        OAuthTokenDetails challenge, Func<OAuthTokenDetails, Task<OAuthTokenDetails?>> submit)
    {
        ThrowIfTotpAttemptsExceeded(challenge.html);
        var verified = await submit(challenge);
        ThrowIfTotpAttemptsExceeded(verified?.html);
        ValidateTotpVerificationResponse(verified);
        return verified!;
    }

    /// <summary>
    /// Submits a Salesforce TOTP verification code and retrieves the resulting OAuth token details.
    /// </summary>
    /// <param name="response">The Salesforce response containing the TOTP challenge HTML and challenge URL.</param>
    /// <param name="cookies">The session cookies associated with the Salesforce TOTP challenge.</param>
    /// <returns>The Salesforce response to the verification request, if available.</returns>
    /// <exception cref="TestException">Thrown when the TOTP secret or challenge HTML is missing or invalid, the challenge URL is invalid or outside the
    /// configured Salesforce endpoint, session cookies are unavailable, or the TOTP code cannot be generated.</exception>
    private static async Task<OAuthTokenDetails?> SubmitTotpVerificationAttempt(
        OAuthTokenDetails response, CookieContainer cookies)
    {
        const string totpPath = "/_ui/identity/verification/method/TotpVerificationUi/e";
        var automationTotpSecret = SalesForceSettings.SALES_FORCE_TOTP_SECRET;

        if (string.IsNullOrWhiteSpace(automationTotpSecret))
        {
            throw new TestException(new StringBuilder()
                .AppendLine("STEP 4 FAILED: Salesforce TOTP secret is null, empty, or whitespace.")
                .AppendLine("Ensure that SALES_FORCE_TOTP_SECRET is set in the runsettings file.")
                .ToString());
        }

        if (string.IsNullOrWhiteSpace(response.html))
        {
            throw new TestException(new StringBuilder()
                .AppendLine("STEP 4 FAILED: Salesforce redirected to TOTP verification but returned no challenge HTML.")
                .AppendLine("The verification form and its hidden state are required before submitting a code.")
                .ToString());
        }

        var challengeUrl = string.IsNullOrWhiteSpace(response.AbsoluteUri) ? response.FinalUrl : response.AbsoluteUri;
        if (!Uri.TryCreate(challengeUrl, UriKind.Absolute, out var challengeUri)
            || challengeUri.Scheme != Uri.UriSchemeHttps
            || challengeUri.AbsolutePath != totpPath
            || !Uri.TryCreate(SalesForceSettings.SALES_FORCE_BASE_URL, UriKind.Absolute, out var salesforceUri)
            || challengeUri.Authority != salesforceUri.Authority)
        {
            throw new TestException(new StringBuilder()
                .AppendLine("STEP 4 FAILED: The TOTP challenge URL is missing, invalid, or outside the configured Salesforce HTTPS endpoint.")
                .AppendLine("Check SALES_FORCE_BASE_URL and the login redirect configuration.")
                .ToString());
        }

        if (cookies.GetCookies(challengeUri).Count == 0)
        {
            throw new TestException(new StringBuilder()
                .AppendLine("STEP 4 FAILED: No Salesforce session cookies are available for the TOTP challenge URL.")
                .AppendLine("The verification POST must use the session established by the password request.")
                .ToString());
        }

        // Generate a fresh code near submission because TOTP codes expire after a short time window.
        string verificationCode;
        try
        {
            verificationCode = TotpCodeGenerator.GenerateCode(Encryption.TryDecrypt(automationTotpSecret));
        }
        catch (Exception e) when (e is ArgumentException or FormatException)
        {
            throw new TestException(new StringBuilder()
                .AppendLine("STEP 4 FAILED: Unable to generate the Salesforce TOTP code from SALES_FORCE_TOTP_SECRET.")
                .AppendLine("Ensure that the decrypted value is a valid Base32 shared secret from the account's TOTP enrollment, not a verification code.")
                .AppendLine($"Failure type: {e.GetType().Name}")
                .ToString());
        }

        // Use this challenge's hidden fields; its confirmation and CSRF tokens cannot be reused across logins.
        var (action, parameters) = BuildTotpVerificationRequest(response.html, challengeUri, verificationCode);
        var headers = new Dictionary<string, string> { { "Referer", challengeUri.AbsoluteUri } };
        OAuthTokenDetails verified = await GetSalesforceToken(
            action.GetLeftPart(UriPartial.Authority), action.PathAndQuery, parameters, headers,
            method: Method.Post, cookieContainer: cookies);

        return verified;
    }

    /// <summary>
    /// Rejects incomplete TOTP verification and missing session cookies with specific, secret-safe diagnostics.
    /// </summary>
    private static void ValidateTotpVerificationResponse(OAuthTokenDetails? verified)
    {
        if (verified == null)
        {
            throw new TestException("STEP 4 FAILED: The Salesforce TOTP submission returned no response details.");
        }

        var verificationUrl = string.IsNullOrWhiteSpace(verified.AbsoluteUri) ? verified.FinalUrl : verified.AbsoluteUri;
        if (!Uri.TryCreate(verificationUrl, UriKind.Absolute, out var verifiedUri))
        {
            throw new TestException("STEP 4 FAILED: The Salesforce TOTP submission returned a missing or invalid final URL.");
        }

        // Report each observable failure without logging the code, tokens, HTML, or cookie values.
        var verificationErrors = new StringBuilder();
        if (verifiedUri.AbsolutePath.Contains("/_ui/identity/verification/", StringComparison.OrdinalIgnoreCase)
            || verified.html?.Contains("<title>Verify Your Identity | Salesforce</title>", StringComparison.OrdinalIgnoreCase) == true)
        {
            verificationErrors.AppendLine("Salesforce is still displaying an identity verification challenge.")
                .AppendLine("The code may be incorrect or expired, or the challenge session may no longer be valid. Check clock synchronization and the enrolled TOTP secret.");
        }

        if (verifiedUri.AbsolutePath.Equals("/login", StringComparison.OrdinalIgnoreCase)
            || verifiedUri.AbsolutePath.StartsWith("/login/", StringComparison.OrdinalIgnoreCase)
            || verified.html?.Contains("id=\"login_form\"", StringComparison.OrdinalIgnoreCase) == true)
        {
            verificationErrors.AppendLine("Salesforce returned to the login page instead of completing verification.")
                .AppendLine("Check whether the login session expired or was rejected by org login policies.");
        }

        if (verified.Cookies == null || verified.Cookies.Count == 0)
        {
            verificationErrors.AppendLine("No Salesforce cookies were returned after TOTP submission.");
        }
        else if (!verified.Cookies.Any(cookie => cookie.StartsWith("sid=", StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(cookie[4..].Split(';')[0])))
        {
            verificationErrors.AppendLine("Cookies were returned, but no non-empty Salesforce sid session cookie was established.")
                .AppendLine("Check session creation policies and cookie scope for the Salesforce domain.");
        }

        if (verificationErrors.Length <= 0)
        {
            return;
        }

        var errorMessage = new StringBuilder()
            .AppendLine("STEP 4 FAILED: Salesforce TOTP verification did not complete.")
            .AppendLine($"Response endpoint: {verifiedUri.GetLeftPart(UriPartial.Path)}")
            .Append(verificationErrors)
            .ToString();
        if (SalesForceSettings.SALES_FORCE_TOTP_THROW_ON_ERROR)
        {
            throw new TestException(errorMessage);
        }

        Assert.Inconclusive(errorMessage);
    }

    /// <summary>
    /// Throws a TestException with a detailed message about TOTP verification failure.
    /// </summary>
    /// <exception cref="TestException"></exception>
    public static void TotpErrorMessage(Exception e)
    {
        throw new TestException(new StringBuilder()
            .AppendLine("Salesforce TOTP verification did not complete. Check the generated code, clock synchronization, and MFA configuration.")
            .AppendLine("Refer: https://help.salesforce.com/s/articleView?id=xcloud.mfa_automation_totp.htm&type=5")
            .AppendLine(e.Message)
            .ToString());
    }

    /// <summary>
    /// Builds the HTTPS request data for Salesforce TOTP verification.
    /// </summary>
    /// <param name="html">HTML containing the Salesforce TOTP verification form.</param>
    /// <param name="challengeUri">HTTPS URI of the Salesforce challenge, used to resolve and validate the form action.</param>
    /// <param name="totpCode">The six-digit ASCII TOTP code to submit.</param>
    /// <returns>The form action URI and the verification parameters, including the TOTP code.</returns>
    /// <exception cref="TestException">The TOTP code is invalid, the verification form is missing or unexpected, or required form state is absent.</exception>
    internal static (Uri Action, Dictionary<string, string> Parameters) BuildTotpVerificationRequest(
        string html, Uri challengeUri, string totpCode)
    {
        ThrowIfTotpAttemptsExceeded(html);

        // \A and \z bound the entire string; [0-9]{6} requires six ASCII digits while preserving leading zeros.
        if (string.IsNullOrWhiteSpace(totpCode)
            || !Regex.IsMatch(totpCode, "\\A[0-9]{6}\\z", RegexOptions.None, TimeSpan.FromSeconds(1)))
        {
            throw new TestException(new StringBuilder()
                .AppendLine("STEP 4 FAILED: The generated Salesforce TOTP code is not exactly six ASCII digits.")
                .AppendLine("Check the TOTP generator configuration: SHA-1, a 30-second time step, and six digits. Preserve leading zeros.")
                .ToString());
        }

        // For this known Salesforce markup, capture each form's attributes and body separately.
        // \b bounds the tag name, [^>]* reads attributes, and [\s\S]*? spans lines up to the first closing form.
        // </form\s*> allows trailing whitespace; IgnoreCase handles tag casing and the timeout bounds regex execution.
        var forms = Regex.Matches(html, @"<form\b(?<attributes>[^>]*)>(?<body>[\s\S]*?)</form\s*>",
            RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
        foreach (Match form in forms)
        {
            var attributes = ReadHtmlAttributes(form.Groups["attributes"].Value);
            // Ignore unrelated forms so their fields cannot enter the verification request.
            if (!attributes.TryGetValue("id", out var id) || id != "editPage")
            {
                continue;
            }

            // Resolve relative actions against the challenge URL and restrict submission to the same HTTPS authority.
            if (!attributes.TryGetValue("method", out var method) || !method.Equals("post", StringComparison.OrdinalIgnoreCase)
                || !attributes.TryGetValue("action", out var actionValue)
                || !Uri.TryCreate(challengeUri, actionValue, out var action)
                || action.Scheme != Uri.UriSchemeHttps
                || action.Authority != challengeUri.Authority
                || action.AbsolutePath != "/_ui/identity/verification/method/TotpVerificationUi/e")
            {
                throw new TestException("STEP 4 FAILED: Salesforce returned an unexpected TOTP form action or method.");
            }

            var parameters = new Dictionary<string, string>();
            // <input\b matches input tags; the named capture reads attributes up to >, including a self-closing slash.
            // Search only this form's body to collect its hidden state, not fields from other forms.
            foreach (Match input in Regex.Matches(form.Groups["body"].Value, @"<input\b(?<attributes>[^>]*)>",
                RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1)))
            {
                var field = ReadHtmlAttributes(input.Groups["attributes"].Value);
                if (field.TryGetValue("type", out var type) && type.Equals("hidden", StringComparison.OrdinalIgnoreCase)
                    && field.TryGetValue("name", out var name) && !string.IsNullOrEmpty(name))
                {
                    parameters[name] = field.GetValueOrDefault("value", "");
                }
            }

            // Reject incomplete challenge state before sending a request Salesforce cannot verify.
            foreach (var required in new[] { "_CONFIRMATIONTOKEN", "vcsrf", "vpol", "vflid", "vfgrp", "retURL" })
            {
                if (!parameters.TryGetValue(required, out var value) || string.IsNullOrWhiteSpace(value))
                {
                    throw new TestException($"STEP 4 FAILED: Salesforce TOTP form is missing required field '{required}'.");
                }
            }

            // Include the code and submit-button value that a browser sends when Verify is clicked.
            parameters["tc"] = totpCode;
            parameters["save"] = "Verify";
            return (action, parameters);
        }

        throw new TestException("STEP 4 FAILED: Salesforce TOTP verification form was not found.");
    }

    /// <summary>
    /// Reads attribute names and values from HTML markup.
    /// </summary>
    /// <param name="html">The HTML markup containing attributes to read.</param>
    /// <returns>A case-insensitive dictionary of attribute names and HTML-decoded values.</returns>
    private static void ThrowIfTotpAttemptsExceeded(string? html)
    {
        if (html == null || !WebUtility.HtmlDecode(html).Contains("You've exceeded the allowed number of attempts",
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var errorMessage = new StringBuilder()
            .AppendLine(
                "STEP 4 FAILED: Salesforce reports that the allowed number of TOTP verification attempts has been exceeded.")
            .AppendLine(
                "Do not retry until Salesforce permits another attempt. Contact your Salesforce administrator if needed.")
            .ToString();
            

        if (SalesForceSettings.SALES_FORCE_TOTP_THROW_ON_ERROR)
        {
            throw new TestException(errorMessage);
        }

        Assert.Inconclusive(errorMessage);
    }

    private static Dictionary<string, string> ReadHtmlAttributes(string html)
    {
        var attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        // Capture attribute names with [\w:-]+ and allow whitespace around = with \s*.
        // The alternatives capture double-quoted, single-quoted, or unquoted values into the same value group.
        // Quoted values stop at their matching quote; unquoted values exclude whitespace and HTML delimiters.
        // This handles attribute ordering and quoting variations in the known Salesforce form markup.
        foreach (Match match in Regex.Matches(html,
            """(?<name>[\w:-]+)\s*=\s*(?:"(?<value>[^"]*)"|'(?<value>[^']*)'|(?<value>[^\s"'=<>`]+))""",
            RegexOptions.None, TimeSpan.FromSeconds(1)))
        {
            // Decode entities such as &amp; before the request layer form-encodes the field values.
            attributes[match.Groups["name"].Value] = WebUtility.HtmlDecode(match.Groups["value"].Value);
        }

        return attributes;
    }
}