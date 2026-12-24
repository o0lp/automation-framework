namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Represents an individual axe rule result.
/// </summary>
public class AxeResultItem
{
    /// <summary>
    /// Gets or sets the unique axe rule id.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the severity impact of the rule result.
    /// </summary>
    public string Impact { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the rule description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the remediation guidance label.
    /// </summary>
    public string Help { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the URL to remediation details.
    /// </summary>
    public string HelpUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the tags associated with the axe rule.
    /// </summary>
    public List<string> Tags { get; set; } = [];

    /// <summary>
    /// Gets or sets the nodes affected by this rule.
    /// </summary>
    public List<AxeResultNode> Nodes { get; set; } = [];
}
