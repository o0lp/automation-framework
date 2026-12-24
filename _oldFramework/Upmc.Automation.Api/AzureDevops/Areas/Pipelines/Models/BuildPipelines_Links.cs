namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents the links associated with a build pipeline.
/// </summary>
public class BuildPipelines_Links
{
    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public BuildPipelinesSelf self { get; set; }

    /// <summary>
    /// Gets or sets the web link.
    /// </summary>
    public BuildPipelinesWeb web { get; set; }
}