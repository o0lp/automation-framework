namespace Upmc.Automation.Domain.Interfaces;

/// <summary>
/// Represents a link path with a relative path and its segments.
/// </summary>
public interface ILinkPath
{
    /// <summary>
    /// Gets or sets the relative path.
    /// </summary>
    string RelativePath { get; set; }

    /// <summary>
    /// Gets or sets the segments of the path.
    /// </summary>
    string[] Segments { get; set; }
}