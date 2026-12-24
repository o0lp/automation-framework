namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents the author of a commit.
/// </summary>
public class CommitsAuthor
{
    /// <summary>
    /// Gets or sets the author's name.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the author's email address.
    /// </summary>
    public string email { get; set; }

    /// <summary>
    /// Gets or sets the date and time the commit was authored.
    /// </summary>
    public DateTime date { get; set; }
}