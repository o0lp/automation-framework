namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents a resource within an environment.
/// </summary>
public class Resource
{
    /// <summary>
    /// Gets or sets the tags associated with the resource.
    /// </summary>
    public string[] tags { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the resource.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the name of the resource.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the type of the resource.
    /// </summary>
    public string type { get; set; }
}