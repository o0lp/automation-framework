namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a release environment.
/// </summary>
public class ReleaseDeploymentsReleaseEnvironment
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
    /// Gets or sets the related links for the environment.
    /// </summary>
    public ReleaseDeploymentsLinks _links { get; set; }
}