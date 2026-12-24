namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a release in a deployment.
/// </summary>
public class ReleaseDeploymentsRelease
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
    /// Gets or sets the artifacts associated with the release.
    /// </summary>
    public ReleaseDeploymentsArtifact[] artifacts { get; set; }

    /// <summary>
    /// Gets or sets the web access URI for the release.
    /// </summary>
    public string webAccessUri { get; set; }

    /// <summary>
    /// Gets or sets the related links for the release.
    /// </summary>
    public ReleaseDeploymentsLinks _links { get; set; }
}