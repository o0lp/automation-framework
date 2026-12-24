namespace Upmc.Automation.Api.AzureDevops.Areas.Git.Models;

/// <summary>
/// Represents a list of repositories returned from Azure DevOps.
/// </summary>
public class RepositoryList
{
    /// <summary>
    /// Gets or sets the array of repositories.
    /// </summary>
    public Repository[] Value { get; set; }
}