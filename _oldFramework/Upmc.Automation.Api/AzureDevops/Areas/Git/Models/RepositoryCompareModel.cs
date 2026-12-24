using Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;

namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Model used for comparing repositories by selected properties.
/// </summary>
public class RepositoryCompareModel
{
    /// <summary>
    /// Gets or sets the name of the repository.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the repository resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the default branch of the repository.
    /// </summary>
    public string defaultBranch { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the repository is a fork.
    /// </summary>
    public bool isFork { get; set; }

    /// <summary>
    /// Gets or sets the web URL of the repository.
    /// </summary>
    public string webUrl { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the repository is disabled.
    /// </summary>
    public bool isDisabled { get; set; }

    /// <summary>
    /// Gets or sets the date and time of the last commit to the default branch.
    /// </summary>
    public DateTime LastDefaultBranchCommitsDatetime = DateTime.Now;

    /// <summary>
    /// Gets or sets the list of policy configurations applied to the repository.
    /// </summary>
    public List<PolicyConfigurationsValue> policyConfigurationsValueList = new();

    /// <summary>
    /// Gets or sets a value indicating whether the repository has policies.
    /// </summary>
    public bool hasPolicies { get; set; }
}