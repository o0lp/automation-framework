#nullable enable

namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Framework-neutral keyboard focus traversal result.
/// NUnit, xUnit, MSTest, or application-specific assertions can consume this result.
/// </summary>
public sealed class TabOrderResult
{
    private readonly List<FocusTransition> _transitions = [];

    /// <summary>
    /// Ordered transitions observed while testing keyboard focus behavior.
    /// </summary>
    public IReadOnlyList<FocusTransition> Transitions => _transitions;

    /// <summary>
    /// True when at least one transition was recorded and every transition passed.
    /// </summary>
    public bool Passed => _transitions.Count > 0 && _transitions.All(transition => transition.Passed);

    /// <summary>
    /// Failure message for the first failed transition, if any.
    /// </summary>
    public string? FailureMessage =>
        _transitions.FirstOrDefault(transition => !transition.Passed)?.FailureReason;

    /// <summary>
    /// Descriptions of active elements visited during the run.
    /// </summary>
    public IReadOnlyList<string> VisitedElements =>
        _transitions.Select(transition => transition.ActualElement).ToList();

    /// <summary>
    /// Records an observed transition.
    /// </summary>
    /// <param name="transition">The transition to record.</param>
    public void Add(FocusTransition transition) => _transitions.Add(transition);
}
