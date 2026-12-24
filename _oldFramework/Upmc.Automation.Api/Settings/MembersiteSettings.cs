#nullable enable

// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides static properties for the UPMC MemberSite OAuth B2C authorization settings.
/// </summary>
public class MembersiteSettings
{
    /// <summary>
    /// The base URL for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The client ID for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_CLIENT_ID { get; set; } = null!;

    /// <summary>
    /// The password for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_PASSWORD { get; set; } = null!;

    /// <summary>
    /// The policy name for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_POLICY_NAME { get; set; } = null!;

    /// <summary>
    /// The prompt for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_PROMPT { get; set; } = null!;

    /// <summary>
    /// The redirect URL for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_REDIRECT_URL { get; set; } = null!;

    /// <summary>
    /// The scope for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_SCOPE { get; set; } = null!;

    /// <summary>
    /// The tenant ID for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_TENANT_ID { get; set; } = null!;

    /// <summary>
    /// The username for UPMC MemberSite OAuth B2C.
    /// </summary>
    public static string UPMC_MEMBERSITE_OAUTH_B2C_USERNAME { get; set; } = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="MembersiteSettings"/> class using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing UPMC MemberSite OAuth B2C settings.</param>
    public MembersiteSettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_BASE_URL),
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_CLIENT_ID),
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_PASSWORD),
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_POLICY_NAME),
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_PROMPT),
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_REDIRECT_URL),
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_SCOPE),
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_TENANT_ID),
            nameof(UPMC_MEMBERSITE_OAUTH_B2C_USERNAME)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue.ToString() : null;
            switch (attribute)
            {
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_BASE_URL):
                    UPMC_MEMBERSITE_OAUTH_B2C_BASE_URL = contextValue!;
                    break;
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_CLIENT_ID):
                    UPMC_MEMBERSITE_OAUTH_B2C_CLIENT_ID = contextValue!;
                    break;
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_PASSWORD):
                    UPMC_MEMBERSITE_OAUTH_B2C_PASSWORD = Encryption.TryDecrypt(contextValue!);
                    break;
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_POLICY_NAME):
                    UPMC_MEMBERSITE_OAUTH_B2C_POLICY_NAME = contextValue!;
                    break;
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_PROMPT):
                    UPMC_MEMBERSITE_OAUTH_B2C_PROMPT = contextValue!;
                    break;
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_REDIRECT_URL):
                    UPMC_MEMBERSITE_OAUTH_B2C_REDIRECT_URL = contextValue!;
                    break;
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_SCOPE):
                    UPMC_MEMBERSITE_OAUTH_B2C_SCOPE = contextValue!;
                    break;
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_TENANT_ID):
                    UPMC_MEMBERSITE_OAUTH_B2C_TENANT_ID = contextValue!;
                    break;
                case nameof(UPMC_MEMBERSITE_OAUTH_B2C_USERNAME):
                    UPMC_MEMBERSITE_OAUTH_B2C_USERNAME = contextValue!;
                    break;
            }
        });
    }
}
