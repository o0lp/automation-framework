namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the owner of an agent pool.
/// </summary>
public class PoolsOwner
{
    /// <summary>
    /// Gets or sets the display name of the owner.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the URL of the owner.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links related to the owner.
    /// </summary>
    public Pools_Links1 _links { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the owner.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name of the owner.
    /// </summary>
    public string uniqueName { get; set; }

    /// <summary>
    /// Gets or sets the image URL of the owner.
    /// </summary>
    public string imageUrl { get; set; }

    /// <summary>
    /// Gets or sets the descriptor of the owner.
    /// </summary>
    public string descriptor { get; set; }
}