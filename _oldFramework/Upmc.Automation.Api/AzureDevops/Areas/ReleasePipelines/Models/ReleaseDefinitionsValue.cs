namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the details of a single release pipeline definition.
/// </summary>
public class ReleaseDefinitionsValue
{
    /// <summary>
    /// Gets or sets the source of the release definition.
    /// </summary>
    public string source { get; set; }

    /// <summary>
    /// Gets or sets the revision number of the release definition.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// Gets or sets the description of the release definition.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the user who created the release definition.
    /// </summary>
    public ReleaseDefinitionsCreatedby createdBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the release definition was created.
    /// </summary>
    public DateTime createdOn { get; set; }

    /// <summary>
    /// Gets or sets the user who last modified the release definition.
    /// </summary>
    public ReleaseDefinitionsModifiedby modifiedBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the release definition was last modified.
    /// </summary>
    public DateTime modifiedOn { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the release definition is deleted.
    /// </summary>
    public bool isDeleted { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the release definition is disabled.
    /// </summary>
    public bool isDisabled { get; set; }

    /// <summary>
    /// Gets or sets the variable groups associated with the release definition.
    /// </summary>
    public object variableGroups { get; set; }

    /// <summary>
    /// Gets or sets the format string for the release name.
    /// </summary>
    public string releaseNameFormat { get; set; }

    /// <summary>
    /// Gets or sets the comment for the release definition.
    /// </summary>
    public string comment { get; set; }

    /// <summary>
    /// Gets or sets the properties associated with the release definition.
    /// </summary>
    public ReleaseDefinitionsProperties properties { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the release definition.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the name of the release definition.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the path of the release definition.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets the project reference for the release definition.
    /// </summary>
    public object projectReference { get; set; }

    /// <summary>
    /// Gets or sets the URL to the release definition resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links related to the release definition.
    /// </summary>
    public ReleaseDefinitions_Links2 _links { get; set; }
}