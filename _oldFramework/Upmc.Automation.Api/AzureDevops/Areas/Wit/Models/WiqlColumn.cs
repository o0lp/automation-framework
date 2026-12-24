namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a column in a WIQL query result.
/// </summary>
public class WiqlColumn
{
    /// <summary>
    /// Gets or sets the reference name of the column.
    /// </summary>
    public string referenceName { get; set; }

    /// <summary>
    /// Gets or sets the display name of the column.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the column resource.
    /// </summary>
    public string url { get; set; }
}