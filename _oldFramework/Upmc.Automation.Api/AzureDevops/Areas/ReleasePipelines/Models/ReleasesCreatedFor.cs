namespace Upmc.Automation.Api.AzureDevops.Areas.ReleasePipelines.Models;

/// <summary>
/// Represents the user for whom a release was created.
/// </summary>
public class ReleasesCreatedFor
{
    /// <summary>
    /// Gets or sets the display name of the user.
    /// </summary>
    public string displayName { get; set; }

    /// <summary>
    /// Gets or sets the URL to the user's profile.
    /// </summary>
    public string url { get; set; }

    /// <summary>
    /// Gets or sets the links related to the user.
    /// </summary>
    public ReleasesLinks2 _links { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the user.
    /// </summary>
    public string id { get; set; }

    /// <summary>
    /// Gets or sets the unique name of the user.
    /// </summary>
    public string uniqueName { get; set; }

    /// <summary>
    /// Gets or sets the image URL of the user.
    /// </summary>
    public string imageUrl { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the user is a container.
    /// </summary>
    public bool isContainer { get; set; }

    /// <summary>
    /// Gets or sets the descriptor of the user.
    /// </summary>
    public string descriptor { get; set; }
}

/// <summary>
/// Represents links related to a release created-for user.
/// </summary>
public class ReleasesLinks2
{
    /// <summary>
    /// Gets or sets the avatar link.
    /// </summary>
    public ReleasesAvatar2 avatar { get; set; }
}

/// <summary>
/// Represents an avatar link for a release created-for user.
/// </summary>
public class ReleasesAvatar2
{
    /// <summary>
    /// Gets or sets the URL to the avatar image.
    /// </summary>
    public string href { get; set; }
}