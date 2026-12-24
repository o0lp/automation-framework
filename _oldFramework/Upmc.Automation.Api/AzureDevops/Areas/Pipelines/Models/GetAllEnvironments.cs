namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents a collection of pipeline environments and their count.
/// </summary>
public class GetAllEnvironments
{
    /// <summary>
    /// Gets or sets the total number of environments.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of environment values.
    /// </summary>
    public EnvironmentValue[] value { get; set; }
}