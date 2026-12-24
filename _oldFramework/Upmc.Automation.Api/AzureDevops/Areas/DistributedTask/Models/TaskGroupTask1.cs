namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the definition of a task within a task group.
/// </summary>
public class TaskGroupTask1
{
    /// <summary>
    /// The unique identifier of the task.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// The version specification for the task.
    /// </summary>
    public string versionSpec { get; set; }

    /// <summary>
    /// The type of definition for the task.
    /// </summary>
    public string definitionType { get; set; }
}