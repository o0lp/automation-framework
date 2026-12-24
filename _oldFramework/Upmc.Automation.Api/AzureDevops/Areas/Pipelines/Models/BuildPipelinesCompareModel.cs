namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents a model for comparing build pipelines by name.
/// </summary>
public class BuildPipelinesCompareModel
{
    /// <summary>
    /// Gets or sets the name of the build pipeline.
    /// </summary>
    public string name { get; set; }
}