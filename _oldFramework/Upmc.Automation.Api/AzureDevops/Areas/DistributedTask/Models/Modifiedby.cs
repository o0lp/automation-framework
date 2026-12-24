namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents the user who last modified a variable group.
/// </summary>
public class Modifiedby
{
    /// <summary>
    /// Gets or sets the display name of the modifier.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the modifier.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name of the modifier.
    /// </summary>
    public string uniqueName { get; set; }
}