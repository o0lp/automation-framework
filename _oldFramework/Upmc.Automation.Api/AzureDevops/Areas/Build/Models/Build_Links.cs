namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents links related to a build.
/// </summary>
public class Build_Links
{
    /// <summary>
    /// Self link.
    /// </summary>
    public BuildSelf self { get; set; }

    /// <summary>
    /// Web link.
    /// </summary>
    public BuildWeb web { get; set; }

    /// <summary>
    /// Source version display URI link.
    /// </summary>
    public BuildSourceversiondisplayuri sourceVersionDisplayUri { get; set; }

    /// <summary>
    /// Timeline link.
    /// </summary>
    public BuildTimeline timeline { get; set; }

    /// <summary>
    /// Badge link.
    /// </summary>
    public BuildBadge badge { get; set; }
}