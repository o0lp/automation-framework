namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents a view associated with a package version.
/// </summary>
public class PackagesView
{
    /// <summary>
    /// Gets or sets the unique identifier of the view.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the view.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the view resource.
    /// </summary>
    public object url { get; set; }

    /// <summary>
    /// Gets or sets the type of the view.
    /// </summary>
    public string type { get; set; }
}