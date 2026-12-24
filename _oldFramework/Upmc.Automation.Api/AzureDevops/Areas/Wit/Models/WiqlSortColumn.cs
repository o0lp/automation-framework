namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a sort column in a WIQL query result.
/// </summary>
public class WiqlSortColumn
{
    /// <summary>
    /// Gets or sets the field used for sorting.
    /// </summary>
    public WiqlField field { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the sort is descending.
    /// </summary>
    public bool descending { get; set; }
}