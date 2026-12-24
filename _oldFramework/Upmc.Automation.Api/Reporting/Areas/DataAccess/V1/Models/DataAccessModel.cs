namespace Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Models;

/// <summary>
/// Represents a data access record containing resource and value information.
/// </summary>
public class DataAccessModel
{
    /// <summary>
    /// Gets or sets the unique identifier key for the data access record.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the resource associated with the data access record.
    /// </summary>
    public string Resource { get; set; }

    /// <summary>
    /// Gets or sets the value associated with the resource in the data access record.
    /// </summary>
    public string Value { get; set; }
}