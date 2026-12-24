namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents a collection of build pipelines.
/// </summary>
public class BuildPipelines
{
    /// <summary>
    /// Gets or sets the total number of build pipelines.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of build pipeline values.
    /// </summary>
    public BuildPipelinesValue[] value { get; set; }
}