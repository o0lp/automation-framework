// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Domain.Settings;

/// <summary>
/// Provides static properties for domain settings.
/// </summary>
public class DomainSettings
{
    /// <summary>
    /// Defines the default pinned axe-core CDN URL used when no override is provided.
    /// </summary>
    public const string DEFAULT_AXE_SCRIPT_URL = "https://cdnjs.cloudflare.com/ajax/libs/axe-core/4.10.2/axe.min.js";

    /// <summary>
    /// Gets or sets the axe-core script URL used for runtime accessibility checks.
    /// </summary>
    public static string AXE_SCRIPT_URL { get; set; } = DEFAULT_AXE_SCRIPT_URL;

    /// <summary>
    /// Gets or sets the base URI for API endpoints.
    /// </summary>
    public static string API_BASE_URI { get; set; }

    /// <summary>
    /// Gets or sets the full API URI.
    /// </summary>
    public static string API_URI { get; set; }

    /// <summary>
    /// Gets or sets the automation environment name (e.g., "tst", "stg", "prd").
    /// </summary>
    public static string AUTOMATION_ENVIRONMENT_NAME { get; set; }

    /// <summary>
    /// Gets or sets the default URI for testing.
    /// </summary>
    public static string DEFAULT_URI { get; set; }

    /// <summary>
    /// Gets or sets whether observed calls recorder is enabled. Defaults to true.
    /// This is an opt-out setting, meaning that if the property is not specified in the configuration, it will default to true.
    /// </summary>
    public static bool ENABLE_OBSERVED_CALLS_RECORDER { get; set; } = true;

    /// <summary>
    /// Gets or sets whether observed navigation recorder is enabled. Defaults to true.
    /// This is an opt-out setting, meaning that if the property is not specified in the configuration, it will default to true.
    /// </summary>
    public static bool ENABLE_OBSERVED_NAVIGATION_RECORDER { get; set; } = true;

