namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Represents the default team for a project.
/// </summary>
public class ProjectsDefaultteam
{
    /// <summary>
    /// Gets or sets the unique identifier of the default team.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the default team.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the default team resource.
    /// </summary>
    public string url { get; set; }
}