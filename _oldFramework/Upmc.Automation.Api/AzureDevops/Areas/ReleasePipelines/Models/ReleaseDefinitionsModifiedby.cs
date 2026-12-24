namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the user who last modified a release definition.
/// </summary>
public class ReleaseDefinitionsModifiedby
{
    /// <summary>
    /// Gets or sets the display name of the modifier.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the URL to the modifier's profile.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links related to the modifier.
    /// </summary>
    public ReleaseDefinitions_Links1 _links { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the modifier.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name of the modifier.
    /// </summary>
    public string uniqueName { get; set; }

    /// <summary>
    /// Gets or sets the image URL of the modifier.
    /// </summary>
    public string imageUrl { get; set; }

    /// <summary>
    /// Gets or sets the descriptor of the modifier.
    /// </summary>
    public string descriptor { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the modifier is inactive.
    /// </summary>
    public bool inactive { get; set; }
}