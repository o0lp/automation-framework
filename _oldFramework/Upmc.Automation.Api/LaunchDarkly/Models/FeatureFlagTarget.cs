// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents an individual or context target within a flag environment.
/// </summary>
public class FeatureFlagTarget
{
    /// <summary>
    /// Gets or sets the list of targeted context keys or user keys.
    /// </summary>
    public string[] values { get; set; }

    /// <summary>
    /// Gets or sets the zero-based index of the variation served to these targets.
    /// </summary>
    public int variation { get; set; }

    /// <summary>
    /// Gets or sets the context kind for this target (e.g. "user", "device").
    /// </summary>
    public string contextKind { get; set; }
}
