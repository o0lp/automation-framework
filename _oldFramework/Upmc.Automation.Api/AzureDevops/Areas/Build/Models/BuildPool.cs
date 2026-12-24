namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents a build pool.
/// </summary>
public class BuildPool
{
    /// <summary>
    /// Identifier of the pool.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Name of the pool.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Indicates if the pool is hosted.
    /// </summary>
    public bool isHosted { get; set; }
}