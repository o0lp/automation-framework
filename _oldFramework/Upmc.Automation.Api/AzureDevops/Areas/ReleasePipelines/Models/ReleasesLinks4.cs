namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents links related to a release.
/// </summary>
public class ReleasesLinks4
{
    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public ReleasesSelf1 self { get; set; }

    /// <summary>
    /// Gets or sets the web link.
    /// </summary>
    public ReleasesWeb1 web { get; set; }
}

/// <summary>
/// Represents the self link for a release.
/// </summary>
public class ReleasesSelf1
{
    /// <summary>
    /// Gets or sets the URL to the release itself.
    /// </summary>
    public string href { get; set; }
}

/// <summary>
/// Represents the web link for a release.
/// </summary>
public class ReleasesWeb1
{
    /// <summary>
    /// Gets or sets the URL to the web resource.
    /// </summary>
    public string href { get; set; }
}