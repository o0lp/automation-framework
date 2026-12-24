namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the user who last modified a task group.
/// </summary>
public class TaskGroupModifiedby
{
    /// <summary>
    /// The display name of the user.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// The unique identifier of the user.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// The unique name of the user.
    /// </summary>
    public string uniqueName { get; set; }
}