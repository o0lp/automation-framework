namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the version information for a task group.
/// </summary>
public class TaskGroupVersion
{
    /// <summary>
    /// The major version number.
    /// </summary>
    public int major { get; set; }

    /// <summary>
    /// The minor version number.
    /// </summary>
    public int minor { get; set; }

    /// <summary>
    /// The patch version number.
    /// </summary>
    public int patch { get; set; }

    /// <summary>
    /// Indicates whether this is a test version.
    /// </summary>
    public bool isTest { get; set; }
}