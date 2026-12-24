#nullable enable
using Upmc.Automation.Api.Authentication.OAuth;

// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides static properties for OAuth and APIM authorization settings.
/// </summary>
public class AuthenticationSettings
{
    //B2C
    /// <summary>
    /// The username for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_USERNAME { get; set; } = null!;

    /// <summary>
    /// The password for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_PASSWORD { get; set; } = null!;

    /// <summary>
    /// The policy name for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_POLICY_NAME { get; set; } = null!;

    /// <summary>
    /// The prompt for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_PROMPT { get; set; } = null!;

    /// <summary>
    /// The redirect URL for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_REDIRECT_URL { get; set; } = null!;

    /// <summary>
    /// The tenant ID for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_TENANT_ID { get; set; } = null!;

    /// <summary>
    /// The scope for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_SCOPE { get; set; } = null!;

    /// <summary>
    /// The client ID for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_CLIENT_ID { get; set; } = null!;

    /// <summary>
    /// The base URL for Azure AD B2C authentication.
    /// </summary>
    public static string OAUTH_B2C_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The legacy OAuth ROPC username.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_USERNAME instead.")]
    public static string OAUTH_ROPC_USER_NAME { get => OAUTH_B2C_USERNAME; set => OAUTH_B2C_USERNAME = value; }

    /// <summary>
    /// The legacy OAuth ROPC password.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_PASSWORD instead.")]
    public static string OAUTH_ROPC_USER_PASSWORD { get => OAUTH_B2C_PASSWORD; set => OAUTH_B2C_PASSWORD = value; }

    /// <summary>
    /// The legacy OAuth ROPC policy name.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_POLICY_NAME instead.")]
    public static string OAUTH_ROPC_POLICY_NAME { get => OAUTH_B2C_POLICY_NAME; set => OAUTH_B2C_POLICY_NAME = value; }

    /// <summary>
    /// The legacy OAuth ROPC prompt.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_PROMPT instead.")]
    public static string OAUTH_ROPC_PROMPT { get => OAUTH_B2C_PROMPT; set => OAUTH_B2C_PROMPT = value; }

    /// <summary>
    /// The legacy OAuth ROPC redirect URL.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_REDIRECT_URL instead.")]
    public static string OAUTH_ROPC_REDIRECT_URL { get => OAUTH_B2C_REDIRECT_URL; set => OAUTH_B2C_REDIRECT_URL = value; }

    /// <summary>
    /// The legacy OAuth ROPC tenant ID.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_TENANT_ID instead.")]
    public static string OAUTH_ROPC_TENANT_ID { get => OAUTH_B2C_TENANT_ID; set => OAUTH_B2C_TENANT_ID = value; }

    /// <summary>
    /// The legacy OAuth ROPC scope.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_SCOPE instead.")]
    public static string OAUTH_ROPC_SCOPE { get => OAUTH_B2C_SCOPE; set => OAUTH_B2C_SCOPE = value; }

    /// <summary>
    /// The legacy OAuth ROPC client ID.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_CLIENT_ID instead.")]
    public static string OAUTH_ROPC_CLIENT_ID { get => OAUTH_B2C_CLIENT_ID; set => OAUTH_B2C_CLIENT_ID = value; }

    /// <summary>
    /// The legacy OAuth ROPC base URL.
    /// </summary>
    [Obsolete("Use OAUTH_B2C_BASE_URL instead.")]
    public static string OAUTH_ROPC_BASE_URL { get => OAUTH_B2C_BASE_URL; set => OAUTH_B2C_BASE_URL = value; }

    /// <summary>
    /// The application ID for legacy OAuth ROPC integrations.
    /// </summary>
    [Obsolete]
    public static string OAUTH_ROPC_APPLICATION_ID { get; set; } = null!;

    //CLIENT CREDENTIALS
    /// <summary>
    /// The base URL for OAuth client credentials flow.
    /// </summary>
    public static string OAUTH_CLIENT_CREDENTIALS_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The tenant ID for OAuth client credentials flow.
    /// </summary>
    public static string OAUTH_CLIENT_CREDENTIALS_TENANT_ID { get; set; } = null!;

    /// <summary>
    /// The scope for OAuth client credentials flow.
    /// </summary>
    public static string OAUTH_CLIENT_CREDENTIALS_SCOPE { get; set; } = null!;

    /// <summary>
    /// The client ID for OAuth client credentials flow.
    /// </summary>
    public static string OAUTH_CLIENT_CREDENTIALS_CLIENT_ID { get; set; } = null!;

    /// <summary>
    /// The client secret for OAuth client credentials flow.
    /// </summary>
    public static string OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET { get; set; } = null!;

    //AUTHORIZATION SF
    /// <summary>
    /// The base URL for the Authorization Service Fabric service.
    /// </summary>
    public static string AUTHORIZATION_SVC_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The APIM subscription key for the Authorization Service Fabric service.
    /// </summary>
    public static string AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY { get; set; } = null!;

