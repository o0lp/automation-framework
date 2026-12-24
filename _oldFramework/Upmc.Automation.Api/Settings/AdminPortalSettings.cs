#nullable enable

// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides static properties for the Admin Portal OAuth B2C authorization settings.
/// </summary>
public class AdminPortalSettings
{
    /// <summary>
    /// The base URL for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The client ID for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID { get; set; } = null!;

    /// <summary>
    /// The password for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_PASSWORD { get; set; } = null!;

    /// <summary>
    /// The policy name for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME { get; set; } = null!;

    /// <summary>
    /// The prompt for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_PROMPT { get; set; } = null!;

    /// <summary>
    /// The redirect URL for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL { get; set; } = null!;

    /// <summary>
    /// The scope for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_SCOPE { get; set; } = null!;

    /// <summary>
    /// The tenant ID for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_TENANT_ID { get; set; } = null!;

    /// <summary>
    /// The username for Admin Portal OAuth B2C.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_B2C_USERNAME { get; set; } = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminPortalSettings"/> class using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing Admin Portal OAuth B2C settings.</param>
    public AdminPortalSettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(ADMIN_PORTAL_OAUTH_B2C_BASE_URL),
            nameof(ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID),
            nameof(ADMIN_PORTAL_OAUTH_B2C_PASSWORD),
            nameof(ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME),
            nameof(ADMIN_PORTAL_OAUTH_B2C_PROMPT),
            nameof(ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL),
            nameof(ADMIN_PORTAL_OAUTH_B2C_SCOPE),
            nameof(ADMIN_PORTAL_OAUTH_B2C_TENANT_ID),
            nameof(ADMIN_PORTAL_OAUTH_B2C_USERNAME)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue.ToString() : null;
            switch (attribute)
            {
                case nameof(ADMIN_PORTAL_OAUTH_B2C_BASE_URL):
                    ADMIN_PORTAL_OAUTH_B2C_BASE_URL = contextValue!;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID):
                    ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID = contextValue!;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_B2C_PASSWORD):
                    ADMIN_PORTAL_OAUTH_B2C_PASSWORD = Encryption.TryDecrypt(contextValue!);
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME):
                    ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME = contextValue!;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_B2C_PROMPT):
                    ADMIN_PORTAL_OAUTH_B2C_PROMPT = contextValue!;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL):
                    ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL = contextValue!;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_B2C_SCOPE):
                    ADMIN_PORTAL_OAUTH_B2C_SCOPE = contextValue!;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_B2C_TENANT_ID):
                    ADMIN_PORTAL_OAUTH_B2C_TENANT_ID = contextValue!;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_B2C_USERNAME):
                    ADMIN_PORTAL_OAUTH_B2C_USERNAME = contextValue!;
                    break;
            }
        });
    }
}
