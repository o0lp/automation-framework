// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents a single experiment associated with a feature flag.
/// </summary>
public class FeatureFlagExperimentItem
{
    /// <summary>
    /// Gets or sets the key of the metric used in this experiment.
    /// </summary>
    public string metricKey { get; set; }

    /// <summary>
    /// Gets or sets the list of environment keys in which this experiment runs.
    /// </summary>
    public string[] environments { get; set; }

    /// <summary>
    /// Gets or sets the per-environment experiment settings.
    /// </summary>
    public object _environmentSettings { get; set; }
}
