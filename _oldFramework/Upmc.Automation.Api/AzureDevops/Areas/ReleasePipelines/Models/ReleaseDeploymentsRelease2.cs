namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a release for post-deployment approval.
/// </summary>
public class ReleaseDeploymentsRelease2
{
    /// <summary>
    /// Gets or sets the release ID.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the release name.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the release URL.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the related links.
    /// </summary>
    public ReleaseDeploymentsLinks8 _links { get; set; }
}