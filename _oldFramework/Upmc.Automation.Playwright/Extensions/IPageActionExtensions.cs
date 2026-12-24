#nullable enable
using Upmc.Automation.Playwright.Enums;

#pragma warning disable CS8625
// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Extension methods for Playwright <see cref="IPage"/> that provide a single unified
/// entry point — <c>RunAndWait</c> — for executing an action and immediately waiting
/// for the page to reach the correct state afterward.
///
/// WHY THIS FILE EXISTS
/// --------------------
/// Every UI interaction (click, submit, navigate) needs a follow-up wait, but different
/// interactions require different wait strategies. Without a shared entry point, callers
/// must choose and invoke the correct <c>IPageWaitingExtensions</c> method directly,
/// which leads to inconsistent patterns across tests. <c>RunAndWait</c> encapsulates
/// that choice behind a single method name driven by <see cref="WaitingOptions"/>.
///
/// HOW IT WORKS
/// ------------
/// The core overload accepts a <see cref="WaitingOptions"/> value and dispatches to the
/// matching method in <c>IPageWaitingExtensions</c>:
///   WaitForPageToLoad         → WaitForPageToLoad()
///   WaitForCompletePageToLoad → WaitForCompletePageToLoad()
///   WaitForDomToLoad          → WaitForDomToLoad()
///   WaitForLoadState          → WaitForLoadState()
///   WaitForLocatorState       → WaitForLocatorState()
///   WaitForLoggingIn          → WaitForLoggingInToBeHidden()
///   WaitForResponse           → RunAndWaitForResponse()  (URL string match)
///   WaitForResponseStatus     → RunAndWaitForResponse()  (URL + status predicate)
///
/// CONVENIENCE OVERLOADS
/// ---------------------
/// Shortcut overloads exist for the most common network-wait patterns so callers
/// do not need to pass WaitingOptions explicitly. Each pattern has both a
/// <c>Func&lt;Task&gt;</c> (async) and an <c>Action</c> (sync) variant:
///   RunAndWait(action, urlOrPredicate)                 → WaitForResponse
///   RunAndWait(action, urlOrPredicate, responseStatus) → WaitForResponseStatus
/// The async RunAndWait(action, loadState: ...) shortcut selects WaitForLoadState
/// when options are omitted, preserving task completion and errors.
///
/// SYNC ACTIONS
/// ------------
/// For synchronous actions (flag setting, counter increments, state changes) that do
/// not return a Task, use the <c>Action</c> overloads. Each one mirrors its
/// <c>Func&lt;Task&gt;</c> counterpart exactly and wraps the sync call internally:
///   RunAndWait(Action action, options, ...)             → core sync dispatcher
///   RunAndWait(Action action, urlOrPredicate)           → WaitForResponse
///   RunAndWait(Action action, urlOrPredicate, status)   → WaitForResponseStatus
///
/// QUICK REFERENCE
/// ---------------
///   After a button click (page load):
///     await page.RunAndWait("Save", () => saveButton.ClickAsync());
///
///   After a navigation (full page wait):
///     await page.RunAndWait("Navigate home", () => navLink.ClickAsync(),
///         options: WaitingOptions.WaitForCompletePageToLoad);
///
///   After a click that triggers an API call:
///     await page.RunAndWait("Delete record", () => deleteButton.ClickAsync(), "/api/records");
///
///   After a click that must return HTTP 201:
///     await page.RunAndWait("Create record", () => createButton.ClickAsync(), "/api/records", 201);
/// </summary>
public static class IPageActionExtensions
{
    extension(IPage page)
    {
        /// <summary>
        /// Shortcut overload that invokes the action and waits for a response from
        /// <paramref name="urlOrPredicate"/> that also matches <paramref name="responseStatus"/>.
        /// Delegates to RunAndWait(string, Func{Task}, WaitingOptions, LoadState, ILocator, WaitForSelectorState, string, int, int, bool)
        /// with <see cref="WaitingOptions.WaitForResponseStatus"/>.
        /// </summary>
        /// <param name="action">The action to perform (e.g., a button click).</param>
        /// <param name="urlOrPredicate">URL substring to match the expected response.</param>
        /// <param name="responseStatus">The expected HTTP status code the response must have.</param>
        /// <param name="description">A description of the action being performed, used for logging and debugging.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task<IResponse> RunAndWait(
            Func<Task> action,
            string urlOrPredicate,
            int responseStatus,
            string description = "")
        {
            return (await page.RunAndWait(
                action.Invoke,
                options: WaitingOptions.WaitForResponseStatus,
                urlOrPredicate: urlOrPredicate,
                responseStatus: responseStatus,
                description: description))!;
        }

