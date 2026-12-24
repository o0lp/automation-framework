// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents a per-variation breakdown within the environment summary.
/// </summary>
public class FeatureFlagVariationSummary
{
    /// <summary>
    /// Gets or sets the number of targeting rules serving this variation.
    /// </summary>
    public int rules { get; set; }

    /// <summary>
    /// Gets or sets the number of null/empty rules serving this variation.
    /// </summary>
    public int nullRules { get; set; }

    /// <summary>
    /// Gets or sets the number of individual user targets serving this variation.
    /// </summary>
    public int targets { get; set; }

    /// <summary>
    /// Gets or sets the number of context targets serving this variation.
    /// </summary>
    public int contextTargets { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this variation is the fallthrough.
    /// </summary>
    public bool isFallthrough { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this variation is the off variation.
    /// </summary>
    public bool isOff { get; set; }
}
