namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents an artifact in a release.
/// </summary>
public class ReleaseDeploymentsArtifact
{
    /// <summary>
    /// Gets or sets the source ID of the artifact.
    /// </summary>
    public string sourceId { get; set; }

    /// <summary>
    /// Gets or sets the type of the artifact.
    /// </summary>
    public string type { get; set; }

    /// <summary>
    /// Gets or sets the alias of the artifact.
    /// </summary>
    public string alias { get; set; }

    /// <summary>
    /// Gets or sets the definition reference for the artifact.
    /// </summary>
    public ReleaseDeploymentsDefinitionReference definitionReference { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the artifact is retained.
    /// </summary>
    public bool isRetained { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the artifact is primary.
    /// </summary>
    public bool isPrimary { get; set; }
}