    /// <summary>
    /// The API key for the Authorization Service Fabric service.
    /// </summary>
    public static string AUTHORIZATION_SVC_API_KEY { get; set; } = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationSettings"/> class using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing authorization settings.</param>
    /// <param name="username">Optional username to override the property value.</param>
    /// <param name="password">Optional password to override the property value.</param>
    public AuthenticationSettings(IDictionary<string, object> properties, string username = "", string password = "")
    {
        var attributes = new List<string>
        {
            nameof(AUTHORIZATION_SVC_API_KEY),
            nameof(AUTHORIZATION_SVC_BASE_URL),
            nameof(AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY),
            nameof(OAUTH_CLIENT_CREDENTIALS_BASE_URL),
            nameof(OAUTH_CLIENT_CREDENTIALS_CLIENT_ID),
            nameof(OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET),
            nameof(OAUTH_CLIENT_CREDENTIALS_SCOPE),
            nameof(OAUTH_CLIENT_CREDENTIALS_TENANT_ID),
            nameof(OAUTH_B2C_BASE_URL),
            nameof(OAUTH_B2C_CLIENT_ID),
            nameof(OAUTH_B2C_POLICY_NAME),
            nameof(OAUTH_B2C_PROMPT),
            nameof(OAUTH_B2C_REDIRECT_URL),
            nameof(OAUTH_B2C_SCOPE),
            nameof(OAUTH_B2C_TENANT_ID),
            nameof(OAUTH_B2C_USERNAME),
            nameof(OAUTH_B2C_PASSWORD)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue.ToString() : null;
            switch (attribute)
            {
                case nameof(AUTHORIZATION_SVC_API_KEY):
                    AUTHORIZATION_SVC_API_KEY = contextValue!;
                    break;
                case nameof(AUTHORIZATION_SVC_BASE_URL):
                    AUTHORIZATION_SVC_BASE_URL = contextValue!;
                    break;
                case nameof(AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY):
                    AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY = contextValue!;
                    break;
                case nameof(OAUTH_CLIENT_CREDENTIALS_BASE_URL):
                    OAUTH_CLIENT_CREDENTIALS_BASE_URL = contextValue!;
                    break;
                case nameof(OAUTH_CLIENT_CREDENTIALS_CLIENT_ID):
                    OAUTH_CLIENT_CREDENTIALS_CLIENT_ID = contextValue!;
                    break;
                case nameof(OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET):
                    OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET = contextValue!;
                    break;
                case nameof(OAUTH_CLIENT_CREDENTIALS_SCOPE):
                    OAUTH_CLIENT_CREDENTIALS_SCOPE = contextValue!;
                    break;
                case nameof(OAUTH_CLIENT_CREDENTIALS_TENANT_ID):
                    OAUTH_CLIENT_CREDENTIALS_TENANT_ID = contextValue!;
                    break;
                case nameof(OAUTH_B2C_BASE_URL):
                    OAUTH_B2C_BASE_URL = contextValue!;
                    break;
                case nameof(OAUTH_B2C_CLIENT_ID):
                    OAUTH_B2C_CLIENT_ID = contextValue!;
                    break;
                case nameof(OAUTH_B2C_POLICY_NAME):
                    OAUTH_B2C_POLICY_NAME = contextValue!;
                    break;
                case nameof(OAUTH_B2C_PROMPT):
                    OAUTH_B2C_PROMPT = contextValue!;
                    break;
                case nameof(OAUTH_B2C_REDIRECT_URL):
                    OAUTH_B2C_REDIRECT_URL = contextValue!;
                    break;
                case nameof(OAUTH_B2C_SCOPE):
                    OAUTH_B2C_SCOPE = contextValue!;
                    break;
                case nameof(OAUTH_B2C_TENANT_ID):
                    OAUTH_B2C_TENANT_ID = contextValue!;
                    break;
                case nameof(OAUTH_B2C_USERNAME):
                    OAUTH_B2C_USERNAME = (!username.IsNullOrEmpty() ? username : contextValue)!;
                    break;
                case nameof(OAUTH_B2C_PASSWORD):
                    OAUTH_B2C_PASSWORD = (!password.IsNullOrEmpty() ? password : (!contextValue.IsNullOrEmpty() ? Encryption.TryDecrypt(contextValue) : null))!;
                    break;
            }
        });
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationSettings"/> class using the provided properties.
    /// </summary>
    /// <param name="b2c">Optional B2C credentials used to set application settings.</param>
    public AuthenticationSettings(OAuthB2C? b2c = null)
    {
        SetAppSettingsB2C(b2c);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationSettings"/> class using the provided properties.
    /// </summary>
    /// <param name="clientCredentials">Optional client credentials used to set application settings.</param>
    public AuthenticationSettings(OAuthClientCredentials? clientCredentials = null)
    {
        SetAppSettingsClientCredentials(clientCredentials);
    }

    internal static void SetAppSettingsB2C(OAuthB2C? b2c = null)
    {
        OAUTH_B2C_USERNAME = b2c!.UserName;
        OAUTH_B2C_PASSWORD = b2c.Password;
        OAUTH_B2C_POLICY_NAME = b2c.PolicyName;
        OAUTH_B2C_TENANT_ID = b2c.TenantId;
        OAUTH_B2C_SCOPE = b2c.Scope;
        OAUTH_B2C_CLIENT_ID = b2c.ClientId;
        OAUTH_B2C_BASE_URL = b2c.BaseUrl;
    }

    internal static void SetAppSettingsClientCredentials(OAuthClientCredentials? clientCredentials = null)
    {
        OAUTH_CLIENT_CREDENTIALS_TENANT_ID = clientCredentials!.TenantId;
        OAUTH_CLIENT_CREDENTIALS_SCOPE = clientCredentials.Scope;
        OAUTH_CLIENT_CREDENTIALS_CLIENT_ID = clientCredentials.ClientId;
        OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET = clientCredentials.ClientIdSecret;
    }
}
