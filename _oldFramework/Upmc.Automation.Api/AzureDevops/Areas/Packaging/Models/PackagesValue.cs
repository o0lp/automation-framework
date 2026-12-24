namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents the details of a single package.
/// </summary>
public class PackagesValue
{
    /// <summary>
    /// Gets or sets the unique identifier of the package.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the normalized name of the package.
    /// </summary>
    public string normalizedName { get; set; }

    /// <summary>
    /// Gets or sets the name of the package.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the protocol type of the package (e.g., NuGet, npm).
    /// </summary>
    public string protocolType { get; set; }

    /// <summary>
    /// Gets or sets the URL to the package resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the array of package versions.
    /// </summary>
    public PackagesVersion[] versions { get; set; }

    /// <summary>
    /// Gets or sets the links related to the package.
    /// </summary>
    public Packages_Links _links { get; set; }
}