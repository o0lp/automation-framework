namespace Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;

/// <summary>
/// Represents a collection of policy types and their count.
/// </summary>
public class PolicyTypes
{
    /// <summary>
    /// Gets or sets the total number of policy types.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of policy type values.
    /// </summary>
    public PolicyTypesValue[] value { get; set; }
}