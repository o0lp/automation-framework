namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents a collection of packages and their count.
/// </summary>
public class Packages
{
    /// <summary>
    /// Gets or sets the total number of packages.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of package values.
    /// </summary>
    public PackagesValue[] value { get; set; }
}