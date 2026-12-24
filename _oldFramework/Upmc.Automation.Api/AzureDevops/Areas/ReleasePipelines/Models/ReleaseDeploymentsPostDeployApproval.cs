namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents a post-deployment approval.
/// </summary>
public class ReleaseDeploymentsPostDeployApproval
{
    /// <summary>
    /// Gets or sets the approval ID.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the revision number.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// Gets or sets the approval type.
    /// </summary>
    public string approvalType { get; set; }

    /// <summary>
    /// Gets or sets the creation date.
    /// </summary>
    public DateTime createdOn { get; set; }

    /// <summary>
    /// Gets or sets the modification date.
    /// </summary>
    public DateTime modifiedOn { get; set; }

    /// <summary>
    /// Gets or sets the approval status.
    /// </summary>
    public string status { get; set; }

    /// <summary>
    /// Gets or sets the approval comments.
    /// </summary>
    public string comments { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the approval is automated.
    /// </summary>
    public bool isAutomated { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether notification is on.
    /// </summary>
    public bool isNotificationOn { get; set; }

    /// <summary>
    /// Gets or sets the trial number.
    /// </summary>
    public int trialNumber { get; set; }

    /// <summary>
    /// Gets or sets the attempt number.
    /// </summary>
    public int attempt { get; set; }

    /// <summary>
    /// Gets or sets the rank.
    /// </summary>
    public int rank { get; set; }

    /// <summary>
    /// Gets or sets the release information.
    /// </summary>
    public ReleaseDeploymentsRelease2 release { get; set; }

    /// <summary>
    /// Gets or sets the release definition information.
    /// </summary>
    public ReleaseDeploymentsReleaseDefinition2 releaseDefinition { get; set; }

    /// <summary>
    /// Gets or sets the release environment information.
    /// </summary>
    public ReleaseDeploymentsReleaseEnvironment2 releaseEnvironment { get; set; }

    /// <summary>
    /// Gets or sets the approval URL.
    /// </summary>
    public string url { get; set; }
}