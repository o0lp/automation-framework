namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a classification node in Azure DevOps, such as an area or iteration path.
/// </summary>
public class ClassificationNodes
{
    /// <summary>
    /// Gets or sets the unique identifier of the classification node.
    /// </summary>
    public int id { get; set; }

    /// <summary>
    /// Gets or sets the string identifier of the classification node.
    /// </summary>
    public string identifier { get; set; }

    /// <summary>
    /// Gets or sets the name of the classification node.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the structure type (e.g., "area" or "iteration").
    /// </summary>
    public string structureType { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the node has child nodes.
    /// </summary>
    public bool hasChildren { get; set; }

    /// <summary>
    /// Gets or sets the array of child classification nodes.
    /// </summary>
    public ClassificationNodesChild[] children { get; set; }

    /// <summary>
    /// Gets or sets the path of the classification node.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets the links associated with the classification node.
    /// </summary>
    public ClassificationNodes_Links _links { get; set; }

    /// <summary>
    /// Gets or sets the URL of the classification node.
    /// </summary>
    public string url { get; set; }
}