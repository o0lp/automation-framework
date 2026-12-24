#nullable enable

namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Describes one observed keyboard-focus transition.
/// </summary>
/// <param name="Step">One-based position of the transition in the expected sequence.</param>
/// <param name="ExpectedTarget">Name of the application-defined target expected to receive focus.</param>
/// <param name="PreviousElement">Description of the element that had focus before the keyboard action.</param>
/// <param name="ActualElement">Description of the element that received focus.</param>
/// <param name="Passed">True when the observed focus matched the expected target.</param>
/// <param name="FailureReason">Reason the transition failed, if any.</param>
/// <param name="UnexpectedElements">Undeclared elements traversed while looking for the expected target.</param>
public sealed record FocusTransition(
    int Step,
    string ExpectedTarget,
    string PreviousElement,
    string ActualElement,
    bool Passed,
    string? FailureReason = null,
    IReadOnlyList<string>? UnexpectedElements = null);
