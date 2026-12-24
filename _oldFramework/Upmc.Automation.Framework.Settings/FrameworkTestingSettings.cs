// ReSharper disable InconsistentNaming

using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Upmc.Automation.Domain.Utilities;
using Upmc.Automation.Framework.Settings.TestData;

namespace Upmc.Automation.Framework.Settings;

// ═══════════════════════════════════════════════════════════════════════════════════════════════
// IMPORTANT: FRAMEWORK TESTING SETUP - NOT FOR CONSUMER USE
// ═══════════════════════════════════════════════════════════════════════════════════════════════
// 
// This manual setup using FrameworkTestingSettings is ONLY required for framework internal testing.
// This is to mimic the settings that consumer teams will have in their .runsettings files,
// Which are populated from your teams variable groups / templates.
//
// ═══════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Provides static properties for framework testing settings.
/// </summary>
public class FrameworkTestingSettings
{
    /// <summary>
    /// Gets or sets the Angular Dev URL.
    /// </summary>
    public static string ANGULAR_DEV_URL { get; set; }

    /// <summary>
    /// Gets or sets the Angular JS Form URL.
    /// </summary>
    public static string ANGULAR_JS_FORM_URL { get; set; }

    /// <summary>
    /// Gets or sets the Angular JS Search Filter URL.
    /// </summary>
    public static string ANGULAR_JS_SEARCH_FILTER_URL { get; set; }

    /// <summary>
    /// Gets or sets the Angular JS URL.
    /// </summary>
    public static string ANGULAR_JS_URL { get; set; }

