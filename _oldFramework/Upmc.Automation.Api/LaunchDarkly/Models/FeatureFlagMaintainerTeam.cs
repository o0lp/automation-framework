// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the team that maintains a feature flag.
/// </summary>
public class FeatureFlagMaintainerTeam
{
    /// <summary>
    /// Gets or sets the team key.
    /// </summary>
    public string key { get; set; }

    /// <summary>
    /// Gets or sets the team display name.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the hypermedia links for the team.
    /// </summary>
    public FeatureFlagMaintainerTeamLinks _links { get; set; }
}
