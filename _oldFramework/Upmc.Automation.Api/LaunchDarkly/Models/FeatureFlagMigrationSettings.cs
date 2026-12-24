// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.LaunchDarkly.Models;

/// <summary>
/// Represents migration-specific settings for a feature flag.
/// </summary>
public class FeatureFlagMigrationSettings
{
    /// <summary>
    /// Gets or sets the context kind used for migration targeting.
    /// </summary>
    public string contextKind { get; set; }

    /// <summary>
    /// Gets or sets the total number of migration stages.
    /// </summary>
    public int stageCount { get; set; }
}
