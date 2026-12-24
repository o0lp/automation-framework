namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Represents a single DOM node result returned by axe.
/// </summary>
public class AxeResultNode
{
    /// <summary>
    /// Gets or sets the CSS/XPath-like selectors to the affected node.
    /// </summary>
    [System.Text.Json.Serialization.JsonConverter(typeof(AxeTargetListJsonConverter))]
    public List<string> Target { get; set; } = [];

    /// <summary>
    /// Gets or sets the HTML snippet of the affected node.
    /// </summary>
    public string Html { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the human-readable failure summary.
    /// </summary>
    public string FailureSummary { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the severity impact of the node result.
    /// </summary>
    public string Impact { get; set; } = string.Empty;
}
