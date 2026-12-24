#nullable enable
// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides static configuration properties for the Test User Finder API,
/// including its endpoint, APIM subscription key, and OAuth ROPC settings.
/// </summary>
public class TestUserFinderSettings
{
    /// <summary>
    /// Gets or sets the Test User Finder search API URL.
    /// </summary>
    public static string TUF_SEARCH_API_URL { get; set; } = null!;

    /// <summary>
    /// Gets or sets the username used by the OAuth ROPC flow.
    /// </summary>
    public static string TUF_USERNAME { get; set; } = null!;

    /// <summary>
    /// Gets or sets the password used by the OAuth ROPC flow.
    /// </summary>
    public static string TUF_PASSWORD { get; set; } = null!;

    /// <summary>
    /// Gets or sets the APIM subscription key for the Test User Finder API.
    /// </summary>
    public static string TUF_OCP_APIM_SUBSCRIPTION_KEY { get; set; } = null!;

    /// <summary>
    /// The OAuth policy name for the Test User Finder API.
    /// </summary>
    public static string TUF_OAUTH_POLICY_NAME { get; set; } = null!;

    /// <summary>
    /// The OAuth prompt for the Test User Finder API.
    /// </summary>
    public static string TUF_OAUTH_PROMPT { get; set; } = null!;

    /// <summary>
    /// The OAuth tenant identifier for the Test User Finder API.
    /// </summary>
    public static string TUF_OAUTH_TENANT_ID { get; set; } = null!;

    /// <summary>
    /// The OAuth application identifier for the Test User Finder API.
    /// </summary>
    public static string TUF_OAUTH_APPLICATION_ID { get; set; } = null!;

    /// <summary>
    /// The OAuth scope for the Test User Finder API.
    /// </summary>
    public static string TUF_OAUTH_SCOPE { get; set; } = null!;

    /// <summary>
    /// The OAuth client identifier for the Test User Finder API.
    /// </summary>
    public static string TUF_OAUTH_CLIENT_ID { get; set; } = null!;

    /// <summary>
    /// The OAuth redirect URL for the Test User Finder API.
    /// </summary>
    public static string TUF_OAUTH_REDIRECT_URL { get; set; } = null!;

    /// <summary>
    /// The OAuth base URL for the Test User Finder API.
    /// </summary>
    public static string TUF_OAUTH_BASE_URL { get; set; } = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestUserFinderSettings"/> class
    /// using the provided Test User Finder and OAuth settings.
    /// </summary>
    /// <param name="properties">A dictionary containing Test User Finder settings.</param>
    /// <param name="username">An optional username that overrides the configured value.</param>
    /// <param name="password">An optional password that overrides the configured value.</param>
    public TestUserFinderSettings(IDictionary<string, object> properties, string username = "", string password = "")
    {
        var attributes = new List<string>
        {
            nameof(TUF_SEARCH_API_URL),
            nameof(TUF_USERNAME),
            nameof(TUF_PASSWORD),
            nameof(TUF_OCP_APIM_SUBSCRIPTION_KEY),
            nameof(TUF_OAUTH_POLICY_NAME),
            nameof(TUF_OAUTH_PROMPT),
            nameof(TUF_OAUTH_TENANT_ID),
            nameof(TUF_OAUTH_APPLICATION_ID),
            nameof(TUF_OAUTH_SCOPE),
            nameof(TUF_OAUTH_CLIENT_ID),
            nameof(TUF_OAUTH_REDIRECT_URL),
            nameof(TUF_OAUTH_BASE_URL)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue.ToString() : null;
            switch (attribute)
            {
                case nameof(TUF_SEARCH_API_URL):
                    TUF_SEARCH_API_URL = contextValue!;
                    break;
                case nameof(TUF_OCP_APIM_SUBSCRIPTION_KEY):
                    TUF_OCP_APIM_SUBSCRIPTION_KEY = contextValue!;
                    break;
                case nameof(TUF_USERNAME):
                    TUF_USERNAME = (!username.IsNullOrEmpty() ? username : contextValue)!;
                    break;
                case nameof(TUF_PASSWORD):
                    TUF_PASSWORD = (!password.IsNullOrEmpty() ? password : (!contextValue.IsNullOrEmpty() ? Encryption.TryDecrypt(contextValue) : null))!;
                    break;
                case nameof(TUF_OAUTH_POLICY_NAME):
                    TUF_OAUTH_POLICY_NAME = contextValue!;
                    break;
                case nameof(TUF_OAUTH_PROMPT):
                    TUF_OAUTH_PROMPT = contextValue!;
                    break;
                case nameof(TUF_OAUTH_TENANT_ID):
                    TUF_OAUTH_TENANT_ID = contextValue!;
                    break;
                case nameof(TUF_OAUTH_APPLICATION_ID):
                    TUF_OAUTH_APPLICATION_ID = contextValue!;
                    break;
                case nameof(TUF_OAUTH_SCOPE):
                    TUF_OAUTH_SCOPE = contextValue!;
                    break;
                case nameof(TUF_OAUTH_CLIENT_ID):
                    TUF_OAUTH_CLIENT_ID = contextValue!;
                    break;
                case nameof(TUF_OAUTH_REDIRECT_URL):
                    TUF_OAUTH_REDIRECT_URL = contextValue!;
                    break;
                case nameof(TUF_OAUTH_BASE_URL):
                    TUF_OAUTH_BASE_URL = contextValue!;
                    break;
            }
        });
    }
}
