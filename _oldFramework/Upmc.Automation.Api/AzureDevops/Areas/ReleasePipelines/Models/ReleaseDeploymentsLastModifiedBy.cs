namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the user who last modified the deployment.
/// </summary>
public class ReleaseDeploymentsLastModifiedBy
{
    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the ID.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name.
    /// </summary>
    public string uniqueName { get; set; }

    /// <summary>
    /// Gets or sets the descriptor.
    /// </summary>
    public string descriptor { get; set; }
}