namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents the user who created an environment.
/// </summary>
public class EnvironmentCreatedby
{
    /// <summary>
    /// Gets or sets the display name of the creator.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the URL to the creator's profile.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links related to the creator.
    /// </summary>
    public Environment_Links _links { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the creator.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name of the creator.
    /// </summary>
    public string uniqueName { get; set; }

    /// <summary>
    /// Gets or sets the image URL of the creator.
    /// </summary>
    public string imageUrl { get; set; }

    /// <summary>
    /// Gets or sets the descriptor of the creator.
    /// </summary>
    public string descriptor { get; set; }
}