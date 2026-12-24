namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents a task within a task group.
/// </summary>
public class TaskGroupTask
{
    /// <summary>
    /// The environment configuration for the task.
    /// </summary>
    public TaskGroupEnvironment environment { get; set; }

    /// <summary>
    /// The display name of the task.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Indicates whether the task always runs.
    /// </summary>
    public bool alwaysRun { get; set; }

    /// <summary>
    /// Indicates whether to continue on error.
    /// </summary>
    public bool continueOnError { get; set; }

    /// <summary>
    /// The condition for running the task.
    /// </summary>
    public string condition { get; set; }

    /// <summary>
    /// Indicates whether the task is enabled.
    /// </summary>
    public bool enabled { get; set; }

    /// <summary>
    /// The timeout in minutes for the task.
    /// </summary>
    public int timeoutInMinutes { get; set; }

    /// <summary>
    /// The number of retries on task failure.
    /// </summary>
    public int retryCountOnTaskFailure { get; set; }

    /// <summary>
    /// The inputs for the task.
    /// </summary>
    public TaskGroupInputs inputs { get; set; }

    /// <summary>
    /// The task definition.
    /// </summary>
    public TaskGroupTask1 task { get; set; }
}