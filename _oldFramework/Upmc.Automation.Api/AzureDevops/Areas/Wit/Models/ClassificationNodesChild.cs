namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a child node within a classification node.
/// </summary>
public class ClassificationNodesChild
{
    /// <summary>
    /// Gets or sets the name of the child node.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the structure type of the child node.
    /// </summary>
    public string structureType { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the child node has children.
    /// </summary>
    public bool hasChildren { get; set; }

    /// <summary>
    /// Gets or sets the array of child nodes.
    /// </summary>
    public ClassificationNodesChild[] children { get; set; }

    /// <summary>
    /// Gets or sets the path of the child node.
    /// </summary>
    public string path { get; set; }
}