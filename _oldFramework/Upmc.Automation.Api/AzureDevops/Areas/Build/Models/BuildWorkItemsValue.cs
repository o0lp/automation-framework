namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents a work item value in a build.
/// </summary>
public class BuildWorkItemsValue
{
    /// <summary>
    /// Work item identifier.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// URL of the work item.
    /// </summary>
    public string url { get; set; }
}