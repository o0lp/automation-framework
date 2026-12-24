namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents the details of a single package version.
/// </summary>
public class PackagesVersion
{
    /// <summary>
    /// Gets or sets the unique identifier of the package version.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the normalized version string.
    /// </summary>
    public string normalizedVersion { get; set; }

    /// <summary>
    /// Gets or sets the version string.
    /// </summary>
    public string version { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this version is the latest.
    /// </summary>
    public bool isLatest { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this version is listed.
    /// </summary>
    public bool isListed { get; set; }

    /// <summary>
    /// Gets or sets the storage ID for the package version.
    /// </summary>
    public string storageId { get; set; }

    /// <summary>
    /// Gets or sets the views associated with the package version.
    /// </summary>
    public PackagesView[] views { get; set; }

    /// <summary>
    /// Gets or sets the publish date of the package version.
    /// </summary>
    public DateTime publishDate { get; set; }

    /// <summary>
    /// Gets or sets the direct upstream source ID for the package version.
    /// </summary>
    public string directUpstreamSourceId { get; set; }
}