// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the experiments configuration on a feature flag.
/// </summary>
public class FeatureFlagExperiments
{
    /// <summary>
    /// Gets or sets the zero-based index of the baseline variation for all experiments.
    /// </summary>
    public int baselineIdx { get; set; }

    /// <summary>
    /// Gets or sets the list of experiments associated with this flag.
    /// </summary>
    public FeatureFlagExperimentItem[] items { get; set; }
}
