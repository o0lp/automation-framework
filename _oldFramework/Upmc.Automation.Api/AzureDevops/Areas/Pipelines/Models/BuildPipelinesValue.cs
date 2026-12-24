namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents the details of an individual build pipeline.
/// </summary>
public class BuildPipelinesValue
{
    /// <summary>
    /// Gets or sets the links associated with the build pipeline.
    /// </summary>
    public BuildPipelines_Links _links { get; set; }

    /// <summary>
    /// Gets or sets the URL of the build pipeline.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the build pipeline.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the revision number of the build pipeline.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// Gets or sets the name of the build pipeline.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the folder path of the build pipeline.
    /// </summary>
    public string folder { get; set; }
}