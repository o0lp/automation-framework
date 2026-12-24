namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the details of an agent pool.
/// </summary>
public class PoolsValue
{
    /// <summary>
    /// Gets or sets the date and time when the agent pool was created.
    /// </summary>
    public DateTime createdOn { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the agent pool is automatically provisioned.
    /// </summary>
    public bool autoProvision { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the agent pool is automatically updated.
    /// </summary>
    public bool autoUpdate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the agent pool is automatically sized.
    /// </summary>
    public bool autoSize { get; set; }

    /// <summary>
    /// Gets or sets the target size of the agent pool.
    /// </summary>
    public int? targetSize { get; set; }

    /// <summary>
    /// Gets or sets the cloud ID of the agent pool.
    /// </summary>
    public int? agentCloudId { get; set; }

    /// <summary>
    /// Gets or sets the user who created the agent pool.
    /// </summary>
    public PoolsCreatedby createdBy { get; set; }

    /// <summary>
    /// Gets or sets the owner of the agent pool.
    /// </summary>
    public PoolsOwner owner { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the agent pool.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the scope of the agent pool.
    /// </summary>
    public string scope { get; set; }

    /// <summary>
    /// Gets or sets the name of the agent pool.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the agent pool is hosted.
    /// </summary>
    public bool isHosted { get; set; }

    /// <summary>
    /// Gets or sets the type of the agent pool.
    /// </summary>
    public string poolType { get; set; }

    /// <summary>
    /// Gets or sets the current size of the agent pool.
    /// </summary>
    public int size { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the agent pool is legacy.
    /// </summary>
    public bool isLegacy { get; set; }

    /// <summary>
    /// Gets or sets the options for the agent pool.
    /// </summary>
    public string options { get; set; }
}