namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a release definition.
/// </summary>
public class ReleaseDeploymentsReleaseDefinition
{
    /// <summary>
    /// Gets or sets the release definition ID.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the release definition name.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the path of the release definition.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets the project reference.
    /// </summary>
    public ReleaseDeploymentsProjectReference projectReference { get; set; }

    /// <summary>
    /// Gets or sets the release definition URL.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the related links for the release definition.
    /// </summary>
    public ReleaseDeploymentsLinks1 _links { get; set; }
}