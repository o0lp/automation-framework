namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Represents the output returned by an <c>axe.run()</c> accessibility scan.
/// </summary>
public class AxeResults
{
    /// <summary>
    /// Gets or sets violations identified by axe.
    /// </summary>
    public List<AxeResultItem> Violations { get; set; } = [];

    /// <summary>
    /// Gets or sets checks axe could not fully evaluate.
    /// </summary>
    public List<AxeResultItem> Incomplete { get; set; } = [];

    /// <summary>
    /// Gets or sets checks that passed.
    /// </summary>
    public List<AxeResultItem> Passes { get; set; } = [];

    /// <summary>
    /// Gets or sets checks excluded from the run.
    /// </summary>
    public List<AxeResultItem> Inapplicable { get; set; } = [];
}
