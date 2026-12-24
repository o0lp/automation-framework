namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the details of a single release deployment.
/// </summary>
public class ReleaseDeploymentsValue
{
    /// <summary>
    /// Gets or sets the deployment ID.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the release information.
    /// </summary>
    public ReleaseDeploymentsRelease release { get; set; }

    /// <summary>
    /// Gets or sets the release definition.
    /// </summary>
    public ReleaseDeploymentsReleaseDefinition releaseDefinition { get; set; }

    /// <summary>
    /// Gets or sets the release environment.
    /// </summary>
    public ReleaseDeploymentsReleaseEnvironment releaseEnvironment { get; set; }

    /// <summary>
    /// Gets or sets the project reference.
    /// </summary>
    public object projectReference { get; set; }

    /// <summary>
    /// Gets or sets the definition environment ID.
    /// </summary>
    public int definitionEnvironmentId { get; set; }

    /// <summary>
    /// Gets or sets the deployment attempt number.
    /// </summary>
    public int attempt { get; set; }

    /// <summary>
    /// Gets or sets the reason for deployment.
    /// </summary>
    public string reason { get; set; }

    /// <summary>
    /// Gets or sets the deployment status.
    /// </summary>
    public string deploymentStatus { get; set; }

    /// <summary>
    /// Gets or sets the operation status.
    /// </summary>
    public string operationStatus { get; set; }

    /// <summary>
    /// Gets or sets the user who requested the deployment.
    /// </summary>
    public ReleaseDeploymentsRequestedBy requestedBy { get; set; }

    /// <summary>
    /// Gets or sets the user for whom the deployment was requested.
    /// </summary>
    public ReleaseDeploymentsRequestedFor1 requestedFor { get; set; }

    /// <summary>
    /// Gets or sets the time the deployment was queued.
    /// </summary>
    public DateTime queuedOn { get; set; }

    /// <summary>
    /// Gets or sets the time the deployment started.
    /// </summary>
    public DateTime startedOn { get; set; }

    /// <summary>
    /// Gets or sets the time the deployment completed.
    /// </summary>
    public DateTime completedOn { get; set; }

    /// <summary>
    /// Gets or sets the last modified time of the deployment.
    /// </summary>
    public DateTime lastModifiedOn { get; set; }

    /// <summary>
    /// Gets or sets the user who last modified the deployment.
    /// </summary>
    public ReleaseDeploymentsLastModifiedBy lastModifiedBy { get; set; }

    /// <summary>
    /// Gets or sets the deployment conditions.
    /// </summary>
    public ReleaseDeploymentsCondition[] conditions { get; set; }

    /// <summary>
    /// Gets or sets the pre-deployment approvals.
    /// </summary>
    public ReleaseDeploymentsPreDeployApproval[] preDeployApprovals { get; set; }

    /// <summary>
    /// Gets or sets the post-deployment approvals.
    /// </summary>
    public ReleaseDeploymentsPostDeployApproval[] postDeployApprovals { get; set; }

    /// <summary>
    /// Gets or sets the related links for the deployment.
    /// </summary>
    public ReleaseDeploymentsLinks4 _links { get; set; }
}