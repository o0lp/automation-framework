namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the user who created a variable group.
/// </summary>
public class Createdby
{
    /// <summary>
    /// Gets or sets the display name of the creator.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the creator.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name of the creator.
    /// </summary>
    public string uniqueName { get; set; }
}