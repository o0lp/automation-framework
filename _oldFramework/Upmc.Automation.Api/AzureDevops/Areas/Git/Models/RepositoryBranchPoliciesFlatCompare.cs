namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Model used for comparing branch policies in a flat structure.
/// </summary>
public class RepositoryBranchPoliciesFlatCompare
{
    /// <summary>
    /// Gets or sets the name of the repository.
    /// </summary>
    public string RepoName { get; set; }

    /// <summary>
    /// Gets or sets the URL to the repository resource.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the minimum number of approvers required by the branch policy.
    /// </summary>
    public int BranchPolicyMinimumApproverCount { get; set; }

    /// <summary>
    /// Gets or sets the name of the branch to which the policy applies.
    /// </summary>
    public string BranchPolicyBranchName { get; set; }

    /// <summary>
    /// Gets or sets the display name of the branch policy.
    /// </summary>
    public string BranchPolicyDisplayName { get; set; }
}