namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents a model for comparing build pipelines and their repositories.
/// </summary>
public class BuildPipelinesRepoCompareModel
{
    /// <summary>
    /// Gets or sets the name of the build pipeline.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the build pipeline.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository associated with the build pipeline.
    /// </summary>
    public string RepoName { get; set; }
}