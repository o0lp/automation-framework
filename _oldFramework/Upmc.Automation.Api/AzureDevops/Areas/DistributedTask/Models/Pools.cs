namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents a collection of agent pools.
/// </summary>
public class Pools
{
    /// <summary>
    /// The number of agent pools.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// The array of agent pool values.
    /// </summary>
    public PoolsValue[] value { get; set; }
}