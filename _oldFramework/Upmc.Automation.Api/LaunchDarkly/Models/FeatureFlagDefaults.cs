// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the default on/off variation indices for a feature flag.
/// </summary>
public class FeatureFlagDefaults
{
    /// <summary>
    /// Gets or sets the index of the variation served when the flag is on.
    /// </summary>
    public int onVariation { get; set; }

    /// <summary>
    /// Gets or sets the index of the variation served when the flag is off.
    /// </summary>
    public int offVariation { get; set; }
}
