namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents work items associated with a build.
/// </summary>
public class BuildWorkItems
{
    /// <summary>
    /// Number of work items.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Array of work item values.
    /// </summary>
    public BuildWorkItemsValue[] value { get; set; }
}