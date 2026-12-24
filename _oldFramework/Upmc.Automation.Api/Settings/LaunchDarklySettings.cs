// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides configuration settings for LaunchDarkly.
/// </summary>
public class LaunchDarklySettings
{
    /// <summary>
    /// Gets or sets the LaunchDarkly API key.
    /// </summary>
    public static string LAUNCH_DARKLY_API_KEY { get; set; }

    /// <summary>
    /// Gets or sets the LaunchDarkly API URL.
    /// </summary>
    public static string LAUNCH_DARKLY_API_URL { get; set; }

    /// <summary>
    /// Gets or sets the LaunchDarkly project name.
    /// </summary>
    public static string LAUNCH_DARKLY_PROJECT_NAME { get; set; }

    /// <summary>
    /// Gets or sets the LaunchDarkly environment key.
    /// </summary>
    public static string LAUNCH_DARKLY_ENVIRONMENT_KEY { get; set; }

    /// <summary>
    /// Gets or sets the LaunchDarkly automation environment name.
    /// </summary>
    public static string LAUNCH_DARKLY_AUTOMATION_ENVIRONMENT_NAME { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="LaunchDarklySettings"/> class using a property dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    public LaunchDarklySettings(IDictionary<string, object> properties)
    {
        SetLaunchDarklySettings(properties);
    }

    /// <summary>
    /// Sets LaunchDarkly settings from a property dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration property values.</param>
    internal static void SetLaunchDarklySettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(LAUNCH_DARKLY_API_KEY),
            nameof(LAUNCH_DARKLY_API_URL),
            nameof(LAUNCH_DARKLY_AUTOMATION_ENVIRONMENT_NAME),
            nameof(LAUNCH_DARKLY_ENVIRONMENT_KEY),
            nameof(LAUNCH_DARKLY_PROJECT_NAME)
        };
        var keysAndValues = attributes
            .Where(properties.ContainsKey)
            .ToDictionary(value => value, value => properties.TryGetValue(value, out var pValue) ? pValue!.ToString() : null);

        foreach (var (key, contextValue) in keysAndValues)
        {
            switch (key)
            {
                case nameof(LAUNCH_DARKLY_API_KEY):
                    LAUNCH_DARKLY_API_KEY = contextValue;
                    break;
                case nameof(LAUNCH_DARKLY_API_URL):
                    LAUNCH_DARKLY_API_URL = contextValue;
                    break;
                case nameof(LAUNCH_DARKLY_AUTOMATION_ENVIRONMENT_NAME):
                    LAUNCH_DARKLY_AUTOMATION_ENVIRONMENT_NAME = contextValue;
                    break;
                case nameof(LAUNCH_DARKLY_ENVIRONMENT_KEY):
                    LAUNCH_DARKLY_ENVIRONMENT_KEY = contextValue;
                    break;
                case nameof(LAUNCH_DARKLY_PROJECT_NAME):
                    LAUNCH_DARKLY_PROJECT_NAME = contextValue;
                    break;
            }
        }
    }
}