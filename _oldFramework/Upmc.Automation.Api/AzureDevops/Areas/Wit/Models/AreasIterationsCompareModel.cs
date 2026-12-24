namespace Upmc.Automation.Api.AzureDevops.Areas.Wit.Models;

/// <summary>
/// Represents a model for comparing areas or iterations, including children.
/// </summary>
public class AreasIterationsCompareModel
{
    /// <summary>
    /// Gets or sets the name of the area or iteration.
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// Gets or sets the path of the area or iteration.
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// Gets or sets the structure type.
    /// </summary>
    public string structureType { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the node has children.
    /// </summary>
    public bool hasChildren { get; set; }

    /// <summary>
    /// Gets or sets the list of child nodes.
    /// </summary>
    public List<ClassificationNodesChild> children { get; set; }
}