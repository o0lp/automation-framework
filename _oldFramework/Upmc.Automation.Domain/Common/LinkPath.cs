namespace Upmc.Automation.Domain.Common;

/// <summary>
/// link path implementation
/// </summary>
public class LinkPath : ILinkPath
{
    /// <summary>
    /// relative path
    /// </summary>
    public string RelativePath { get; set; }
    /// <summary>
    /// segments
    /// </summary>
    public string[] Segments { get; set; }
}