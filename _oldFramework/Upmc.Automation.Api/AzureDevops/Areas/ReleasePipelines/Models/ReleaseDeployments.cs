namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a collection of release deployments.
/// </summary>
public class ReleaseDeployments
{
    /// <summary>
    /// Gets or sets the total count of deployments.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of deployment values.
    /// </summary>
    public ReleaseDeploymentsValue[] value { get; set; }
}