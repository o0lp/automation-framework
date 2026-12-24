namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents a single search result in the search response.
/// </summary>
public class Result
{
    /// <summary>
    /// Gets or sets the file name of the result.
    /// </summary>
    public string fileName { get; set; }

    /// <summary>
    /// Gets or sets the path of the result.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets the matches found in the result.
    /// </summary>
    public Matches matches { get; set; }

    /// <summary>
    /// Gets or sets the collection information for the result.
    /// </summary>
    public Collection collection { get; set; }

    /// <summary>
    /// Gets or sets the project information for the result.
    /// </summary>
    public Project project { get; set; }

    /// <summary>
    /// Gets or sets the repository information for the result.
    /// </summary>
    public Repository repository { get; set; }

    /// <summary>
    /// Gets or sets the versions associated with the result.
    /// </summary>
    public Version[] versions { get; set; }

    /// <summary>
    /// Gets or sets the content ID of the result.
    /// </summary>
    public string contentId { get; set; }
}