namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents a version in a search result.
/// </summary>
public class Version
{
    /// <summary>
    /// Gets or sets the branch name of the version.
    /// </summary>
    public string branchName { get; set; }

    /// <summary>
    /// Gets or sets the change ID of the version.
    /// </summary>
    public string changeId { get; set; }
}