// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents a single hypermedia link returned by the LaunchDarkly API.
/// </summary>
public class FeatureFlagLink
{
    /// <summary>
    /// Gets or sets the link URL.
    /// </summary>
    public string href { get; set; }

    /// <summary>
    /// Gets or sets the media type of the linked resource.
    /// </summary>
    public string type { get; set; }
}
