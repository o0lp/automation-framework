// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the _summary object within a flag environment configuration.
/// </summary>
public class FeatureFlagSummary
{
    /// <summary>
    /// Gets or sets the per-variation breakdown, keyed by variation index (as a string).
    /// </summary>
    public Dictionary<string, FeatureFlagVariationSummary> variations { get; set; }

    /// <summary>
    /// Gets or sets the total number of prerequisites for this environment configuration.
    /// </summary>
    public int prerequisites { get; set; }
}
