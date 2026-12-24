namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Model used for comparing committers in commit records.
/// </summary>
public class CommitsCompareModel
{
    /// <summary>
    /// Gets or sets the committer information for comparison.
    /// </summary>
    public CommitsCommitter committer { get; set; }
}