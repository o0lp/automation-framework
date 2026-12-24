namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents a project in a search result.
/// </summary>
public class Project
{
    /// <summary>
    /// Gets or sets the name of the project.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the ID of the project.
    /// </summary>
    public string id { get; set; }
}