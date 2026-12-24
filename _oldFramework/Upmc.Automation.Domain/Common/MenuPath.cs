namespace Upmc.Automation.Domain.Common;

/// <summary>
/// menu path implementation
/// </summary>
public class MenuPath : IMenuPath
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