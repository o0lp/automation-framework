namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents the project associated with a feed.
/// </summary>
public class FeedsProject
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
    /// Gets or sets the visibility of the project.
    /// </summary>
    public string visibility { get; set; }
}