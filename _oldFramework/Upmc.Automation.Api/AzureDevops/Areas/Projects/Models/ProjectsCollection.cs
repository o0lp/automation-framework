namespace Upmc.Automation.Api.AzureDevops.Areas.Projects.Models;

/// <summary>
/// Represents the collection to which a project belongs.
/// </summary>
public class ProjectsCollection
{
    /// <summary>
    /// Gets or sets the unique identifier of the collection.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the collection.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the collection resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the collection URL.
    /// </summary>
    public string collectionUrl { get; set; }
}