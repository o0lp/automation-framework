namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents an input for a task group task.
/// </summary>
public class TaskGroupInput
{
    /// <summary>
    /// The array of aliases for the input.
    /// </summary>
    public object[] aliases { get; set; }

    /// <summary>
    /// The options for the input.
    /// </summary>
    public TaskGroupOptions options { get; set; }

    /// <summary>
    /// The properties for the input.
    /// </summary>
    public TaskGroupProperties properties { get; set; }

    /// <summary>
    /// The name of the input.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// The label for the input.
    /// </summary>
    public string label { get; set; }

    /// <summary>
    /// The default value for the input.
    /// </summary>
    public string defaultValue { get; set; }

    /// <summary>
    /// Indicates whether the input is required.
    /// </summary>
    public bool required { get; set; }

    /// <summary>
    /// The type of the input.
    /// </summary>
    public string type { get; set; }

    /// <summary>
    /// The help markdown for the input.
    /// </summary>
    public string helpMarkDown { get; set; }

    /// <summary>
    /// The group name for the input.
    /// </summary>
    public string groupName { get; set; }
}