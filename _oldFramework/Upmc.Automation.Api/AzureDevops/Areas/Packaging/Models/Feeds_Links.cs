namespace Upmc.Automation.Api.AzureDevops.Areas.Packaging.Models;

/// <summary>
/// Represents the links associated with a feed.
/// </summary>
public class Feeds_Links
{
    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public FeedsSelf self { get; set; }

    /// <summary>
    /// Gets or sets the packages link.
    /// </summary>
    public FeedsPackages packages { get; set; }

    /// <summary>
    /// Gets or sets the permissions link.
    /// </summary>
    public FeedsPermissions permissions { get; set; }
}