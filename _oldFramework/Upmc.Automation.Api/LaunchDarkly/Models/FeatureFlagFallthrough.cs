// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the fallthrough rule for a flag environment (variation served when no rule matches).
/// </summary>
public class FeatureFlagFallthrough
{
    /// <summary>
    /// Gets or sets the zero-based variation index used when no targeting rule matches.
    /// </summary>
    public int variation { get; set; }
}
