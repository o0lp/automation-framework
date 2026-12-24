namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Represents a collection of Azure DevOps projects and their count.
/// </summary>
public class Projects
{
    /// <summary>
    /// Gets or sets the total number of projects.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of project values.
    /// </summary>
    public ProjectsValue[] value { get; set; }
}