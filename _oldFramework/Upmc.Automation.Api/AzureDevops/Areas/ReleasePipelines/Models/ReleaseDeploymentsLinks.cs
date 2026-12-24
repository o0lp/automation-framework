namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents related links for a release.
/// </summary>
public class ReleaseDeploymentsLinks
{
    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public ReleaseDeploymentsSelf self { get; set; }

    /// <summary>
    /// Gets or sets the web link.
    /// </summary>
    public ReleaseDeploymentsWeb web { get; set; }
}