    /// <summary>
    /// Base URL for the Admin Portal application.
    /// Maps to: &lt;Parameter name="ADMIN_PORTAL_APP_URL" /&gt; in .runsettings.
    /// </summary>
    public static string ADMIN_PORTAL_APP_URL { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC username.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_USER_NAME { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC user password.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_USER_PASSWORD { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC policy name.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_POLICY_NAME { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC prompt.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_PROMPT { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC tenant ID.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_TENANT_ID { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC application ID.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_APPLICATION_ID { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC scope.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_SCOPE { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC client ID.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_CLIENT_ID { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC redirect URL.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_REDIRECT_URL { get; set; }

    /// <summary>
    /// Gets or sets the Admin Portal OAuth ROPC base URL.
    /// </summary>
    public static string ADMIN_PORTAL_OAUTH_ROPC_BASE_URL { get; set; }

    /// <summary>
    /// Gets or sets the App Notifications API URL (Salesforce).
    /// </summary>
    public static string APP_NOTIFICATIONS_API_URL_SF { get; set; }

    /// <summary>
    /// Gets or sets the App Notifications API URL (APIM).
    /// </summary>
    public static string APP_NOTIFICATIONS_API_URL_APIM { get; set; }

    /// <summary>
    /// Gets or sets the internal framework settings used for testing purposes.
    /// </summary>
    public static string APP_SETTINGS_FRAMEWORK_INTERNAL => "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";

    /// <summary>
    /// CTQA automation account password.
    /// Maps to: &lt;Parameter name="CTQA_PASSWORD" /&gt; in .runsettings.
    /// </summary>
    public static string CTQA_PASSWORD { get; set; }

    /// <summary>
    /// CTQA automation account username.
    /// Maps to: &lt;Parameter name="CTQA_USER_NAME" /&gt; in .runsettings.
    /// </summary>
    public static string CTQA_USER_NAME { get; set; }

    /// <summary>
    /// Gets or sets the Employer Place URL for testing purposes.
    /// </summary>
    public static string EMPLOYER_PLACE_URL { get; set; }

    /// <summary>
    /// Gets or sets the HP Admin Service URL for testing purposes.
    /// </summary>
    public static string HP_ADMIN_SVC_URL { get; set; }

    /// <summary>
    /// Gets or sets the HP Login URL for testing purposes.
    /// </summary>
    public static string HP_LOGIN_URL { get; set; }

    /// <summary>
    /// Gets or sets the HP Service URL for testing purposes.
    /// </summary>
    public static string HP_SVC_URL { get; set; }

    /// <summary>
    /// Gets or sets the URL of the HP web resource.
    /// </summary>
    public static string HP_WEB_URL { get; set; }

    /// <summary>
    /// Gets or sets the JSON Placeholder URL.
    /// </summary>
    public static string JSON_PLACEHOLDER_URL { get; set; }

    /// <summary>
    /// Gets or sets the Pipeline POC URL.
    /// </summary>
    public static string PIPELINE_POC_URL { get; set; }

    /// <summary>
    /// Gets or sets the Contact Center Dashboard API key.
    /// </summary>
    public static string PRODUCT_CONTACT_CENTER_DASHBOARD_API_KEY { get; set; }

    /// <summary>
    /// Gets or sets the Contact Center Dashboard Ocp-Apim subscription key.
    /// </summary>
    public static string PRODUCT_CONTACT_CENTER_DASHBOARD_OCP_APIM_SUBSCRIPTION_KEY { get; set; }

    /// <summary>
    /// Gets or sets the URL used for reflection operations.
    /// </summary>
    public static string REFLECT_URL { get; set; }

    /// <summary>
    /// Gets or sets the Selenium Dev URL.
    /// </summary>
    public static string SELENIUM_DEV_URL { get; set; }

    /// <summary>
    /// Gets or sets the Selenium HQ URL.
    /// </summary>
    public static string SELENIUM_HQ_URL { get; set; }

    /// <summary>
    /// Gets or sets The Internet URL.
    /// </summary>
    public static string THE_INTERNET_URL { get; set; }

    /// <summary>
    /// Gets or sets the UPMC Health Plan URL.
    /// </summary>
    public static string UPMC_HEALTH_PLAN_URL { get; set; }

    /// <summary>
    /// Gets or sets the UPMC URL for testing purposes.
    /// </summary>
    public static string UPMC_URL { get; set; }

    /// <summary>
    /// Returns a random test site URL from the available site list.
    /// </summary>
    /// <returns>A random test site URL as a string.</returns>
    public static string GetRandomTestSite() => SiteList.PickRandom();

    /// <summary>
    /// Gets the list of available test site URLs.
    /// </summary>
    public static IEnumerable<string> SiteList =>
    [
        ANGULAR_DEV_URL,
        ANGULAR_JS_FORM_URL,
        ANGULAR_JS_SEARCH_FILTER_URL,
        ANGULAR_JS_URL,
        EMPLOYER_PLACE_URL,
        JSON_PLACEHOLDER_URL,
        PIPELINE_POC_URL,
        REFLECT_URL,
        SELENIUM_DEV_URL,
        SELENIUM_HQ_URL,
        THE_INTERNET_URL,
        UPMC_HEALTH_PLAN_URL,
        UPMC_URL
    ];

    /// <summary>
    /// Initializes static framework testing settings from the provided properties dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing framework testing configuration values.</param>
    public FrameworkTestingSettings(IDictionary<string, object> properties)
    {
        // attributes is an explicit list of the .runsettings parameter names this class cares about.
        // Iterating a known list rather than looping over all properties means:
        //   - The code is explicit about what it expects — easy to see at a glance what is required
        //   - Unrecognised parameters in the .runsettings file are silently ignored (no noise)
        //   - Adding a new setting is a two-step process: add the nameof() here, add a case below
        var attributes = new List<string>
        {
            nameof(ANGULAR_DEV_URL),
            nameof(ANGULAR_JS_FORM_URL),
            nameof(ANGULAR_JS_SEARCH_FILTER_URL),
            nameof(ANGULAR_JS_URL),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_APPLICATION_ID),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_BASE_URL),
            nameof(APP_NOTIFICATIONS_API_URL_SF),
            nameof(APP_NOTIFICATIONS_API_URL_APIM),
            nameof(ADMIN_PORTAL_APP_URL),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_CLIENT_ID),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_POLICY_NAME),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_PROMPT),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_REDIRECT_URL),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_SCOPE),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_TENANT_ID),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_USER_NAME),
            nameof(ADMIN_PORTAL_OAUTH_ROPC_USER_PASSWORD),
            nameof(CTQA_PASSWORD),
            nameof(CTQA_USER_NAME),
            nameof(EMPLOYER_PLACE_URL),
            nameof(HP_ADMIN_SVC_URL),
            nameof(HP_LOGIN_URL),
            nameof(HP_SVC_URL),
            nameof(HP_WEB_URL),
            nameof(JSON_PLACEHOLDER_URL),
            nameof(PIPELINE_POC_URL),
            nameof(PRODUCT_CONTACT_CENTER_DASHBOARD_API_KEY),
            nameof(PRODUCT_CONTACT_CENTER_DASHBOARD_OCP_APIM_SUBSCRIPTION_KEY),
            nameof(REFLECT_URL),
            nameof(SELENIUM_DEV_URL),
            nameof(SELENIUM_HQ_URL),
            nameof(THE_INTERNET_URL),
            nameof(UPMC_HEALTH_PLAN_URL),
            nameof(UPMC_URL)
        };
        // TryGetValue safely attempts to read the parameter from TestContext.Properties.
        // If the key does not exist in the .runsettings file, tValue is null and
        // contextValue becomes null — no KeyNotFoundException is thrown.
        // tValue?.ToString() handles the case where the value exists but is null/empty.
        //
        // contextValue is now either:
        //   - The string value from the .runsettings <Parameter name="..." value="..." />
        //   - null, if the parameter was omitted from the .runsettings file entirely
        var keysAndValues = attributes
            .Where(properties.ContainsKey)
            .ToDictionary(value => value, value => properties.TryGetValue(value, out var pValue) ? pValue!.ToString() : null);

        foreach (var (attribute, contextValue) in keysAndValues)
        {
            // Each case assigns contextValue to the matching static property.
            // Static properties are used so any class in the assembly can read the value
            // directly (e.g., FrameworkTestingSettings.ANGULAR_DEV_URL) without needing an instance.
            switch (attribute)
            {
                case nameof(ANGULAR_DEV_URL):
                    ANGULAR_DEV_URL = contextValue;
                    break;
                case nameof(ANGULAR_JS_FORM_URL):
                    ANGULAR_JS_FORM_URL = contextValue;
                    break;
                case nameof(ANGULAR_JS_SEARCH_FILTER_URL):
                    ANGULAR_JS_SEARCH_FILTER_URL = contextValue;
                    break;
                case nameof(ANGULAR_JS_URL):
                    ANGULAR_JS_URL = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_APP_URL):
                    ADMIN_PORTAL_APP_URL = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_APPLICATION_ID):
                    ADMIN_PORTAL_OAUTH_ROPC_APPLICATION_ID = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_BASE_URL):
                    ADMIN_PORTAL_OAUTH_ROPC_BASE_URL = contextValue;
                    break;
                case nameof(APP_NOTIFICATIONS_API_URL_SF):
                    APP_NOTIFICATIONS_API_URL_SF = contextValue;
                    break;
                case nameof(APP_NOTIFICATIONS_API_URL_APIM):
                    APP_NOTIFICATIONS_API_URL_APIM = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_CLIENT_ID):
                    ADMIN_PORTAL_OAUTH_ROPC_CLIENT_ID = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_POLICY_NAME):
                    ADMIN_PORTAL_OAUTH_ROPC_POLICY_NAME = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_PROMPT):
                    ADMIN_PORTAL_OAUTH_ROPC_PROMPT = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_REDIRECT_URL):
                    ADMIN_PORTAL_OAUTH_ROPC_REDIRECT_URL = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_SCOPE):
                    ADMIN_PORTAL_OAUTH_ROPC_SCOPE = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_TENANT_ID):
                    ADMIN_PORTAL_OAUTH_ROPC_TENANT_ID = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_USER_NAME):
                    ADMIN_PORTAL_OAUTH_ROPC_USER_NAME = contextValue;
                    break;
                case nameof(ADMIN_PORTAL_OAUTH_ROPC_USER_PASSWORD):
                    ADMIN_PORTAL_OAUTH_ROPC_USER_PASSWORD = Encryption.TryDecrypt(contextValue);
                    break;
                case nameof(CTQA_PASSWORD):
                    CTQA_PASSWORD = contextValue;
                    break;
                case nameof(CTQA_USER_NAME):
                    CTQA_USER_NAME = contextValue;
                    break;
                case nameof(EMPLOYER_PLACE_URL):
                    EMPLOYER_PLACE_URL = contextValue;
                    break;
                case nameof(HP_ADMIN_SVC_URL):
                    HP_ADMIN_SVC_URL = contextValue;
                    break;
                case nameof(HP_LOGIN_URL):
                    HP_LOGIN_URL = contextValue;
                    break;
                case nameof(HP_SVC_URL):
                    HP_SVC_URL = contextValue;
                    break;
                case nameof(HP_WEB_URL):
                    HP_WEB_URL = contextValue;
                    break;
                case nameof(JSON_PLACEHOLDER_URL):
                    JSON_PLACEHOLDER_URL = contextValue;
                    break;
                case nameof(PIPELINE_POC_URL):
                    PIPELINE_POC_URL = contextValue;
                    break;
                case nameof(PRODUCT_CONTACT_CENTER_DASHBOARD_API_KEY):
                    PRODUCT_CONTACT_CENTER_DASHBOARD_API_KEY = contextValue;
                    break;
                case nameof(PRODUCT_CONTACT_CENTER_DASHBOARD_OCP_APIM_SUBSCRIPTION_KEY):
                    PRODUCT_CONTACT_CENTER_DASHBOARD_OCP_APIM_SUBSCRIPTION_KEY = contextValue;
                    break;
                case nameof(REFLECT_URL):
                    REFLECT_URL = contextValue;
                    break;
                case nameof(SELENIUM_DEV_URL):
                    SELENIUM_DEV_URL = contextValue;
                    break;
                case nameof(SELENIUM_HQ_URL):
                    SELENIUM_HQ_URL = contextValue;
                    break;
                case nameof(THE_INTERNET_URL):
                    THE_INTERNET_URL = contextValue;
                    break;
                case nameof(UPMC_HEALTH_PLAN_URL):
                    UPMC_HEALTH_PLAN_URL = contextValue;
                    break;
                case nameof(UPMC_URL):
                    UPMC_URL = contextValue;
                    break;
            }
        }
    }

    /// <summary>
    /// sets static framework testing settings by initializing a new instance of the FrameworkTestingSettings class with the provided properties dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing framework testing configuration values.</param>
    public static void SetFrameworkTestingSettings(IDictionary<string, object> properties)
    {
        _ = new FrameworkTestingSettings(properties);
    }

    /// <summary>
    /// gets the application settings by decrypting the internal framework settings and deserializing the resulting JSON into an AppSettings object.
    /// </summary>
    /// <returns></returns>
    public static AppSettings GetAppSettings()
    {
        var json = Encryption.TryDecrypt(APP_SETTINGS_FRAMEWORK_INTERNAL);
        var options = GetJsonSerializerOptions();
        return JsonSerializer.Deserialize<AppSettings>(json, options);
    }

    private static JsonSerializerOptions GetJsonSerializerOptions() => new JsonSerializerOptions
    {
        Converters = { new JsonStringEnumConverter() }
    };
}