namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents the result of a WIQL (Work Item Query Language) query in Azure DevOps.
/// </summary>
public class Wiql
{
    /// <summary>
    /// Gets or sets the type of the query (e.g., flat, tree, or one-hop).
    /// </summary>
    public string queryType { get; set; }

    /// <summary>
    /// Gets or sets the result type of the query (e.g., workItem, workItemLink).
    /// </summary>
    public string queryResultType { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the query was executed.
    /// </summary>
    public DateTime asOf { get; set; }

    /// <summary>
    /// Gets or sets the columns returned by the query.
    /// </summary>
    public WiqlColumn[] columns { get; set; }

    /// <summary>
    /// Gets or sets the columns used for sorting the query results.
    /// </summary>
    public WiqlSortColumn[] sortColumns { get; set; }

    /// <summary>
    /// Gets or sets the work item relations returned by the query.
    /// </summary>
    public WiqlWorkItemRelations[] workItemRelations { get; set; }

    /// <summary>
    /// Gets or sets the work items returned by the query.
    /// </summary>
    public WiqlWorkItems[] workItems { get; set; }
}