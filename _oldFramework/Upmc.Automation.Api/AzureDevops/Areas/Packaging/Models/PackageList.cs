namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents a list of packages and the associated feed.
/// </summary>
public class PackageList
{
    /// <summary>
    /// Gets or sets the packages collection.
    /// </summary>
    public Packages Packages { get; set; }

    /// <summary>
    /// Gets or sets the feed name or identifier.
    /// </summary>
    public string Feed { get; set; }
}