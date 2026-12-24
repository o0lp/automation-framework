#nullable enable
// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides static properties for SalesForce OAuth and Trust Framework authorization settings.
/// </summary>
public class SalesForceSettings
{
    /// <summary>
    /// The SalesForce file service URL.
    /// </summary>
    public static string SALES_FORCE_FILE_URL { get; set; } = null!;

    /// <summary>
    /// The SalesForce instance URL.
    /// </summary>
    public static string SALES_FORCE_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The shared secret used to generate SalesForce TOTP verification codes.
    /// </summary>
    public static string SALES_FORCE_TOTP_SECRET { get; set; } = null!;

    /// <summary>
    /// Specifies whether errors encountered during Salesforce TOTP operations are thrown.
    /// </summary>
    public static bool SALES_FORCE_TOTP_THROW_ON_ERROR { get; set; } = true;

    /// <summary>
    /// The base URL for Trust Framework OAuth B2C flow.
    /// </summary>
    public static string TRUST_FRAMEWORK_OAUTH_B2C_BASE_URL { get; set; } = null!;

    /// <summary>
    /// The policy name for Trust Framework OAuth B2C flow.
    /// </summary>
    public static string TRUST_FRAMEWORK_OAUTH_B2C_POLICY_NAME { get; set; } = null!;

    /// <summary>
    /// The tenant ID for Trust Framework OAuth B2C flow.
    /// </summary>
    public static string TRUST_FRAMEWORK_OAUTH_B2C_TENANT_ID { get; set; } = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="SalesForceSettings"/> class using the provided properties.
    /// </summary>
    /// <param name="properties">A dictionary containing SalesForce authorization settings.</param>
    public SalesForceSettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(SALES_FORCE_BASE_URL),
            nameof(SALES_FORCE_FILE_URL),
            nameof(SALES_FORCE_TOTP_SECRET),
            nameof(TRUST_FRAMEWORK_OAUTH_B2C_BASE_URL),
            nameof(TRUST_FRAMEWORK_OAUTH_B2C_POLICY_NAME),
            nameof(TRUST_FRAMEWORK_OAUTH_B2C_TENANT_ID)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue.ToString() : null;
            switch (attribute)
            {
                case nameof(SALES_FORCE_BASE_URL):
                    SALES_FORCE_BASE_URL = contextValue!;
                    break;
                case nameof(SALES_FORCE_FILE_URL):
                    SALES_FORCE_FILE_URL = contextValue!;
                    break;
                case nameof(SALES_FORCE_TOTP_SECRET):
                    SALES_FORCE_TOTP_SECRET = contextValue!;
                    break;
                case nameof(TRUST_FRAMEWORK_OAUTH_B2C_BASE_URL):
                    TRUST_FRAMEWORK_OAUTH_B2C_BASE_URL = contextValue!;
                    break;
                case nameof(TRUST_FRAMEWORK_OAUTH_B2C_POLICY_NAME):
                    TRUST_FRAMEWORK_OAUTH_B2C_POLICY_NAME = contextValue!;
                    break;
                case nameof(TRUST_FRAMEWORK_OAUTH_B2C_TENANT_ID):
                    TRUST_FRAMEWORK_OAUTH_B2C_TENANT_ID = contextValue!;
                    break;
            }
        });
    }
}