        /// <summary>
        /// Sync <c>Action</c> variant of RunAndWait(Func{Task}, string, int, string)
        /// Wraps the synchronous <paramref name="action"/> and delegates to the async overload.
        /// Use this when the action does not perform any async Playwright calls.
        /// </summary>
        /// <param name="action">The synchronous action to perform.</param>
        /// <param name="urlOrPredicate">URL substring to match the expected response.</param>
        /// <param name="responseStatus">The expected HTTP status code the response must have.</param>
        /// <param name="description">Label shown in test logs. Defaults to the WaitingOptions name when empty.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task<IResponse?> RunAndWait(
            Action action,
            string urlOrPredicate,
            int responseStatus,
            string description = "")
        {
            return await page.RunAndWait(
                () =>
                {
                    action();
                    return Task.CompletedTask;
                },
                urlOrPredicate,
                responseStatus,
                description);
        }

        /// <summary>
        /// Shortcut overload that invokes the action and waits for any response whose URL
        /// contains <paramref name="urlOrPredicate"/>.
        /// Delegates to RunAndWait(string, Func{Task}, WaitingOptions, LoadState, ILocator, WaitForSelectorState, string, int, int, bool)
        /// with <see cref="WaitingOptions.WaitForResponse"/>.
        /// </summary>
        /// <param name="action">The action to perform (e.g., a button click).</param>
        /// <param name="urlOrPredicate">URL substring to match the expected response.</param>
        /// <param name="description">A description of the action being performed, used for logging and debugging.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task<IResponse> RunAndWait(
            Func<Task> action,
            string urlOrPredicate,
            string description = "")
        {
            return (await page.RunAndWait(
                action.Invoke,
                options: WaitingOptions.WaitForResponse,
                urlOrPredicate: urlOrPredicate,
                description: description))!;
        }

        /// <summary>
        /// Sync <c>Action</c> variant of RunAndWait(Func{Task}, string, string)
        /// Wraps the synchronous <paramref name="action"/> and delegates to the async overload.
        /// Use this when the action does not perform any async Playwright calls.
        /// </summary>
        /// <param name="action">The synchronous action to perform.</param>
        /// <param name="urlOrPredicate">URL substring to match the expected response.</param>
        /// <param name="description">Label shown in test logs. Defaults to the WaitingOptions name when empty.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task<IResponse?> RunAndWait(
            Action action,
            string urlOrPredicate,
            string description = "")
        {
            return await page.RunAndWait(
                () =>
                {
                    action();
                    return Task.CompletedTask;
                },
                urlOrPredicate, description);
        }

        /// <summary>
        /// Core dispatcher: invokes <paramref name="action"/> and then waits using the strategy
        /// selected by <paramref name="options"/>. All other <c>RunAndWait</c> overloads delegate here.
        ///
        /// Parameters are only used when their corresponding <see cref="WaitingOptions"/> case is active:
        ///   loadState           → WaitForLoadState
        ///   locator             → WaitForLocatorState
        ///   waitForSelectorState→ WaitForPageToLoad, WaitForLocatorState
        ///   urlOrPredicate      → WaitForResponse, WaitForResponseStatus
        ///   responseStatus      → WaitForResponseStatus
        /// </summary>
        /// <param name="action">The action to invoke (e.g., a button click or form submission).</param>
        /// <param name="options">The wait strategy to apply after the action completes.</param>
        /// <param name="loadState">Playwright load state to wait for. Used by WaitForLoadState. Defaults to DOMContentLoaded.</param>
        /// <param name="locator">The locator to wait on. Used by WaitForLocatorState.</param>
        /// <param name="waitForSelectorState">The selector state to wait for. Used by WaitForPageToLoad and WaitForLocatorState. Defaults to Hidden.</param>
        /// <param name="urlOrPredicate">URL substring to match. Used by WaitForResponse and WaitForResponseStatus.</param>
        /// <param name="responseStatus">Expected HTTP status code. Used by WaitForResponseStatus. Defaults to 200.</param>
        /// <param name="timeoutInSeconds">Maximum seconds to wait. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on timeout. Defaults to false.</param>
        /// <param name="description">Label shown in test logs. If null or empty, defaults to the <see cref="WaitingOptions"/> enum name.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when an unrecognised <see cref="WaitingOptions"/> value is passed.</exception>
        public async Task<IResponse?> RunAndWait(
            Func<Task> action,
            WaitingOptions options,
            LoadState loadState = LoadState.DOMContentLoaded,
            ILocator locator = null,
            WaitForSelectorState waitForSelectorState = WaitForSelectorState.Hidden,
            string urlOrPredicate = "",
            int responseStatus = 200,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false,
            string description = "")
        {
            if (string.IsNullOrEmpty(description))
            {
                description = options.ToString();
            }

            return await Helper.TimeAction(
                description: description,
                action: async () =>
                {
                    switch (options)
                    {
                        case WaitingOptions.WaitForPageToLoad:
                            await action.Invoke();
                            await page.WaitForPageToLoad(timeoutInSeconds, failOnTimeout);
                            break;
                        case WaitingOptions.WaitForCompletePageToLoad:
                            await action.Invoke();
                            await page.WaitForCompletePageToLoad(failOnTimeout);
                            break;
                        case WaitingOptions.WaitForDomToLoad:
                            await action.Invoke();
                            await page.WaitForDomToLoad(failOnTimeout);
                            break;
                        case WaitingOptions.WaitForLoadState:
                            await action.Invoke();
                            await page.WaitForLoadState(description, loadState, timeoutInSeconds: timeoutInSeconds, failOnTimeout: failOnTimeout);
                            break;
                        case WaitingOptions.WaitForLoggingIn:
                            await action.Invoke();
                            await page.WaitForLoggingInToBeHidden(timeoutInSeconds, failOnTimeout);
                            break;
                        case WaitingOptions.WaitForLocatorState:
                            await action.Invoke();
                            await page.WaitForLocatorState(locator, waitForSelectorState, timeoutInSeconds, failOnTimeout);
                            break;
                        case WaitingOptions.WaitForResponse:
                            return await page.RunAndWaitForResponse(description, async () =>
                            {
                                await action.Invoke();
                            }, urlOrPredicate, timeoutInSeconds, failOnTimeout);
                        case WaitingOptions.WaitForResponseStatus:
                            return await page.RunAndWaitForResponse(description, async () =>
                            {
                                await action.Invoke();
                            }, response => response.Url.Contains(urlOrPredicate) && response.Status == responseStatus, timeoutInSeconds, failOnTimeout);
                        case WaitingOptions.WaitForUrl:
                            await action.Invoke();
                            await page.WaitForURL(description, urlOrPredicate, timeoutInSeconds, failOnTimeout);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(options), options, null);
                    }

                    return null;
                });
        }

        /// <summary>
        /// Async load-state shortcut. Keeps calls that omit options from binding an async lambda
        /// to the synchronous Action overload, and honors the supplied load state.
        /// </summary>
        public Task<IResponse?> RunAndWait(
            Func<Task> action,
            LoadState loadState = LoadState.DOMContentLoaded,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false,
            string description = "") =>
            page.RunAndWait(
                action,
                options: WaitingOptions.WaitForLoadState,
                loadState: loadState,
                timeoutInSeconds: timeoutInSeconds,
                failOnTimeout: failOnTimeout,
                description: description);

        /// <summary>
        /// Executes an async action and observes a URL predicate through the shared URL wait,
        /// preserving millisecond timeouts, navigation state, tracing and hard failures.
        /// </summary>
        public async Task RunAndWait(
            Func<Task> action,
            Func<string, bool> urlPredicate,
            PageWaitForURLOptions options,
            string description = "Waiting for navigation")
        {
            await Helper.TimeAction(description, async () =>
            {
                await action();
                await page.WaitForURL(description, urlPredicate, options);
            });
        }

        /// <summary>
        /// Sync <c>Action</c> variant of the core dispatcher.
        /// Wraps the synchronous <paramref name="action"/> and delegates to
        /// RunAndWait(Func{Task}, WaitingOptions, LoadState, ILocator, WaitForSelectorState, string, int, int, bool, string)
        /// Use this when the action does not perform any async Playwright calls
        /// (e.g., setting a flag, incrementing a counter, or changing local state).
        /// All parameters are identical to the async overload.
        /// </summary>
        /// <param name="action">The synchronous action to perform.</param>
        /// <param name="options">The wait strategy to apply after the action completes.</param>
        /// <param name="loadState">Playwright load state to wait for. Used by WaitForLoadState. Defaults to DOMContentLoaded.</param>
        /// <param name="locator">The locator to wait on. Used by WaitForLocatorState.</param>
        /// <param name="waitForSelectorState">The selector state to wait for. Used by WaitForPageToLoad and WaitForLocatorState. Defaults to Hidden.</param>
        /// <param name="urlOrPredicate">URL substring to match. Used by WaitForResponse and WaitForResponseStatus.</param>
        /// <param name="responseStatus">Expected HTTP status code. Used by WaitForResponseStatus. Defaults to 200.</param>
        /// <param name="timeoutInSeconds">Maximum seconds to wait. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on timeout. Defaults to false.</param>
        /// <param name="description">Label shown in test logs. If null or empty, defaults to the <see cref="WaitingOptions"/> enum name.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RunAndWait(
            Action action,
            WaitingOptions options = WaitingOptions.Default,
            LoadState loadState = LoadState.DOMContentLoaded,
            ILocator locator = null,
            WaitForSelectorState waitForSelectorState = WaitForSelectorState.Hidden,
            string urlOrPredicate = "",
            int responseStatus = 200,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false,
            string description = "")
        {
            await page.RunAndWait(
                () =>
                {
                    action();
                    return Task.CompletedTask;
                },
                options,
                loadState,
                locator,
                waitForSelectorState,
                urlOrPredicate,
                responseStatus,
                timeoutInSeconds,
                failOnTimeout,
                description);
        }

        /// <summary>
        /// Executes an asynchronous action within a tracing group, logs the provided description,
        /// and records how long the action took.
        /// </summary>
        /// <remarks>
        /// This method logs the description, starts a tracing group, executes the specified action,
        /// ends the tracing group, and then logs the elapsed time. It is useful for
        /// grouping related actions, their trace data, and their duration for analysis or debugging.
        /// </remarks>
        /// <param name="description">A description of the action to be logged and used as the tracing group name.</param>
        /// <param name="action">An asynchronous delegate representing the action to execute within the tracing group.</param>
        /// <returns>A task representing the asynchronous operation of executing the action within the tracing group.</returns>
        public async Task GroupAction(string description, Func<Task> action)
        {
            TestLogs.Log.Info(description);
            await page.GroupStart(description);
            await Helper.TimeAction(description, action);
            await page.GroupEnd();
        }
    }
}