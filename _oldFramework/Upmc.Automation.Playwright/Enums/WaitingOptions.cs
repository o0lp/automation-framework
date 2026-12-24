namespace Upmc.Automation.Playwright.Enums;

/// <summary>
/// Specifies which Playwright wait strategy to apply after an action or navigation.
/// Used as a <see cref="FlagsAttribute"/> enum so multiple strategies can be combined
/// with the bitwise OR operator when more than one wait is required.
///
/// Each value maps directly to a method in <c>IPageWaitingExtensions</c>:
///   WaitForPageToLoad         → waits for all known app loading indicators to hide
///   WaitForCompletePageToLoad → waits for DOM readiness plus jQuery / Angular idle
///   WaitForDomToLoad          → waits for document.readyState === 'complete'
///   WaitForLoadState          → waits for Playwright's native load state (DOMContentLoaded, Load, NetworkIdle)
///   WaitForLocatorState       → waits for a specific locator to reach a selector state
///   WaitForLoggingIn          → waits for the "Logging in..." OAuth heading to disappear
///   WaitForResponse           → waits for a network response triggered by an action
///   WaitForResponseStatus     → waits for a response matching a specific HTTP status code
///
/// Example Usage:
///   WaitingOptions.WaitForPageToLoad
///   WaitingOptions.WaitForLoadState | WaitingOptions.WaitForPageToLoad
/// </summary>
[Flags]
public enum WaitingOptions
{
    /// <summary>
    /// Waits for all known app-level loading indicators (spinners, overlays, loading bars)
    /// to reach the <c>Hidden</c> selector state before continuing.
    /// This is the base / default value (0) and the most common wait used after navigations.
    /// Maps to <c>IPageWaitingExtensions.WaitForPageToLoad()</c>.
    /// </summary>
    WaitForPageToLoad = 0,

    /// <summary>
    /// Waits for the page to be fully ready by sequentially checking DOM readiness,
    /// jQuery AJAX activity, and Angular HTTP pending requests — skipping each framework
    /// check when that framework is not detected on the page.
    /// Maps to <c>IPageWaitingExtensions.WaitForCompletePageToLoad()</c>.
    /// </summary>
    WaitForCompletePageToLoad = 1,

    /// <summary>
    /// Waits for the browser's document to reach a fully-loaded ready state by evaluating
    /// <c>document.readyState === 'complete'</c> in the page context.
    /// Maps to <c>IPageWaitingExtensions.WaitForDomToLoad()</c>.
    /// </summary>
    WaitForDomToLoad = 2,

    /// <summary>
    /// Waits for Playwright's native load state (DOMContentLoaded, Load, or NetworkIdle)
    /// to be reached. Does not check app-specific loading indicators.
    /// Maps to <c>IPageWaitingExtensions.WaitForLoadState()</c>.
    /// </summary>
    WaitForLoadState = 4,

    /// <summary>
    /// Waits for a specific locator to reach the desired selector state
    /// (Visible, Hidden, Attached, or Detached).
    /// Maps to <c>IPageWaitingExtensions.WaitForLocatorState()</c>.
    /// </summary>
    WaitForLocatorState = 8,

    /// <summary>
    /// Waits for the "Logging in..." OAuth heading to become hidden, confirming that
    /// the authentication redirect has completed and the application is ready to use.
    /// Maps to <c>IPageWaitingExtensions.WaitForLoggingInToBeHidden()</c>.
    /// </summary>
    WaitForLoggingIn = 16,

    /// <summary>
    /// Executes an action and waits for the next matching network response to complete.
    /// Used to assert on API calls triggered by a UI interaction without race conditions.
    /// Maps to <c>IPageWaitingExtensions.RunAndWaitForResponse()</c>.
    /// </summary>
    WaitForResponse = 32,

    /// <summary>
    /// Waits for a network response that matches a specific HTTP status code.
    /// Use when the test must confirm both the response URL and its status before proceeding.
    /// Maps to <c>IPageWaitingExtensions.RunAndWaitForResponse()</c> with status assertion.
    /// </summary>
    WaitForResponseStatus = 64,

    /// <summary>
    /// Waits for the page URL to change after an action, confirming that navigation has occurred.
    /// Maps to <c>IPageWaitingExtensions.WaitForUrlChange()</c>.   
    /// </summary>
    WaitForUrl = 128,

    /// <summary>
    /// The default wait strategy — equivalent to <see cref="WaitForDomToLoad"/>.
    /// Waits for all known app loading indicators to hide before continuing.
    /// </summary>
    Default = WaitForDomToLoad
}
