namespace Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Models;

/// <summary>
/// Represents the data required to insert a new LaunchDarkly feature flag documentation record.
/// </summary>
public class LaunchDarklyDocumentationInsert
{
    /// <summary>
    /// Gets or sets the name of the repository associated with the feature flag.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment for the feature flag (e.g., production, staging).
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the name of the LaunchDarkly feature flag.
    /// </summary>
    public string FlagName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the feature flag is currently on or off.
    /// </summary>
    public bool OnOff { get; set; }

    /// <summary>
    /// Gets or sets the path to the test associated with the feature flag.
    /// </summary>
    public string TestPath { get; set; }
}