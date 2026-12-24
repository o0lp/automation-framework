namespace Upmc.Automation.Api.LaunchDarkly;

/// <summary>
/// Represents a LaunchDarkly feature flag with associated project and environment keys.
/// </summary>
public class FeatureFlag
{
    /// <summary>
    /// The LaunchDarkly project key associated with this feature flag.
    /// </summary>
    public string ProjectKey = LaunchDarklySettings.LAUNCH_DARKLY_PROJECT_NAME;

    /// <summary>
    /// The unique key identifying the feature flag.
    /// </summary>
    public string FlagKey { get; set; }

    /// <summary>
    /// The LaunchDarkly environment key where the feature flag is used.
    /// </summary>
    public string Environment = LaunchDarklySettings.LAUNCH_DARKLY_ENVIRONMENT_KEY;
}
