namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents the counts of changes in a commit.
/// </summary>
public class CommitsChangecounts
{
    /// <summary>
    /// Gets or sets the number of files added in the commit.
    /// </summary>
    public int Add { get; set; }

    /// <summary>
    /// Gets or sets the number of files edited in the commit.
    /// </summary>
    public int Edit { get; set; }

    /// <summary>
    /// Gets or sets the number of files deleted in the commit.
    /// </summary>
    public int Delete { get; set; }
}