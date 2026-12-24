namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Model used for comparing release definitions by name.
/// </summary>
public class ReleaseDefinitionsCompareModel
{
    /// <summary>
    /// Gets or sets the name of the release definition for comparison.
    /// </summary>
    public string name { get; set; }
}