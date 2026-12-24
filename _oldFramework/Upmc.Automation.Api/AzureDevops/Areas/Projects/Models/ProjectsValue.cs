namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Represents the details of a single Azure DevOps project.
/// </summary>
public class ProjectsValue
{
    /// <summary>
    /// Gets or sets the unique identifier of the project.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the project.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the project resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the collection to which the project belongs.
    /// </summary>
    public ProjectsCollection collection { get; set; }

    /// <summary>
    /// Gets or sets the state of the project (e.g., "wellFormed", "creating", "deleting").
    /// </summary>
    public string state { get; set; }

    /// <summary>
    /// Gets or sets the default team for the project.
    /// </summary>
    public ProjectsDefaultteam defaultTeam { get; set; }

    /// <summary>
    /// Gets or sets the revision number of the project.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// Gets or sets the visibility of the project (e.g., "private", "public").
    /// </summary>
    public string visibility { get; set; }

    /// <summary>
    /// Gets or sets the last update time of the project.
    /// </summary>
    public DateTime lastUpdateTime { get; set; }

    /// <summary>
    /// Gets or sets the description of the project.
    /// </summary>
    public string description { get; set; }
}