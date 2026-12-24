using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Models;

/// <summary>
/// Represents a committed work item record.
/// </summary>
public class CommittedWorkItemsModel
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the ReleaseDefinitionId.
    /// </summary>
    [Required]
    public string ReleaseDefinitionId { get; set; }

    /// <summary>
    /// Gets or sets the ReleaseName.
    /// </summary>
    [Required]
    public string ReleaseName { get; set; }

    /// <summary>
    /// Gets or sets the Url.
    /// </summary>
    [Required]
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the EnvironmentDefinitionId.
    /// </summary>
    [Required]
    public string EnvironmentDefinitionId { get; set; }

    /// <summary>
    /// Gets or sets the PreviousReleaseDefinitionId.
    /// </summary>
    public string PreviousReleaseDefinitionId { get; set; }

    /// <summary>
    /// Gets or sets the ArtifactAlias.
    /// </summary>
    public string ArtifactAlias { get; set; }

    /// <summary>
    /// Gets or sets the WorkItemId.
    /// </summary>
    public string WorkItemId { get; set; }

    /// <summary>
    /// Gets or sets the Type.
    /// </summary>
    public string Type { get; set; }

    /// <summary>
    /// Gets or sets the Title.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the State.
    /// </summary>
    public string State { get; set; }

    /// <summary>
    /// Gets or sets the AreaPath.
    /// </summary>
    public string AreaPath { get; set; }

    /// <summary>
    /// Gets or sets the IterationPath.
    /// </summary>
    public string IterationPath { get; set; }

    /// <summary>
    /// Gets or sets the ScheduledRelease.
    /// </summary>
    public string ScheduledRelease { get; set; }

    /// <summary>
    /// Gets or sets LastRunDate.
    /// </summary>
    public DateTime? LastRunDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this instance is archived.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is archived; otherwise, <c>false</c>.
    /// </value>
    [Required]
    public bool IsArchived { get; set; }

    /// <summary>
    /// Gets or sets the ReleaseIdentifier.
    /// </summary>
    public string ReleaseIdentifier { get; set; }
}