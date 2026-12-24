namespace Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

/// <summary>
/// Represents the user who last modified an environment.
/// </summary>
public class EnvironmentLastmodifiedby
{
    /// <summary>
    /// Gets or sets the display name of the last modifier.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the URL to the last modifier's profile.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links related to the last modifier.
    /// </summary>
    public Environment_Links1 _links { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the last modifier.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name of the last modifier.
    /// </summary>
    public string uniqueName { get; set; }

    /// <summary>
    /// Gets or sets the image URL of the last modifier.
    /// </summary>
    public string imageUrl { get; set; }

    /// <summary>
    /// Gets or sets the descriptor of the last modifier.
    /// </summary>
    public string descriptor { get; set; }
}