namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a release environment for pre-deployment approval.
/// </summary>
public class ReleaseDeploymentsReleaseEnvironment1
{
    /// <summary>
    /// Gets or sets the environment ID.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the environment name.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the environment URL.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the related links.
    /// </summary>
    public ReleaseDeploymentsLinks7 _links { get; set; }
}