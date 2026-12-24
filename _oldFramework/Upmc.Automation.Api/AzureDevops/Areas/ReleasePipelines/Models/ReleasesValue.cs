namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the details of a single release in a release pipeline.
/// </summary>
public class ReleasesValue
{
    /// <summary>
    /// Gets or sets the unique identifier of the release.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the name of the release.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the status of the release.
    /// </summary>
    public string status { get; set; }

    /// <summary>
    /// Gets or sets the creation date and time of the release.
    /// </summary>
    public DateTime createdOn { get; set; }

    /// <summary>
    /// Gets or sets the last modification date and time of the release.
    /// </summary>
    public DateTime modifiedOn { get; set; }

    /// <summary>
    /// Gets or sets the user who last modified the release.
    /// </summary>
    public ReleasesModifiedBy modifiedBy { get; set; }

    /// <summary>
    /// Gets or sets the user who created the release.
    /// </summary>
    public ReleasesCreatedBy createdBy { get; set; }

    /// <summary>
    /// Gets or sets the user for whom the release was created.
    /// </summary>
    public ReleasesCreatedFor createdFor { get; set; }

    /// <summary>
    /// Gets or sets the variables associated with the release.
    /// </summary>
    public ReleasesVariables variables { get; set; }

    /// <summary>
    /// Gets or sets the variable groups associated with the release.
    /// </summary>
    public object[] variableGroups { get; set; }

    /// <summary>
    /// Gets or sets the release definition details.
    /// </summary>
    public ReleasesReleaseDefinition releaseDefinition { get; set; }

    /// <summary>
    /// Gets or sets the revision number of the release definition.
    /// </summary>
    public int releaseDefinitionRevision { get; set; }

    /// <summary>
    /// Gets or sets the description of the release.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the reason for the release.
    /// </summary>
    public string reason { get; set; }

    /// <summary>
    /// Gets or sets the format string for the release name.
    /// </summary>
    public string releaseNameFormat { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the release should be kept forever.
    /// </summary>
    public bool keepForever { get; set; }

    /// <summary>
    /// Gets or sets the snapshot revision of the release definition.
    /// </summary>
    public int definitionSnapshotRevision { get; set; }

    /// <summary>
    /// Gets or sets the URL to the logs container for the release.
    /// </summary>
    public string logsContainerUrl { get; set; }

    /// <summary>
    /// Gets or sets the URL to the release resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links related to the release.
    /// </summary>
    public ReleasesLinks4 _links { get; set; }

    /// <summary>
    /// Gets or sets the tags associated with the release.
    /// </summary>
    public object[] tags { get; set; }

    /// <summary>
    /// Gets or sets the alias of the triggering artifact.
    /// </summary>
    public object triggeringArtifactAlias { get; set; }

    /// <summary>
    /// Gets or sets the project reference for the release.
    /// </summary>
    public ReleasesProjectReference projectReference { get; set; }

    /// <summary>
    /// Gets or sets the properties associated with the release.
    /// </summary>
    public ReleasesProperties properties { get; set; }
}