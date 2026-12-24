namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents links related to a release definition.
/// </summary>
public class ReleaseDefinitions_Links2
{
    /// <summary>
    /// Gets or sets the self link for the release definition.
    /// </summary>
    public ReleaseDefinitionsSelf self { get; set; }

    /// <summary>
    /// Gets or sets the web link for the release definition.
    /// </summary>
    public ReleaseDefinitionsWeb web { get; set; }
}