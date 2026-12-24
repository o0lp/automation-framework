#nullable enable

// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides static properties for Employer Place MUW OAuth B2C authorization settings.
/// </summary>
public class EmployerPlaceMuwSettings
{
    /// <summary>
    /// The base URL for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The client ID for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_CLIENT_ID { get; set; } = null!;

    /// <summary>
    /// The password for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_PASSWORD { get; set; } = null!;

    /// <summary>
    /// The policy name for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_POLICY_NAME { get; set; } = null!;

    /// <summary>
    /// The prompt for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_PROMPT { get; set; } = null!;

    /// <summary>
    /// The redirect URL for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_REDIRECT_URL { get; set; } = null!;

    /// <summary>
    /// The scope for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_SCOPE { get; set; } = null!;

    /// <summary>
    /// The tenant ID for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_TENANT_ID { get; set; } = null!;

    /// <summary>
    /// The username for Employer Place MUW OAuth B2C.
    /// </summary>
    public static string EMPLOYER_PLACE_MUW_OAUTH_B2C_USERNAME { get; set; } = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="EmployerPlaceMuwSettings"/> class using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing Employer Place MUW OAuth B2C settings.</param>
    public EmployerPlaceMuwSettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_BASE_URL),
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_CLIENT_ID),
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_PASSWORD),
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_POLICY_NAME),
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_PROMPT),
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_REDIRECT_URL),
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_SCOPE),
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_TENANT_ID),
            nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_USERNAME)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue?.ToString() : null;
            switch (attribute)
            {
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_BASE_URL):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_BASE_URL = contextValue!;
                    break;
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_CLIENT_ID):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_CLIENT_ID = contextValue!;
                    break;
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_PASSWORD):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_PASSWORD = Encryption.TryDecrypt(contextValue!);
                    break;
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_POLICY_NAME):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_POLICY_NAME = contextValue!;
                    break;
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_PROMPT):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_PROMPT = contextValue!;
                    break;
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_REDIRECT_URL):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_REDIRECT_URL = contextValue!;
                    break;
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_SCOPE):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_SCOPE = contextValue!;
                    break;
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_TENANT_ID):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_TENANT_ID = contextValue!;
                    break;
                case nameof(EMPLOYER_PLACE_MUW_OAUTH_B2C_USERNAME):
                    EMPLOYER_PLACE_MUW_OAUTH_B2C_USERNAME = contextValue!;
                    break;
            }
        });
    }
}
