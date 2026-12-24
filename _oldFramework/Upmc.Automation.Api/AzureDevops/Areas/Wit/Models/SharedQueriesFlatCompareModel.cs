namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Model used for comparing shared queries in a flat structure.
/// </summary>
public class SharedQueriesFlatCompareModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the shared query.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the name of the shared query.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the path of the shared query.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the shared query is a folder.
    /// </summary>
    public bool isFolder { get; set; }

    /// <summary>
    /// Gets or sets the WIQL (Work Item Query Language) string for the query.
    /// </summary>
    public string wiql { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the shared query has children.
    /// </summary>
    public bool hasChildren { get; set; }
}