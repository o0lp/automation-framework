namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Model used for comparing packages by name and versions.
/// </summary>
public class PackagesCompareModel
{
    /// <summary>
    /// Gets or sets the name of the package for comparison.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the array of package version comparison models.
    /// </summary>
    public PackagesVersionCompare[] versions { get; set; }
}