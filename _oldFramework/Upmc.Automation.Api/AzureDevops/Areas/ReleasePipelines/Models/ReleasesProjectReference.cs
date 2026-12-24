namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the project reference for a release.
/// </summary>
public class ReleasesProjectReference
{
    /// <summary>
    /// Gets or sets the unique identifier of the project.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the project.
    /// </summary>
    public string name { get; set; }
}