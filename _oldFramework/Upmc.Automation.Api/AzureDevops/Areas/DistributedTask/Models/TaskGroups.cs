namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents a collection of task groups.
/// </summary>
public class TaskGroups
{
    /// <summary>
    /// The number of task groups.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// The array of task group values.
    /// </summary>
    public TaskGroupsValue[] value { get; set; }
}