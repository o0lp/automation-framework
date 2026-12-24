namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents related links for a release definition.
/// </summary>
public class ReleaseDeploymentsLinks1
{
    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public ReleaseDeploymentsSelf1 self { get; set; }

    /// <summary>
    /// Gets or sets the web link.
    /// </summary>
    public ReleaseDeploymentsWeb1 web { get; set; }
}