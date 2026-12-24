namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a release definition for post-deployment approval.
/// </summary>
public class ReleaseDeploymentsReleaseDefinition2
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
    public object projectReference { get; set; }

    /// <summary>
    /// Gets or sets the release definition URL.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the related links.
    /// </summary>
    public ReleaseDeploymentsLinks9 _links { get; set; }
}