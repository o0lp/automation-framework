namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Model used for comparing package versions.
/// </summary>
public class PackagesVersionCompare
{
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
    /// Gets or sets the direct upstream source ID for the package version.
    /// </summary>
    public string directUpstreamSourceId { get; set; }
}