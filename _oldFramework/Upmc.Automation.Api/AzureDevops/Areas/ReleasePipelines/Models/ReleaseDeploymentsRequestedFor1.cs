namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the user for whom the deployment was requested.
/// </summary>
public class ReleaseDeploymentsRequestedFor1
{
    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the URL.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the related links.
    /// </summary>
    public ReleaseDeploymentsLinks3 _links { get; set; }

    /// <summary>
    /// Gets or sets the ID.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name.
    /// </summary>
    public string uniqueName { get; set; }

    /// <summary>
    /// Gets or sets the image URL.
    /// </summary>
    public string imageUrl { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the user is a container.
    /// </summary>
    public bool isContainer { get; set; }

    /// <summary>
    /// Gets or sets the descriptor.
    /// </summary>
    public string descriptor { get; set; }
}