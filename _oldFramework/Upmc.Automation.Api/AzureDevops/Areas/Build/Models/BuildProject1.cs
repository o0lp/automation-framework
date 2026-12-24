namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents a project associated with a build.
/// </summary>
public class BuildProject1
{
    /// <summary>
    /// Identifier of the project.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Name of the project.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Description of the project.
    /// </summary>
    public string description { get; set; }

    /// <summary>
    /// URL of the project.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// State of the project.
    /// </summary>
    public string state { get; set; }

    /// <summary>
    /// Revision number of the project.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// Visibility of the project.
    /// </summary>
    public string visibility { get; set; }

    /// <summary>
    /// Last update time of the project.
    /// </summary>
    public DateTime lastUpdateTime { get; set; }
}