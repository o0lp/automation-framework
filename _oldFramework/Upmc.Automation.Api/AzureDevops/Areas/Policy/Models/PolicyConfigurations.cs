namespace Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;

/// <summary>
/// Represents a collection of policy configurations and their count.
/// </summary>
public class PolicyConfigurations
{
    /// <summary>
    /// Gets or sets the total number of policy configurations.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of policy configuration values.
    /// </summary>
    public PolicyConfigurationsValue[] value { get; set; }
}