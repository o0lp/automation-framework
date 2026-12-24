namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents links related to a package.
/// </summary>
public class Packages_Links
{
    /// <summary>
    /// Gets or sets the self link for the package.
    /// </summary>
    public PackagesSelf self { get; set; }

    /// <summary>
    /// Gets or sets the feed link for the package.
    /// </summary>
    public PackagesFeed feed { get; set; }

    /// <summary>
    /// Gets or sets the versions link for the package.
    /// </summary>
    public PackagesVersions versions { get; set; }
}