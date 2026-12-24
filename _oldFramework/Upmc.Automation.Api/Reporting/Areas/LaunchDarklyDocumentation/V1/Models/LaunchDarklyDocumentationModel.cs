using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.LaunchDarklyDocumentation.V1.Models;

/// <summary>
/// Represents documentation details for a LaunchDarkly feature flag, including repository, environment, status, and test information.
/// </summary>
public class LaunchDarklyDocumentationModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the documentation entry.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository associated with the feature flag.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment where the feature flag is used (e.g., production, staging).
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the name of the LaunchDarkly feature flag.
    /// </summary>
    public string FlagName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the feature flag is currently on or off.
    /// </summary>
    [Required]
    public bool OnOff { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the feature flag is currently running.
    /// </summary>
    [Required]
    public bool IsRunning { get; set; }

    /// <summary>
    /// Gets or sets the path to the test associated with the feature flag.
    /// </summary>
    public string TestPath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the feature flag documentation is archived.
    /// </summary>
    [Required]
    public bool IsArchived { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the documentation was last updated.
    /// </summary>
    public DateTime? LastUpdated { get; set; }
}