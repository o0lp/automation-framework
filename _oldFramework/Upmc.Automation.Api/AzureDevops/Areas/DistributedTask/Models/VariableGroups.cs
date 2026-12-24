namespace Upmc.Automation.Api.AzureDevops.Areas.DistributedTask.Models;

/// <summary>
/// Represents a collection of variable groups.
/// </summary>
public class VariableGroups
{
    /// <summary>
    /// Gets or sets the total count of variable groups.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of variable group values.
    /// </summary>
    public ValueTokenDefaults[] value { get; set; }
}