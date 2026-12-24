#nullable enable

namespace Upmc.Automation.Selenium.WebControls;

/// <summary>
/// Configures browser traversal and application-specific behavior.
/// </summary>
public sealed class TabOrderOptions
{
    /// <summary>
    /// Maximum time to wait for a target element to be visible and enabled.
    /// </summary>
    public TimeSpan ElementTimeout { get; init; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Maximum time to wait for focus to move after one keyboard navigation action.
    /// </summary>
    public TimeSpan FocusTimeout { get; init; } = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Polling interval used by waits that resolve target and active elements.
    /// </summary>
    public TimeSpan PollingInterval { get; init; } = TimeSpan.FromMilliseconds(100);

    /// <summary>
    /// Direction used for keyboard focus traversal.
    /// </summary>
    public FocusNavigationDirection Direction { get; init; } = FocusNavigationDirection.Forward;

    /// <summary>
    /// Establishes focus on the first expected target before traversal starts.
    /// Set this to false when the application or test fixture establishes initial focus itself.
    /// </summary>
    public bool InitializeFocus { get; init; } = true;

    /// <summary>
    /// Number of undeclared focus targets that may be traversed while looking for the next expected target.
    /// The default of zero is strict: traversal fails on the first undeclared focusable element, because
    /// silently skipping a newly introduced control can hide a regression. Set a positive value to tolerate
    /// that many undeclared targets between two expected targets.
    /// </summary>
    public int MaximumUnexpectedElements { get; init; }

    /// <summary>
    /// Optional hook invoked after each Tab or Shift+Tab action.
    /// Applications can use it to wait for animation, rendering, or component state changes.
    /// </summary>
    public Action<IWebDriver>? AfterNavigation { get; init; }

    /// <summary>
    /// Optional focus initializer. The default implementation uses JavaScript focus.
    /// Applications can replace it for iframes, shadow DOM components, or custom widgets.
    /// </summary>
    public Action<IWebDriver, IWebElement>? FocusInitializer { get; init; }

    /// <summary>
    /// Optional keyboard-navigation implementation. The default sends Tab or Shift+Tab with Selenium Actions.
    /// </summary>
    public Action<IWebDriver, FocusNavigationDirection>? Navigate { get; init; }

    /// <summary>
    /// Element comparison strategy. The default uses Selenium element equality.
    /// </summary>
    public Func<IWebElement, IWebElement, bool> ElementsAreEqual { get; init; } =
        static (expected, actual) => expected.Equals(actual);

    /// <summary>
    /// Element description strategy used in diagnostics.
    /// </summary>
    public Func<IWebElement, string> DescribeElement { get; init; } =
        TabOrderElementDescription.Create;

    /// <summary>
    /// Validates the configured values and throws when any value cannot be used.
    /// </summary>
    /// <param name="parameterName">Parameter name reported by the thrown exception.</param>
    public void Validate(string parameterName)
    {
        var message = true switch
        {
            { } when ElementTimeout <= TimeSpan.Zero => "ElementTimeout must be greater than zero.",
            { } when FocusTimeout <= TimeSpan.Zero => "FocusTimeout must be greater than zero.",
            { } when PollingInterval <= TimeSpan.Zero => "PollingInterval must be greater than zero.",
            { } when MaximumUnexpectedElements < 0 => "MaximumUnexpectedElements cannot be negative.",
            _ => null
        };

        if (message is not null)
        {
            throw new ArgumentOutOfRangeException(parameterName, message);
        }
    }
}
