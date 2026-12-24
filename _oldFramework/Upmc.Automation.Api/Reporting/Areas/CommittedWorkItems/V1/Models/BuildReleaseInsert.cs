using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Models;

/// <summary>
/// Represents the data required to insert a build or release record.
/// </summary>
public class BuildReleaseInsert
{
    /// <summary>
    /// Gets or sets a value indicating whether this is a build.
    /// </summary>
    public bool IsBuild { get; set; }

    /// <summary>
    /// Gets or sets the build identifier.
    /// </summary>
    public int BuildId { get; set; }

    /// <summary>
    /// Gets or sets the release definition identifier.
    /// </summary>
    public int ReleaseDefinitionId { get; set; }

    /// <summary>
    /// Gets or sets the environment definition identifier.
    /// </summary>
    public int EnvironmentDefinitionId { get; set; }

    /// <summary>
    /// Gets or sets the URL.
    /// </summary>
    [Required]
    public string Url { get; set; }
}