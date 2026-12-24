namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Represents a rule and target selector combination to suppress for Axe violations.
/// </summary>
public sealed class AxeIgnoredRuleTarget
{
    /// <summary>
    /// Gets or sets the Axe rule id to suppress.
    /// </summary>
    public string RuleId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the target selector to suppress within the specified rule.
    /// </summary>
    public string Target { get; set; } = string.Empty;
}