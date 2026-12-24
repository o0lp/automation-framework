// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents a prerequisite flag that must be serving a specific variation
/// before its dependent flag can be evaluated normally.
/// </summary>
/// <remarks>
/// If the prerequisite is not met, LaunchDarkly serves the dependent flag's
/// <c>offVariation</c> instead of evaluating its targeting rules.
/// </remarks>
public class FeatureFlagPrerequisite
{
    /// <summary>
    /// Gets or sets the key of the prerequisite feature flag.
    /// </summary>
    public string key { get; set; }

    /// <summary>
    /// Gets or sets the zero-based variation index the prerequisite flag must be serving
    /// for this prerequisite to be considered met.
    /// </summary>
    public int variation { get; set; }
}
