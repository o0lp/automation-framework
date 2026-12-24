namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents the details of a shared query or folder.
/// </summary>
public class QueriesValue
{
    /// <summary>
    /// Gets or sets the unique identifier of the query or folder.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the query or folder.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the path of the query or folder.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this item is a folder.
    /// </summary>
    public bool isFolder { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this item has child queries or folders.
    /// </summary>
    public bool hasChildren { get; set; }

    /// <summary>
    /// Gets or sets the array of child queries or folders.
    /// </summary>
    public QueriesChild[] children { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this query or folder is public.
    /// </summary>
    public bool isPublic { get; set; }
}