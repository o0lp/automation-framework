namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents a build queue.
/// </summary>
public class BuildQueue
{
    /// <summary>
    /// Identifier of the queue.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Name of the queue.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Pool associated with the queue.
    /// </summary>
    public BuildPool pool { get; set; }
}