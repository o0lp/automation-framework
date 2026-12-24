#nullable enable

namespace Upmc.Automation.Selenium.WebControls;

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
    /// Locator used to resolve the target when the focus transition is tested.
    /// The locator is evaluated again for each step so that rerendered elements can be handled.
    /// </summary>
    public required By Locator { get; init; }

    /// <summary>
    /// Optional condition that determines whether this target participates in the current test.
    /// This supports responsive layouts, feature flags, and application state.
    /// </summary>
    public Func<IWebDriver, bool>? IncludeWhen { get; init; }

    /// <summary>
    /// Optional application-specific validation performed after focus reaches this target.
    /// </summary>
    public Func<IWebDriver, IWebElement, bool>? Validate { get; init; }

    /// <summary>
    /// Message returned when <see cref="Validate"/> returns false.
    /// </summary>
    public string? ValidationFailureMessage { get; init; }

    internal bool IsIncluded(IWebDriver driver) => IncludeWhen?.Invoke(driver) ?? true;
}
