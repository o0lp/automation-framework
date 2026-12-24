// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents a single variation of a feature flag.
/// </summary>
public class FeatureFlagVariation
{
    /// <summary>
    /// Gets or sets the variation value.
    /// </summary>
    public object value { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of this variation.
    /// </summary>
    public string _id { get; set; }

    /// <summary>
    /// Gets or sets the human-readable name of this variation.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the description of this variation.
    /// </summary>
    public string description { get; set; }
}
