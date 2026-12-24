namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents logs for a build.
/// </summary>
public class BuildLogs
{
    /// <summary>
    /// Identifier of the logs.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Type of the logs.
    /// </summary>
    public string type { get; set; }

    /// <summary>
    /// URL of the logs.
    /// </summary>
    public string url { get; set; }
}