namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a collection of release pipeline definitions and their count.
/// </summary>
public class ReleaseDefinitions
{
    /// <summary>
    /// Gets or sets the total number of release definitions.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of release definition values.
    /// </summary>
    public ReleaseDefinitionsValue[] value { get; set; }
}