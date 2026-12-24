namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a work item in a WIQL query result.
/// </summary>
public class WiqlWorkItems
{
    /// <summary>
    /// Gets or sets the unique identifier of the work item.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the URL to the work item resource.
    /// </summary>
    public string url { get; set; }
}