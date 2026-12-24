namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies search approach types for locating elements.
/// </summary>
public enum SearchApproachType
{
    /// <summary>
    /// Indicates the first matching element will be selected.
    /// </summary>
    First,

    /// <summary>
    /// Indicates the first accessible matching element will be selected.
    /// </summary>
    FirstAccessible
}