namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the environment configuration for a task group task.
/// </summary>
public class TaskGroupEnvironment
{
    /// <summary>
    /// The action type for the environment.
    /// </summary>
    public string EnvActionType { get; set; }

    /// <summary>
    /// The tag name for the environment.
    /// </summary>
    public string EnvTagName { get; set; }

    /// <summary>
    /// The filter for the environment.
    /// </summary>
    public string Filter { get; set; }

    /// <summary>
    /// The repository name.
    /// </summary>
    public string RepoName { get; set; }

    /// <summary>
    /// The template name.
    /// </summary>
    public string Template { get; set; }

    /// <summary>
    /// The output folder.
    /// </summary>
    public string OutputFolder { get; set; }
}