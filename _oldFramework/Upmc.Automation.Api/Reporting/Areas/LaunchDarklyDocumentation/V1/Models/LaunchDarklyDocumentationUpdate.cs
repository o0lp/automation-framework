using System.ComponentModel;

namespace Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Models;

/// <summary>
/// Represents the model for updating an existing LaunchDarkly feature flag documentation record.
/// </summary>
public class LaunchDarklyDocumentationUpdate
{
    /// <summary>
    /// Gets or sets the name of the LaunchDarkly feature flag.
    /// </summary>
    [DefaultValue("FlagNameFromSql")]
    public string FlagName { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository associated with the feature flag.
    /// </summary>
    [DefaultValue("PC-Tests")]
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment for the feature flag (e.g., production, staging).
    /// </summary>
    [DefaultValue("EnvironmentFromSql")]
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the feature flag is currently on or off.
    /// </summary>
    [DefaultValue(true)]
    public bool OnOff { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the feature flag is currently running.
    /// </summary>
    [DefaultValue(false)]
    public bool IsRunning { get; set; }

    /// <summary>
    /// Gets or sets the path to the test associated with the feature flag (optional).
    /// </summary>
    [DefaultValue("tests/FlagNameFromSql")]
    public string TestPath { get; set; }
}