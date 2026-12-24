namespace Upmc.Automation.Api.Enums;

/// <summary>
/// Specifies the recursion type for version control queries.
/// </summary>
public enum VersionControlRecursionType
{
    /// <summary>
    /// No recursion; only the specified item.
    /// </summary>
    None = 0,

    /// <summary>
    /// One level of recursion; includes immediate children.
    /// </summary>
    OneLevel = 1,

    /// <summary>
    /// One level plus nested empty folders.
    /// </summary>
    OneLevelPlusNestedEmptyFolders = 4,

    /// <summary>
    /// Full recursion; includes all descendants.
    /// </summary>
    Full = 120
}