    /// <summary>
    /// Gets or sets whether output logs are enabled. Defaults to true.
    /// This is an opt-out setting, meaning that if the property is not specified in the configuration, it will default to true.
    /// </summary>
    public static bool ENABLE_OUTPUT_LOGS { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the tests are running in a pipeline environment.
    /// This is determined by checking for the presence of the "TF_BUILD" environment variable, which is commonly set in Azure DevOps pipelines.
    /// Defaults to true if "TF_BUILD" is set, otherwise false.
    /// </summary>
    public static bool IS_AGENT { get; set; } = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TF_BUILD"));

    /// <summary>
    /// Gets or sets the Microsoft online login URL.
    /// </summary>
    public static string MICROSOFT_ONLINE_LOGIN_URL { get; set; }

    /// <summary>
    /// Gets or sets the repository name.
    /// </summary>
    public static string REPOSITORY_NAME { get; set; }

    /// <summary>
    /// Gets or sets the Swagger documentation URL.
    /// </summary>
    public static string SWAGGER_URL { get; set; }

    /// <summary>
    /// Gets or sets the authentication token endpoint URI.
    /// </summary>
    public static string TOKEN_URI { get; set; }

    /// <summary>
    /// Gets or sets a general-purpose URL.
    /// </summary>
    public static string URL { get; set; }

    /// <summary>
    /// Initializes static domain settings from the provided properties dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing domain configuration values.</param>
    public DomainSettings(IDictionary<string, object> properties)
    {
        // attributes is an explicit list of the .runsettings parameter names this class cares about.
        // Iterating a known list rather than looping over all properties means:
        //   - The code is explicit about what it expects — easy to see at a glance what is required
        //   - Unrecognised parameters in the .runsettings file are silently ignored (no noise)
        //   - Adding a new setting is a two-step process: add the nameof() here, add a case below
        var attributes = new List<string>
        {
            nameof(AXE_SCRIPT_URL),
            nameof(API_BASE_URI),
            nameof(API_URI),
            nameof(AUTOMATION_ENVIRONMENT_NAME),
            nameof(DEFAULT_URI),
            nameof(ENABLE_OBSERVED_CALLS_RECORDER),
            nameof(ENABLE_OBSERVED_NAVIGATION_RECORDER),
            nameof(ENABLE_OUTPUT_LOGS),
            nameof(MICROSOFT_ONLINE_LOGIN_URL),
            nameof(REPOSITORY_NAME),
            nameof(SWAGGER_URL),
            nameof(TOKEN_URI),
            nameof(URL)
        };

        attributes.ForEach(attribute =>
        {
            // TryGetValue safely attempts to read the parameter from TestContext.Properties.
            // If the key does not exist in the .runsettings file, tValue is null and
            // contextValue becomes null — no KeyNotFoundException is thrown.
            // tValue?.ToString() handles the case where the value exists but is null/empty.
            //
            // contextValue is now either:
            //   - The string value from the .runsettings <Parameter name="..." value="..." />
            //   - null, if the parameter was omitted from the .runsettings file entirely
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue?.ToString() : null;

            // Each case assigns contextValue to the matching static property.
            // Static properties are used so any class in the assembly can read the value
            // directly (e.g., DomainSettings.API_URI) without needing a DomainSettings instance.
            switch (attribute)
            {
                case nameof(AXE_SCRIPT_URL):
                    if (!string.IsNullOrWhiteSpace(contextValue))
                    {
                        var trimmedUrl = contextValue.Trim();
                        var isValidUrl = Uri.TryCreate(trimmedUrl, UriKind.Absolute, out var uri)
                                         && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);

                        if (!isValidUrl)
                        {
                            throw new TestException(
                                $"Invalid {nameof(AXE_SCRIPT_URL)} value '{contextValue}'. Provide an absolute http/https URL to axe.min.js.");
                        }

                        AXE_SCRIPT_URL = trimmedUrl;
                    }
                    break;
                case nameof(API_BASE_URI):
                    API_BASE_URI = contextValue;
                    break;
                case nameof(API_URI):
                    API_URI = contextValue;
                    break;
                case nameof(AUTOMATION_ENVIRONMENT_NAME):
                    AUTOMATION_ENVIRONMENT_NAME = contextValue;
                    break;
                case nameof(DEFAULT_URI):
                    DEFAULT_URI = contextValue;
                    break;
                case nameof(ENABLE_OBSERVED_CALLS_RECORDER):
                    // Opt-out setting: defaults to true if the parameter is absent or cannot be parsed.
                    // Set to "false" in .runsettings to explicitly disable call recording.
                    ENABLE_OBSERVED_CALLS_RECORDER = contextValue is null || !bool.TryParse(contextValue, out var observedCallsValue) || observedCallsValue;
                    break;
                case nameof(ENABLE_OBSERVED_NAVIGATION_RECORDER):
                    // Opt-out setting: defaults to true if the parameter is absent or cannot be parsed.
                    // Set to "false" in .runsettings to explicitly disable navigation recording.
                    ENABLE_OBSERVED_NAVIGATION_RECORDER = contextValue is null || !bool.TryParse(contextValue, out var observedNavValue) || observedNavValue;
                    break;
                case nameof(ENABLE_OUTPUT_LOGS):
                    // Opt-out setting: defaults to true if the parameter is absent or cannot be parsed.
                    // Set to "false" in .runsettings to suppress test output logging.
                    ENABLE_OUTPUT_LOGS = contextValue is null || !bool.TryParse(contextValue, out var outputLogsValue) || outputLogsValue;
                    break;
                case nameof(MICROSOFT_ONLINE_LOGIN_URL):
                    MICROSOFT_ONLINE_LOGIN_URL = contextValue;
                    break;
                case nameof(REPOSITORY_NAME):
                    REPOSITORY_NAME = contextValue;
                    break;
                case nameof(SWAGGER_URL):
                    SWAGGER_URL = contextValue;
                    break;
                case nameof(TOKEN_URI):
                    TOKEN_URI = contextValue;
                    break;
                case nameof(URL):
                    URL = contextValue;
                    break;
            }
        });
    }

    /// <summary>
    /// Sets the static domain settings by initializing a new instance of the DomainSettings class with the provided properties dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing domain configuration values.</param>
    public static void SetDomainSettings(IDictionary<string, object> properties)
    {
        _ = new DomainSettings(properties);
    }
}