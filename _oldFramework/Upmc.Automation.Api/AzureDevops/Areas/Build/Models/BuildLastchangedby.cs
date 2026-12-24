namespace Upmc.Automation.Api.AzureDevops.Areas.Build.Models;

/// <summary>
/// Represents the user who last changed the build.
/// </summary>
public class BuildLastchangedby
{
    /// <summary>
    /// Display name of the user.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// URL of the user.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Links related to the user.
    /// </summary>
    public Build_Links3 _links { get; set; }

    /// <summary>
    /// Identifier of the user.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Unique name of the user.
    /// </summary>
    public string uniqueName { get; set; }

    /// <summary>
    /// Image URL of the user.
    /// </summary>
    public string imageUrl { get; set; }

    /// <summary>
    /// Descriptor of the user.
    /// </summary>
    public string descriptor { get; set; }
}