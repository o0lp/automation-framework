namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents the matches found in a search result, including content and file name matches.
/// </summary>
public class Matches
{
    /// <summary>
    /// Gets or sets the content matches.
    /// </summary>
    public Content[] content { get; set; }

    /// <summary>
    /// Gets or sets the file name matches.
    /// </summary>
    public Filename[] fileName { get; set; }
}