#nullable enable

namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Describes one application-defined target in an expected keyboard focus sequence.
/// </summary>
public sealed record FocusTarget
{
    /// <summary>
    /// Human-readable name used in test results.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Factory used to resolve the target when the focus transition is tested.
    /// The locator is created again for each step so that rerendered elements can be handled.
    /// </summary>
    public required Func<IPage, ILocator> Locator { get; init; }

    /// <summary>
    /// Optional condition that determines whether this target participates in the current test.
    /// This supports responsive layouts, feature flags, and application state.
    /// </summary>
    public Func<IPage, Task<bool>>? IncludeWhen { get; init; }

    /// <summary>
    /// Optional application-specific validation performed after focus reaches this target.
    /// </summary>
    public Func<IPage, ILocator, Task<bool>>? Validate { get; init; }

    /// <summary>
    /// Message returned when <see cref="Validate"/> returns false.
    /// </summary>
    public string? ValidationFailureMessage { get; init; }

    /// <summary>
    /// Determines whether this target participates in the current test run.
    /// </summary>
    /// <param name="page">Page used to evaluate <see cref="IncludeWhen"/>.</param>
    /// <returns>True when the target should be included.</returns>
    public async Task<bool> IsIncluded(IPage page) =>
        IncludeWhen is null || await IncludeWhen(page);
}
