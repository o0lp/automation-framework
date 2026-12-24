namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Model used for comparing shared queries by selected properties.
/// </summary>
public class SharedQueriesCompareModel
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
    /// Gets or sets the list of child queries for comparison.
    /// </summary>
    public List<QueriesChild> children { get; set; }
}