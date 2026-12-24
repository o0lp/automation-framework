namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents a repository in a search result.
/// </summary>
public class Repository
{
    /// <summary>
    /// Gets or sets the name of the repository.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the ID of the repository.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the type of the repository.
    /// </summary>
    public string type { get; set; }
}