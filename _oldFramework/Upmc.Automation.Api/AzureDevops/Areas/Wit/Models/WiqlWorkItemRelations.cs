namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a work item relation in a WIQL query result.
/// </summary>
public class WiqlWorkItemRelations
{
    /// <summary>
    /// Gets or sets the unique identifier of the related work item.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the URL to the related work item resource.
    /// </summary>
    public string url { get; set; }
}