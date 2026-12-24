namespace Upmc.Automation.Api.AzureDevops.Areas.Items.Models;

/// <summary>
/// Represents a single item in a Git repository, such as a file or folder.
/// </summary>
public class RepoItemModel
{
    /// <summary>
    /// Gets or sets the type of the Git object (e.g., "blob", "tree").
    /// </summary>
    public string GitObjectType { get; set; }

    /// <summary>
    /// Gets or sets the path of the item within the repository.
    /// </summary>
    public string Path { get; set; }

    /// <summary>
    /// Gets or sets the object ID (SHA) of the item.
    /// </summary>
    public string ObjectId { get; set; }

    /// <summary>
    /// Gets or sets the URL to the item resource.
    /// </summary>
    public string Url { get; set; }
}