namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents links related to a release user.
/// </summary>
public class ReleasesLinks
{
    /// <summary>
    /// Gets or sets the avatar link.
    /// </summary>
    public ReleasesAvatar avatar { get; set; }
}

/// <summary>
/// Represents an avatar link for a release user.
/// </summary>
public class ReleasesAvatar
{
    /// <summary>
    /// Gets or sets the URL to the avatar image.
    /// </summary>
    public string href { get; set; }
}