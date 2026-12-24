namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a field in a WIQL query result.
/// </summary>
public class WiqlField
{
    /// <summary>
    /// Gets or sets the reference name of the field.
    /// </summary>
    public string referenceName { get; set; }

    /// <summary>
    /// Gets or sets the display name of the field.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the field resource.
    /// </summary>
    public string url { get; set; }
}