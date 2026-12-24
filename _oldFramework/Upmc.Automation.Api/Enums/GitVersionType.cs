namespace Upmc.Automation.Api.Enums;

/// <summary>
/// Specifies the type of Git version reference.
/// </summary>
public enum GitVersionType
{
    /// <summary>
    /// Reference to a branch.
    /// </summary>
    Branch = 0,

    /// <summary>
    /// Reference to a tag.
    /// </summary>
    Tag = 1,

    /// <summary>
    /// Reference to a commit.
    /// </summary>
    Commit = 2
}