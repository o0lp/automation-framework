using Upmc.Automation.Api.AzureDevops.Areas.Policy.Models;

namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents a single repository and its metadata.
/// </summary>
public class Repository
{
    /// <summary>
    /// Gets or sets the unique identifier of the repository.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the URL to the repository resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the project to which the repository belongs.
    /// </summary>
    public RepositoryProject project { get; set; }

    /// <summary>
    /// Gets or sets the default branch of the repository.
    /// </summary>
    public string defaultBranch { get; set; }

    /// <summary>
    /// Gets or sets the size of the repository in bytes.
    /// </summary>
    public long size { get; set; }

    /// <summary>
    /// Gets or sets the remote URL of the repository.
    /// </summary>
    public string remoteUrl { get; set; }

    /// <summary>
    /// Gets or sets the SSH URL of the repository.
    /// </summary>
    public string sshUrl { get; set; }

    /// <summary>
    /// Gets or sets the web URL of the repository.
    /// </summary>
    public string webUrl { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the repository is a fork.
    /// </summary>
    public bool isFork { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the repository is disabled.
    /// </summary>
    public bool isDisabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the repository is in maintenance mode.
    /// </summary>
    public bool isInMaintenance { get; set; }

    /// <summary>
    /// Gets or sets the commits for the default branch.
    /// </summary>
    public Commits defaultBranchCommits = new();

    /// <summary>
    /// Gets or sets the list of policy configurations applied to the repository.
    /// </summary>
    public List<PolicyConfigurationsValue> policyConfigurationsValueList = new();

    /// <summary>
    /// Gets or sets a value indicating whether the repository has policies.
    /// </summary>
    public bool hasPolicies { get; set; }
}