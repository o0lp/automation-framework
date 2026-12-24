namespace Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;

/// <summary>
/// Represents the settings for a policy configuration.
/// </summary>
public class PolicyConfigurationsSettings
{
    /// <summary>
    /// Gets or sets the scope of the policy configuration.
    /// </summary>
    public PolicyConfigurationsScope[] scope { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether consistent case enforcement is enabled.
    /// </summary>
    public bool? enforceConsistentCase { get; set; }

    /// <summary>
    /// Gets or sets the rejectDotGit setting.
    /// </summary>
    public object rejectDotGit { get; set; }

    /// <summary>
    /// Gets or sets the optimizedByDefault setting.
    /// </summary>
    public object optimizedByDefault { get; set; }

    /// <summary>
    /// Gets or sets the breadcrumbDays setting.
    /// </summary>
    public object breadcrumbDays { get; set; }

    /// <summary>
    /// Gets or sets the allowed fork targets count.
    /// </summary>
    public int? allowedForkTargets { get; set; }

    /// <summary>
    /// Gets or sets the gvfsOnly setting.
    /// </summary>
    public object gvfsOnly { get; set; }

    /// <summary>
    /// Gets or sets the gvfsExemptUsers setting.
    /// </summary>
    public object gvfsExemptUsers { get; set; }

    /// <summary>
    /// Gets or sets the gvfsAllowedVersionRanges setting.
    /// </summary>
    public object gvfsAllowedVersionRanges { get; set; }

    /// <summary>
    /// Gets or sets the detectRenameFalsePositivesByDefault setting.
    /// </summary>
    public object detectRenameFalsePositivesByDefault { get; set; }

    /// <summary>
    /// Gets or sets the strictVoteMode setting.
    /// </summary>
    public object strictVoteMode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether pull request creation mode is inherited.
    /// </summary>
    public bool? inheritPullRequestCreationMode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether repo pull requests are created as draft by default.
    /// </summary>
    public bool? repoPullRequestAsDraftByDefault { get; set; }

    /// <summary>
    /// Gets or sets the minimum number of approvers required.
    /// </summary>
    public int minimumApproverCount { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the creator's vote counts.
    /// </summary>
    public bool creatorVoteCounts { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether downvotes are allowed.
    /// </summary>
    public bool allowDownvotes { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether votes are reset on source push.
    /// </summary>
    public bool resetOnSourcePush { get; set; }

    /// <summary>
    /// Gets or sets the filename patterns to which the policy applies.
    /// </summary>
    public object[] filenamePatterns { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a vote is required on the last iteration.
    /// </summary>
    public bool requireVoteOnLastIteration { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether rejections are reset on source push.
    /// </summary>
    public bool resetRejectionsOnSourcePush { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the last pusher's vote is blocked.
    /// </summary>
    public bool blockLastPusherVote { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a vote is required on each iteration.
    /// </summary>
    public bool requireVoteOnEachIteration { get; set; }
}