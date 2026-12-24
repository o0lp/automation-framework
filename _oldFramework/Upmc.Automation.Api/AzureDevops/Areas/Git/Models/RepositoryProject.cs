namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents the project to which a repository belongs.
/// </summary>
public class RepositoryProject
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
    /// Gets or sets the description of the project.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// Gets or sets the URL to the project resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the state of the project.
    /// </summary>
    public string state { get; set; }

    /// <summary>
    /// Gets or sets the revision number of the project.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// Gets or sets the visibility of the project.
    /// </summary>
    public string visibility { get; set; }

    /// <summary>
    /// Gets or sets the last update time of the project.
    /// </summary>
    public DateTime lastUpdateTime { get; set; }
}