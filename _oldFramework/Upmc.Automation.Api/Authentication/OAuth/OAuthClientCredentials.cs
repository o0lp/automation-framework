namespace Upmc.Automation.Api.Authentication.OAuth;

/// <summary>
/// Provides client credentials and methods for obtaining OAuth tokens using the client credentials grant type.
/// The client credentials flow (OAuth 2.0 RFC 6749 section 4.4) is designed for server-to-server authentication
/// where an application authenticates as itself rather than on behalf of a user.
/// This is the recommended approach for daemon applications, background services, and automated processes.
/// </summary>
/// <remarks>
/// Use Cases:
/// - Scheduled jobs that need to access APIs without user interaction
/// - Backend services calling other APIs (microservice-to-microservice communication)
/// - Automated testing frameworks (like this automation framework)
/// - DevOps pipelines and deployment scripts
/// 
/// Security Notes:
/// - Client credentials flow does NOT involve user authentication or consent
/// - The application acts as itself, not on behalf of a user
/// - Client secrets must be stored securely (Azure Key Vault, environment variables, encrypted configuration)
/// - Never commit client secrets to source control
/// - Rotate client secrets regularly
/// - Use certificate-based authentication (instead of secrets) in production when possible
/// 
/// Token Characteristics:
/// - Access tokens are issued directly without user interaction
/// - NO refresh tokens are provided (request new access tokens when they expire)
/// - NO ID tokens are provided (no user identity context)
/// - Token lifetime is typically 1 hour (3600 seconds)
/// </remarks>
public class OAuthClientCredentials
{
    /// <summary>
    /// Gets or sets the Azure tenant ID (directory ID) where the application is registered.
    /// This identifies the Azure AD tenant that will authenticate the application and issue tokens.
    /// </summary>
    /// <example>12345678-1234-1234-1234-123456789012</example>
    /// <remarks>
    /// Found in Azure portal: Azure Active Directory > Properties > Directory ID
    /// For multi-tenant applications, this is typically your home tenant ID.
    /// Format: GUID (36 characters with hyphens)
    /// </remarks>
    public string TenantId { get; set; }

    /// <summary>
    /// Gets or sets the scope defining access permissions for the token request.
    /// Scopes determine which APIs and resources the application can access with the issued token.
    /// For client credentials flow, scopes typically use the ".default" suffix.
    /// </summary>
    /// <example>https://graph.microsoft.com/.default or api://my-api-client-id/.default</example>
    /// <remarks>
    /// The ".default" scope requests all permissions granted to the application in Azure AD.
    /// These permissions are configured in Azure portal under App Registrations > API permissions.
    /// 
    /// Common scopes:
    /// - Microsoft Graph: https://graph.microsoft.com/.default
    /// - Custom API: api://{api-client-id}/.default or {api-app-id-uri}/.default
    /// - Azure Resource Manager: https://management.azure.com/.default
    /// 
    /// Multiple scopes can be space-separated, but .default is typically used alone.
    /// Admin consent must be granted for all requested permissions before tokens can be issued.
    /// </remarks>
    public string Scope { get; set; }

    /// <summary>
    /// Gets or sets the client ID (also called application ID) used to identify the application in Azure AD.
    /// This is the unique identifier for your registered application.
    /// </summary>
    /// <example>87654321-4321-4321-4321-210987654321</example>
    /// <remarks>
    /// Found in Azure portal: App Registrations > Application (client) ID
    /// Format: GUID (36 characters with hyphens)
    /// This is a public identifier and can be safely logged or included in configuration files.
    /// </remarks>
    public string ClientId { get; set; }

    /// <summary>
    /// Gets or sets the client secret used for application authentication.
    /// This is a password-like credential that proves the application's identity when requesting tokens.
    /// </summary>
    /// <remarks>
    /// SECURITY CRITICAL: This is a sensitive credential that must be protected!
    /// 
    /// Best practices:
    /// - Store in Azure Key Vault, environment variables, or encrypted configuration
    /// - Never commit to source control or include in logs
    /// - Use different secrets for development, staging, and production environments
    /// - Rotate secrets regularly (every 6-12 months minimum)
    /// - Set appropriate expiration dates when creating secrets
    /// - Use certificate-based authentication instead of secrets when possible for enhanced security
    /// 
    /// Generated in Azure portal:
    /// App Registrations > Certificates secrets > Client secrets > New client secret
    /// 
    /// The secret value is only shown once when created - save it immediately!
    /// If lost, you must generate a new secret (old one cannot be retrieved).
    /// </remarks>
    public string ClientIdSecret { get; set; }

