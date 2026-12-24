using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies sort order types for ordering operations.
/// </summary>
public enum SortOrder
{
    /// <summary>
    /// Ascending sort order.
    /// </summary>
    [Description("ASC")] Asc,

    /// <summary>
    /// Descending sort order.
    /// </summary>
    [Description("DESC")] Desc,

    /// <summary>
    /// No sort order.
    /// </summary>
    [Description("NONE")] None
}