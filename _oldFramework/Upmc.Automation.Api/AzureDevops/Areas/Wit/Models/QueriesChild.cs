namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a child query or folder within a shared query structure.
/// </summary>
public class QueriesChild
{
    /// <summary>
    /// Gets or sets the unique identifier of the child query or folder.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the child query or folder.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the path of the child query or folder.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets the type of the query (e.g., flat, tree).
    /// </summary>
    public string queryType { get; set; }

    /// <summary>
    /// Gets or sets the WIQL (Work Item Query Language) string for the query.
    /// </summary>
    public string wiql { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this child is public.
    /// </summary>
    public bool isPublic { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this child is a folder.
    /// </summary>
    public bool isFolder { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this child has children.
    /// </summary>
    public bool hasChildren { get; set; }

    /// <summary>
    /// Gets or sets the array of child queries or folders.
    /// </summary>
    public QueriesChild[] children { get; set; }
}