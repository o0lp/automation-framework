namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents a collection of commit records.
/// </summary>
public class Commits
{
    /// <summary>
    /// Gets or sets the total number of commits.
    /// </summary>
    public int count { get; set; }

    /// <summary>
    /// Gets or sets the array of commit details.
    /// </summary>
    public CommitsValue[] value { get; set; }
}