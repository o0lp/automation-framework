using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents a model for comparing agent pools and their resources.
/// </summary>
public class PoolsCompareModel
{
    /// <summary>
    /// Gets or sets the resources associated with the agent pool.
    /// </summary>
    public Resource[] resources { get; set; }

    /// <summary>
    /// Gets or sets the name of the agent pool.
    /// </summary>
    public string name { get; set; }
}