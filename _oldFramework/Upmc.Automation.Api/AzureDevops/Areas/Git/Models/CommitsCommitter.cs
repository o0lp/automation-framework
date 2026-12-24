namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents the committer of a commit.
/// </summary>
public class CommitsCommitter
{
    /// <summary>
    /// Gets or sets the committer's name.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the committer's email address.
    /// </summary>
    public string email { get; set; }

    /// <summary>
    /// Gets or sets the date and time the commit was committed.
    /// </summary>
    public DateTime date { get; set; }
}