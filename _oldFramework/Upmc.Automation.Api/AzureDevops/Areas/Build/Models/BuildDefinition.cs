namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents a build definition.
/// </summary>
public class BuildDefinition
{
    /// <summary>
    /// Drafts for the build definition.
    /// </summary>
    public object[] drafts { get; set; }

    /// <summary>
    /// Identifier of the build definition.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Name of the build definition.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// URL of the build definition.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// URI of the build definition.
    /// </summary>
    public string uri { get; set; }

    /// <summary>
    /// Path of the build definition.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Type of the build definition.
    /// </summary>
    public string type { get; set; }

    /// <summary>
    /// Queue status of the build definition.
    /// </summary>
    public string queueStatus { get; set; }

    /// <summary>
    /// Revision number of the build definition.
    /// </summary>
    public int revision { get; set; }

    /// <summary>
    /// Project associated with the build definition.
    /// </summary>
    public BuildProject project { get; set; }
}