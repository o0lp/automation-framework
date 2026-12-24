namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the release definition details.
/// </summary>
public class ReleasesReleaseDefinition
{
    /// <summary>
    /// Gets or sets the unique identifier of the release definition.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the name of the release definition.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the path of the release definition.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets the project reference associated with the release definition.
    /// </summary>
    public object projectReference { get; set; }

    /// <summary>
    /// Gets or sets the URL to the release definition resource.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links related to the release definition.
    /// </summary>
    public ReleasesLinks3 _links { get; set; }
}

/// <summary>
/// Represents links related to a release definition.
/// </summary>
public class ReleasesLinks3
{
    /// <summary>
    /// Gets or sets the self link.
    /// </summary>
    public ReleasesSelf self { get; set; }

    /// <summary>
    /// Gets or sets the web link.
    /// </summary>
    public ReleasesWeb web { get; set; }
}

/// <summary>
/// Represents the self link for a release definition.
/// </summary>
public class ReleasesSelf
{
    /// <summary>
    /// Gets or sets the URL to the release definition itself.
    /// </summary>
    public string href { get; set; }
}

/// <summary>
/// Represents the web link for a release definition.
/// </summary>
public class ReleasesWeb
{
    /// <summary>
    /// Gets or sets the URL to the web resource.
    /// </summary>
    public string href { get; set; }
}