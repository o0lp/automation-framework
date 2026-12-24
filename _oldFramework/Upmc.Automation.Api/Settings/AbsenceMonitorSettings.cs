#nullable enable

// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides static properties for the WP Absence Monitor OAuth B2C authorization settings.
/// </summary>
public class AbsenceMonitorSettings
{
    /// <summary>
    /// The base URL for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The client ID for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_CLIENT_ID { get; set; } = null!;

    /// <summary>
    /// The password for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_PASSWORD { get; set; } = null!;

    /// <summary>
    /// The policy name for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_POLICY_NAME { get; set; } = null!;

    /// <summary>
    /// The prompt for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_PROMPT { get; set; } = null!;

    /// <summary>
    /// The redirect URL for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_REDIRECT_URL { get; set; } = null!;

    /// <summary>
    /// The scope for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_SCOPE { get; set; } = null!;

    /// <summary>
    /// The tenant ID for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_TENANT_ID { get; set; } = null!;

    /// <summary>
    /// The username for WP Absence Monitor OAuth B2C.
    /// </summary>
    public static string WP_ABSENCEMONITOR_OAUTH_B2C_USERNAME { get; set; } = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="AbsenceMonitorSettings"/> class using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing WP Absence Monitor OAuth B2C settings.</param>
    public AbsenceMonitorSettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_BASE_URL),
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_CLIENT_ID),
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_PASSWORD),
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_POLICY_NAME),
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_PROMPT),
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_REDIRECT_URL),
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_SCOPE),
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_TENANT_ID),
            nameof(WP_ABSENCEMONITOR_OAUTH_B2C_USERNAME)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue.ToString() : null;
            switch (attribute)
            {
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_BASE_URL):
                    WP_ABSENCEMONITOR_OAUTH_B2C_BASE_URL = contextValue!;
                    break;
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_CLIENT_ID):
                    WP_ABSENCEMONITOR_OAUTH_B2C_CLIENT_ID = contextValue!;
                    break;
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_PASSWORD):
                    WP_ABSENCEMONITOR_OAUTH_B2C_PASSWORD = Encryption.TryDecrypt(contextValue!);
                    break;
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_POLICY_NAME):
                    WP_ABSENCEMONITOR_OAUTH_B2C_POLICY_NAME = contextValue!;
                    break;
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_PROMPT):
                    WP_ABSENCEMONITOR_OAUTH_B2C_PROMPT = contextValue!;
                    break;
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_REDIRECT_URL):
                    WP_ABSENCEMONITOR_OAUTH_B2C_REDIRECT_URL = contextValue!;
                    break;
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_SCOPE):
                    WP_ABSENCEMONITOR_OAUTH_B2C_SCOPE = contextValue!;
                    break;
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_TENANT_ID):
                    WP_ABSENCEMONITOR_OAUTH_B2C_TENANT_ID = contextValue!;
                    break;
                case nameof(WP_ABSENCEMONITOR_OAUTH_B2C_USERNAME):
                    WP_ABSENCEMONITOR_OAUTH_B2C_USERNAME = contextValue!;
                    break;
            }
        });
    }
}
