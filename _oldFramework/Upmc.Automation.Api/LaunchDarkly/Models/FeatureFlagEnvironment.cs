// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the configuration and state of a feature flag in a specific environment.
/// </summary>
public class FeatureFlagEnvironment
{
    /// <summary>
    /// Gets or sets a value indicating whether the flag is enabled in this environment.
    /// </summary>
    public bool on { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the flag is archived in this environment.
    /// </summary>
    public bool archived { get; set; }

    /// <summary>
    /// Gets or sets the salt value used for percentage rollouts.
    /// </summary>
    public string salt { get; set; }

    /// <summary>
    /// Gets or sets the selector value for this environment configuration.
    /// </summary>
    public string sel { get; set; }

    /// <summary>
    /// Gets or sets the Unix millisecond timestamp of the last modification.
    /// </summary>
    public long lastModified { get; set; }

    /// <summary>
    /// Gets or sets the version of this environment configuration.
    /// </summary>
    public int version { get; set; }

    /// <summary>
    /// Gets or sets the site link for this environment configuration.
    /// </summary>
    public FeatureFlagLink _site { get; set; }

    /// <summary>
    /// Gets or sets the display name of the environment.
    /// </summary>
    public string _environmentName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether events are tracked for this flag.
    /// </summary>
    public bool trackEvents { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether fallthrough events are tracked.
    /// </summary>
    public bool trackEventsFallthrough { get; set; }

    /// <summary>
    /// Gets or sets the individual user targets for this flag.
    /// </summary>
    public FeatureFlagTarget[] targets { get; set; }

    /// <summary>
    /// Gets or sets the context-based targets for this flag.
    /// </summary>
    public FeatureFlagTarget[] contextTargets { get; set; }

    /// <summary>
    /// Gets or sets the targeting rules for this flag.
    /// </summary>
    public object[] rules { get; set; }

    /// <summary>
    /// Gets or sets the fallthrough rule applied when no targeting rule matches.
    /// </summary>
    public FeatureFlagFallthrough fallthrough { get; set; }

    /// <summary>
    /// Gets or sets the zero-based index of the variation served when the flag is off.
    /// </summary>
    public int offVariation { get; set; }

    /// <summary>
    /// Gets or sets the list of prerequisite flags that must be satisfied before
    /// this flag's targeting rules are evaluated.
    /// </summary>
    public FeatureFlagPrerequisite[] prerequisites { get; set; }

    /// <summary>
    /// Gets or sets the summary of targeting rules and variation counts.
    /// </summary>
    public FeatureFlagSummary _summary { get; set; }
}