    /// <summary>
    /// Obtains an OAuth access token using the client credentials grant type for service-to-service authentication.
    /// This method authenticates the application itself (not a user) by presenting the client ID and client secret to Azure AD.
    /// </summary>
    /// <param name="clientCredentials">The client credentials required for authentication, including tenant ID, client ID, client secret, and scope.</param>
    /// <param name="suppressLogging">If true, suppresses request and response logging.</param>
    /// <param name="allowNullData">If true, allows a null response body.</param>
    /// <param name="displayUrls">If true, displays request URLs in the test log.</param>
    /// <returns>
    /// An <see cref="OAuthTokenDetails"/> object containing:
    /// - access_token: The token to use for API authorization (include in Authorization header as "Bearer {token}")
    /// - expires_in: Token lifetime in seconds (typically 3600 = 1 hour)
    /// - token_type: Always "Bearer" for client credentials flow
    /// 
    /// Note: Client credentials flow does NOT return:
    /// - refresh_token (not applicable - request new tokens when expired)
    /// - id_token (no user context in this flow)
    /// </returns>
    /// <exception cref="TestException">Thrown when any required credential or setting is missing/null. Check the exception message for specific missing values.</exception>
    /// <remarks>
    /// Token Request Flow:
    /// 1. Validates all required credentials are present
    /// 2. Constructs the Azure AD token endpoint URL: /{tenantId}/oauth2/v2.0/token
    /// 3. Builds POST request with grant_type=client_credentials and application credentials
    /// 4. Sends request to Azure AD token endpoint
    /// 5. Returns access token if authentication successful
    /// 
    /// The token endpoint URL format:
    /// {baseUrl}/{tenantId}/oauth2/v2.0/token
    /// 
    /// Request parameters follow OAuth 2.0 client credentials specification (RFC 6749).
    /// All parameters are sent as application/x-www-form-urlencoded in the POST body.
    /// </remarks>
    internal static async Task<OAuthTokenDetails> GetOAuthTokenClientCredentials(
        OAuthClientCredentials clientCredentials,
        bool suppressLogging = true,
        bool allowNullData = true,
        bool displayUrls = true)
    {
        // Validate all required credentials are present before attempting authentication
        CheckOAuthClientCredentials(clientCredentials);

        // Construct the Azure AD token endpoint URL with tenant ID
        var url = $"/{clientCredentials.TenantId}/oauth2/v2.0/token";

        // Build the token validation object with client credentials grant parameters
        var token = new OAuthTokenValidation
        {
            GrantType = "client_credentials",              // OAuth 2.0 client credentials grant type
            Scope = clientCredentials.Scope,               // Requested permissions (.default scope)
            ClientId = clientCredentials.ClientId,         // Application identifier
            ClientSecret = clientCredentials.ClientIdSecret, // Application secret for authentication
            ResponseType = "token id_token"                // Response type (though id_token not returned in this flow)
        };

        // Convert token validation object to query parameters dictionary
        // These will be sent as application/x-www-form-urlencoded in the POST body
        var queryParams = new Dictionary<string, string>
        {
            {"grant_type", token.GrantType},      // Specifies client credentials flow
            {"scope", token.Scope},                // API permissions being requested
            {"client_id", token.ClientId},        // Identifies the application
            {"client_secret", token.ClientSecret}, // Proves application identity (SENSITIVE!)
            {"response_type", token.ResponseType}  // Expected response format
        };

        // Execute the token request to Azure AD and return the access token details
        return await OAuthToken.GetOAuthToken(
            AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_BASE_URL,
            url,
            queryParams,
            suppressLogging: suppressLogging,
            allowNullData: allowNullData,
            displayUrls: displayUrls);
    }

    /// <summary>
    /// Validates that all required client credentials and configuration settings are present before attempting authentication.
    /// This pre-flight check prevents authentication attempts with incomplete configuration and provides clear error messages.
    /// </summary>
    /// <param name="clientCredentials">The client credentials object to validate, including all required properties.</param>
    /// <exception cref="TestException">
    /// Thrown when any required credential or setting is missing/null.
    /// The exception message contains a detailed list of all missing values to aid in troubleshooting.
    /// </exception>
    /// <remarks>
    /// Validation checks performed:
    /// 1. Base URL from AuthenticationSettings (OAuth endpoint base URL)
    /// 2. Tenant ID (Azure AD directory identifier)
    /// 3. Scope (requested API permissions)
    /// 4. Client ID (application identifier)
    /// 5. Client Secret (application authentication credential)
    /// 
    /// All validations are performed before throwing to provide complete error information.
    /// This helps developers quickly identify all missing configuration values at once.
    /// 
    /// Common causes of validation failures:
    /// - Missing or incorrectly named environment variables
    /// - Configuration not loaded from settings files
    /// - Null passed for optional parameter in calling code
    /// - Azure App Registration not completed
    /// </remarks>
    private static void CheckOAuthClientCredentials(OAuthClientCredentials clientCredentials)
    {
        var hasErrors = false;
        var errorMessage = new StringBuilder();

        // Validate base URL is configured in AuthenticationSettings
        // This is typically loaded from environment variables or configuration files
        if (AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_BASE_URL.IsNullOrEmpty())
        {
            hasErrors = true;
            errorMessage.AppendLine("OAUTH_CLIENT_CREDENTIALS_BASE_URL is NULL");
        }

        // Validate tenant ID is provided (Azure AD directory identifier)
        if (clientCredentials.TenantId.IsNullOrEmpty())
        {
            hasErrors = true;
            errorMessage.AppendLine("Tenant ID is NULL");
        }

        // Validate scope is provided (API permissions requested)
        // Typically uses .default scope for client credentials flow
        if (clientCredentials.Scope.IsNullOrEmpty())
        {
            hasErrors = true;
            errorMessage.AppendLine("Scope is NULL");
        }

        // Validate client ID is provided (application identifier from Azure portal)
        if (clientCredentials.ClientId.IsNullOrEmpty())
        {
            hasErrors = true;
            errorMessage.AppendLine("Client ID is NULL");
        }

        // Validate client secret is provided (sensitive credential for authentication)
        // This is the most critical security credential
        if (clientCredentials.ClientIdSecret.IsNullOrEmpty())
        {
            hasErrors = true;
            errorMessage.AppendLine("Client ID Secret is NULL");
        }

        // If all validations passed, return successfully
        if (!hasErrors)
        {
            return;
        }

        // Append guidance message and throw exception with all missing values
        errorMessage.AppendLine("Check Variables and AuthorizationSettings");
        throw new TestException(errorMessage.ToString());
    }
}