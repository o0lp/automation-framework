using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.CommittedWorkItems.V1.Models;

/// <summary>
/// Represents the data required to insert a committed work item.
/// </summary>
public class CommittedWorkItemsInsert
{
    /// <summary>
    /// Gets or sets the ReleaseDefinitionId.
    /// </summary>
    public string ReleaseDefinitionId { get; set; }

    /// <summary>
    /// Gets or sets the ReleaseName.
    /// </summary>
    [Required]
    public string ReleaseName { get; set; }

    /// <summary>
    /// Gets or sets the Url.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the EnvironmentDefinitionId.
    /// </summary>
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
    [Required]
    public string WorkItemId { get; set; }

    /// <summary>
    /// Gets or sets the Type.
    /// </summary>
    [Required]
    public string Type { get; set; }

    /// <summary>
    /// Gets or sets the Title.
    /// </summary>
    [Required]
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the State.
    /// </summary>
    [Required]
    public string State { get; set; }

    /// <summary>
    /// Gets or sets the AreaPath.
    /// </summary>
    [Required]
    public string AreaPath { get; set; }

    /// <summary>
    /// Gets or sets the IterationPath.
    /// </summary>
    [Required]
    public string IterationPath { get; set; }

    /// <summary>
    /// Gets or sets the ScheduledRelease.
    /// </summary>
    public string ScheduledRelease { get; set; }

    /// <summary>
    /// Gets or sets the ReleaseIdentifier.
    /// </summary>
    [Required]
    public string ReleaseIdentifier { get; set; }
}