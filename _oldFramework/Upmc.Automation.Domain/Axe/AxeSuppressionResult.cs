namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Represents filtered Axe results and suppression match details.
/// </summary>
public sealed class AxeSuppressionResult
{
    /// <summary>
    /// Gets or sets the filtered Axe results after suppressions are applied.
    /// </summary>
    public AxeResults FilteredResults { get; set; } = new();

    /// <summary>
    /// Gets or sets ignored rule ids that did not match any violations.
    /// </summary>
    public List<string> UnusedIgnoredRules { get; set; } = [];

    /// <summary>
    /// Gets or sets ignored rule-target suppressions that did not match any violations.
    /// </summary>
    public List<AxeIgnoredRuleTarget> UnusedIgnoredRuleTargets { get; set; } = [];

    /// <summary>
    /// Gets or sets the number of full violation rules suppressed.
    /// </summary>
    public int SuppressedRuleCount { get; set; }

    /// <summary>
    /// Gets or sets the number of violation nodes suppressed by rule-target matching.
    /// </summary>
    public int SuppressedNodeCount { get; set; }
}