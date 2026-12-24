namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents properties for a task group input.
/// </summary>
public class TaskGroupProperties
{
    /// <summary>
    /// Editable options for the input.
    /// </summary>
    public string EditableOptions { get; set; }

    /// <summary>
    /// Indicates whether to disable the manage link.
    /// </summary>
    public string DisableManageLink { get; set; }
}