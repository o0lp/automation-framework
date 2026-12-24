namespace Upmc.Automation.Api.AzureDevops.Areas.Search.Models;

/// <summary>
/// Represents a file name match in a search result.
/// </summary>
public class Filename
{
    /// <summary>
    /// Gets or sets the character offset of the match.
    /// </summary>
    public int charOffset { get; set; }

    /// <summary>
    /// Gets or sets the length of the match.
    /// </summary>
    public int length { get; set; }

    /// <summary>
    /// Gets or sets the line number of the match.
    /// </summary>
    public int line { get; set; }

    /// <summary>
    /// Gets or sets the column number of the match.
    /// </summary>
    public int column { get; set; }

    /// <summary>
    /// Gets or sets the code snippet for the match.
    /// </summary>
    public object codeSnippet { get; set; }

    /// <summary>
    /// Gets or sets the type of the match.
    /// </summary>
    public object type { get; set; }
}