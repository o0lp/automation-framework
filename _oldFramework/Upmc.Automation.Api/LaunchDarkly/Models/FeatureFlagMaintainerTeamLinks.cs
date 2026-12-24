// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents the _links object on a maintainer team.
/// </summary>
public class FeatureFlagMaintainerTeamLinks
{
    /// <summary>
    /// Gets or sets the link to the parent resource.
    /// </summary>
    public FeatureFlagLink parent { get; set; }

    /// <summary>
    /// Gets or sets the link to the team's roles.
    /// </summary>
    public FeatureFlagLink roles { get; set; }

    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public FeatureFlagLink self { get; set; }
}
