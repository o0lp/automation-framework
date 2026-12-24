#nullable enable
using Upmc.Automation.Playwright.Enums;

namespace Upmc.Automation.Playwright.Models;

/// <summary>
/// Represents configurable options for navigation flows that execute an action
/// and wait for a URL or predicate transition.
/// </summary>
public sealed class NavigateToPageOptions
{
    /// <summary>
    /// Gets or sets the asynchronous action that triggers navigation.
    /// </summary>
    public Func<Task> Action { get; set; } = () => Task.CompletedTask;

    /// <summary>
    /// Gets or sets the URL or predicate used by RunAndWait to detect navigation completion.
    /// </summary>
    public string UrlOrPredicate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the waiting behavior applied when returning the next page object.
    /// </summary>
    public WaitingOptions WaitingOptions { get; set; } = WaitingOptions.Default;

    /// <summary>
    /// Gets or sets whether network activity logging is enabled during navigation.
    /// </summary>
    public bool LogNetworkInformation { get; set; } = true;

    /// <summary>
    /// Gets or sets the load state to wait for before returning the page object.
    /// </summary>
    public LoadState LoadState { get; set; } = LoadState.DOMContentLoaded;

    /// <summary>
    /// Gets or sets an optional locator used by waiting strategies that require an element state.
    /// </summary>
    public ILocator? Locator { get; set; }

    /// <summary>
    /// Gets or sets the selector state used when waiting on a locator.
    /// </summary>
    public WaitForSelectorState SelectorState { get; set; } = WaitForSelectorState.Visible;

    /// <summary>
    /// Gets or sets an optional URL used by waiting strategies that require URL matching.
    /// </summary>
    public string? Url { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the timeout in seconds for navigation-related waits.
    /// </summary>
    public int TimeoutInSeconds { get; set; } = 60;

    /// <summary>
    /// Gets or sets the expected HTTP status code for the response captured by RunAndWait.
    /// </summary>
    public int ResponseStatus { get; set; } = 200;
}
