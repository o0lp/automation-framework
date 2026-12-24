using Newtonsoft.Json;

namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the definition reference for an artifact.
/// </summary>
public class ReleaseDeploymentsDefinitionReference
{
    /// <summary>
    /// Gets or sets the artifact source definition URL.
    /// </summary>
    public ReleaseDeploymentsArtifactSourceDefinitionUrl artifactSourceDefinitionUrl { get; set; }

    /// <summary>
    /// Gets or sets the branches information.
    /// </summary>
    public ReleaseDeploymentsBranches branches { get; set; }

    /// <summary>
    /// Gets or sets the build URI.
    /// </summary>
    public ReleaseDeploymentsBuildUri buildUri { get; set; }

    /// <summary>
    /// Gets or sets the definition information.
    /// </summary>
    public ReleaseDeploymentsDefinition definition { get; set; }

    /// <summary>
    /// Gets or sets the XAML build artifact type.
    /// </summary>
    public ReleaseDeploymentsIsXamlBuildArtifactType IsXamlBuildArtifactType { get; set; }

    /// <summary>
    /// Gets or sets the project information.
    /// </summary>
    public ReleaseDeploymentsProject project { get; set; }

    /// <summary>
    /// Gets or sets the repository provider.
    /// </summary>
    [JsonProperty("repository.provider")]
    public ReleaseDeploymentsRepositoryProvider repositoryprovider { get; set; }

    /// <summary>
    /// Gets or sets the repository information.
    /// </summary>
    public ReleaseDeploymentsRepository repository { get; set; }

    /// <summary>
    /// Gets or sets the requested for information.
    /// </summary>
    public ReleaseDeploymentsRequestedFor requestedFor { get; set; }

    /// <summary>
    /// Gets or sets the requested for ID information.
    /// </summary>
    public ReleaseDeploymentsRequestedForId requestedForId { get; set; }

    /// <summary>
    /// Gets or sets the source version information.
    /// </summary>
    public ReleaseDeploymentsSourceVersion sourceVersion { get; set; }

    /// <summary>
    /// Gets or sets the version information.
    /// </summary>
    public ReleaseDeploymentsVersion version { get; set; }

    /// <summary>
    /// Gets or sets the artifact source version URL.
    /// </summary>
    public ReleaseDeploymentsArtifactSourceVersionUrl artifactSourceVersionUrl { get; set; }

    /// <summary>
    /// Gets or sets the branch information.
    /// </summary>
    public ReleaseDeploymentsBranch branch { get; set; }

    /// <summary>
    /// Gets or sets the multi-definition type information.
    /// </summary>
    public ReleaseDeploymentsIsMultiDefinitionType IsMultiDefinitionType { get; set; }
}