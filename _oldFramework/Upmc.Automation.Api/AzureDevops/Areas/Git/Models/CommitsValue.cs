namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents the details of a single commit.
/// </summary>
public class CommitsValue
{
    /// <summary>
    /// Gets or sets the unique identifier of the commit.
    /// </summary>
    public string commitId { get; set; }

    /// <summary>
    /// Gets or sets the author information for the commit.
    /// </summary>
    public CommitsAuthor author { get; set; }

    /// <summary>
    /// Gets or sets the committer information for the commit.
    /// </summary>
    public CommitsCommitter committer { get; set; }

    /// <summary>
    /// Gets or sets the comment associated with the commit.
    /// </summary>
    public string comment { get; set; }

    /// <summary>
    /// Gets or sets the change counts for the commit.
    /// </summary>
    public CommitsChangecounts changeCounts { get; set; }

    /// <summary>
    /// Gets or sets the URL to the commit resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the remote URL to the commit resource.
    /// </summary>
    public string remoteUrl { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the comment is truncated.
    /// </summary>
    public bool commentTruncated { get; set; }
}