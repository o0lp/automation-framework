#nullable enable
#pragma warning disable CS8625
// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Extension methods for Playwright <see cref="IPage"/> that standardize how tests wait for
/// page load states, locator states, navigation, network responses, and app-specific loading indicators.
///
/// WHY THIS FILE EXISTS
/// --------------------
/// Playwright's built-in wait primitives (WaitForLoadStateAsync, WaitForURLAsync, etc.) are powerful
/// but low-level. Without a consistent wrapper layer, every test must repeat the same timeout conversion,
/// log grouping, and error handling boilerplate. This file encapsulates that into named, logged methods.
///
/// COMMON PATTERNS USED THROUGHOUT
/// --------------------------------
///   GroupStart / GroupEnd    — wraps every wait in a named log group so test output is readable
///                              and failures are easy to trace back to a specific wait step.
///   GetMillisecondsFromSeconds — all public APIs accept seconds (human-readable) and convert
///                              internally to milliseconds (Playwright's native unit).
///   try/catch on Exception   — most waits catch and swallow exceptions so a non-critical wait
///                              (e.g., waiting for a loading bar that may not exist) does not
///                              fail the test. Methods that should fail use failOnTimeout or
///                              throw TestException explicitly.
///
/// LOAD STATE HIERARCHY
/// --------------------
/// When waiting for a page to be "ready", the methods form a hierarchy:
///   1. WaitForDomToLoad()         — document.readyState === 'complete'
///   2. WaitForJQueryToLoad()      — jQuery.active === 0  (if jQuery is present)
///   3. WaitForAngularToLoad()     — Angular $http pending === 0  (if Angular is present)
///   4. WaitForPageToLoad()        — waits for all app-specific loading indicators to hide
///   5. WaitForLoadState()         — orchestrates all of the above via shouldWaitForPage flag
///
/// QUICK REFERENCE
/// ---------------
///   After navigation (typical):
///     await page.WaitForLoadState("After nav", shouldWaitForPage: true);
///
///   Wait for a specific locator state:
///     await page.WaitForLocatorState(locator, WaitForSelectorState.Visible);
///
///   Wait for all elements matching a locator:
///     await page.WaitForAll("Rows loaded", rowLocator, WaitForSelectorState.Visible);
///
///   Wait for a network response triggered by an action:
///     var response = await page.RunAndWaitForResponse("Save clicked", () => saveButton.ClickAsync(), "/api/save");
///
///   Wait for post-OAuth auth redirect to complete:
///     await page.WaitForLoggingInToBeHidden();
/// </summary>
public static class IPageWaitingExtensions
{
    extension(IPage page)
    {
        /// <summary>
        /// Waits for a single locator to reach the specified selector state.
        /// Returns immediately if the locator already satisfies the condition.
        ///
        /// Pattern Demonstrated: Single-element state wait
        ///   Wraps Playwright's <c>locator.WaitForAsync()</c> with GroupStart/GroupEnd logging
        ///   so the wait appears as a named step in test output.
        ///   By default, timeout exceptions are swallowed so a non-critical wait does not fail
        ///   the test. Pass <c>failOnTimeout: true</c> to throw <see cref="TestException"/> with
        ///   the locator, state, timeout, and current URL instead.
        ///   Use <see cref="WaitForAll"/> if you need all elements to settle.
        ///
        /// Common selector states:
        ///   Visible  — element exists in the DOM and is visible
        ///   Hidden   — element is hidden or does not exist in the DOM
        ///   Attached — element is present in the DOM (regardless of visibility)
        ///   Detached — element is removed from the DOM
        ///
        /// Example Usage:
        ///   await page.WaitForLocatorState(spinner, WaitForSelectorState.Hidden);
        ///   await page.WaitForLocatorState(saveButton, WaitForSelectorState.Visible, timeoutInSeconds: 30);
        /// </summary>
        /// <param name="locator">The locator to wait for.</param>
        /// <param name="waitForSelectorState">The desired selector state to wait for.</param>
        /// <param name="timeoutInSeconds">Maximum seconds to wait. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on timeout. Defaults to false (swallow and continue).</param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForLocatorState(
            ILocator locator,
            WaitForSelectorState waitForSelectorState,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false
        )
        {
            await Helper.TimeAction(
                $"WaitForLocatorState — waiting for locator '{locator}' to reach state '{waitForSelectorState.Description()}' (timeout: {timeoutInSeconds}s)",
                async () =>
                {
                    try
                    {
                        await page.GroupStart($"Waiting For Locator: {locator} State: {waitForSelectorState.Description()}");

                        var timeoutInMilliseconds = timeoutInSeconds.GetMillisecondsFromSeconds();

                        await locator.WaitForAsync(new LocatorWaitForOptions { State = waitForSelectorState, Timeout = timeoutInMilliseconds });
                        await page.GroupEnd();
                    } catch (TimeoutException ex)
                    {
                        await page.GroupEnd();
                        var message = new StringBuilder()
                            .AppendLine("Timed out waiting for locator state.")
                            .AppendLine("  Method     : WaitForLocatorState")
                            .AppendLine($"  Locator    : {locator}")
                            .AppendLine($"  State      : {waitForSelectorState.Description()}")
                            .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        if (failOnTimeout)
                        {
                            throw new TestException(message);
                        }
                    } catch (Exception)
                    {
                        await page.GroupEnd();
                    }
                });
        }

        /// <summary>
        /// Executes an action (e.g., a button click) and waits for a network response matching
        /// the specified URL pattern to complete. Throws if the response time exceeds the timeout.
        ///
        /// Pattern Demonstrated: Action-triggered network response capture
        ///   Playwright's <c>RunAndWaitForResponseAsync</c> intercepts the next response whose URL
        ///   matches <paramref name="urlOrPredicate"/> while the <paramref name="action"/> runs.
        ///   This is the correct way to assert on an API call triggered by a UI interaction
        ///   without introducing race conditions from observing responses after the fact.
        ///
        /// Response Timing Check:
        ///   After capturing the response, this method measures the actual round-trip time
        ///   (ResponseStart - RequestStart). If it exceeds <paramref name="timeoutInSeconds"/>,
        ///   a <see cref="TestException"/> is thrown with the URL, expected timeout, and actual time.
        ///   This surfaces slow API calls as explicit test failures rather than silent slowness.
        ///
        /// Example Usage:
        ///   var response = await page.RunAndWaitForResponse(
        ///       "Save clicked",
        ///       async () => await saveButton.ClickAsync(),
        ///       "/api/records/save"
        ///   );
        ///   Verify(response.Status).Equals(200);
        /// </summary>
        /// <param name="description">Label shown in the test log group for this wait step.</param>
        /// <param name="action">The async action that triggers the network response (e.g., a click).</param>
        /// <param name="urlOrPredicate">URL substring or pattern to match the expected response.</param>
        /// <param name="timeoutInSeconds">Maximum seconds allowed for the response. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> when the response time exceeds the timeout. Defaults to false (return response and continue).</param>
        /// <returns>The matched <see cref="IResponse"/> object for further assertion.</returns>
        /// <exception cref="TestException">Thrown if the response time exceeds the timeout and failOnTimeout is true.</exception>
        public async Task<IResponse?> RunAndWaitForResponse(
            string description,
            Func<Task> action,
            string urlOrPredicate,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false
        )
        {
            return await Helper.TimeAction<IResponse?>(
                $"RunAndWaitForResponse — triggering action and waiting for network response matching '{urlOrPredicate}' (timeout: {timeoutInSeconds}s)",
                async () =>
                {
                    await page.GroupStart(description);

                    var timeoutInMilliseconds = timeoutInSeconds.GetMillisecondsFromSeconds();
                    IResponse response;

                    try
                    {
                        response = await page.RunAndWaitForResponseAsync(action, urlOrPredicate, new PageRunAndWaitForResponseOptions { Timeout = timeoutInMilliseconds });
                    } catch (TimeoutException ex)
                    {
                        await page.GroupEnd();
                        var timeoutMessage = new StringBuilder()
                            .AppendLine("Timed out waiting for network response.")
                            .AppendLine($"  Method     : RunAndWaitForResponse")
                            .AppendLine($"  Description: {description}")
                            .AppendLine($"  URL Pattern: {urlOrPredicate}")
                            .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        return failOnTimeout ? throw new TestException(timeoutMessage) : null;
                    } catch (Exception ex)
                    {
                        await page.GroupEnd();
                        var errorMessage = new StringBuilder()
                            .AppendLine("Unexpected error waiting for network response.")
                            .AppendLine($"  Method     : RunAndWaitForResponse")
                            .AppendLine($"  Description: {description}")
                            .AppendLine($"  URL Pattern: {urlOrPredicate}")
                            .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        return failOnTimeout ? throw new TestException(errorMessage) : null;
                    }

                    var totalTimeMs = response.Request.Timing.ResponseStart - response.Request.Timing.RequestStart;

                    await page.GroupEnd();
                    if (!failOnTimeout || !(totalTimeMs > timeoutInMilliseconds))
                    {
                        return response;
                    }

                    var message = new StringBuilder()
                        .AppendLine("Response time exceeded timeout.")
                        .AppendLine($"  Method     : RunAndWaitForResponse")
                        .AppendLine($"  Description: {description}")
                        .AppendLine($"  API        : {response.Url}")
                        .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                        .AppendLine($"  Actual Time: {totalTimeMs / 1000}s")
                        .Append($"  Current URL: {page.Url}")
                        .ToString();

                    throw new TestException(message);
                });
        }

        /// <summary>
        /// Overload of RunAndWaitForResponse(string, Func<Task>, string, int, bool)"/> that accepts a predicate for more flexible response matching.</Task>
        /// </summary>
        /// <param name="description">Label shown in the test log group for this wait step.</param>
        /// <param name="action">The async action that triggers the network response (e.g., a click).</param>
        /// <param name="urlOrPredicate">Predicate to match the expected response.</param>
        /// <param name="timeoutInSeconds">Maximum seconds allowed for the response. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> when the response time exceeds the timeout. Defaults to false (return response and continue).</param>
        /// <returns>The matched <see cref="IResponse"/> object for further assertion.</returns>
        /// <exception cref="TestException">Thrown if the response time exceeds the timeout and failOnTimeout is true.</exception>
        public async Task<IResponse?> RunAndWaitForResponse(
            string description,
            Func<Task> action,
            Func<IResponse, bool> urlOrPredicate,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false
        )
        {
            return await Helper.TimeAction<IResponse?>(
                $"RunAndWaitForResponse — triggering action and waiting for network response matching predicate (timeout: {timeoutInSeconds}s)",
                async () =>
                {
                    await page.GroupStart(description);

                    var timeoutInMilliseconds = timeoutInSeconds.GetMillisecondsFromSeconds();
                    IResponse response;

                    try
                    {
                        response = await page.RunAndWaitForResponseAsync(action, urlOrPredicate, new PageRunAndWaitForResponseOptions { Timeout = timeoutInMilliseconds });
                    } catch (TimeoutException ex)
                    {
                        await page.GroupEnd();
                        var timeoutMessage = new StringBuilder()
                            .AppendLine("Timed out waiting for network response.")
                            .AppendLine($"  Method     : RunAndWaitForResponse")
                            .AppendLine($"  Description: {description}")
                            .AppendLine($"  URL Pattern: (predicate)")
                            .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        return failOnTimeout ? throw new TestException(timeoutMessage) : null;
                    } catch (Exception ex)
                    {
                        await page.GroupEnd();
                        var errorMessage = new StringBuilder()
                            .AppendLine("Unexpected error waiting for network response.")
                            .AppendLine($"  Method     : RunAndWaitForResponse")
                            .AppendLine($"  Description: {description}")
                            .AppendLine($"  URL Pattern: (predicate)")
                            .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        return failOnTimeout ? throw new TestException(errorMessage) : null;
                    }

                    var totalTimeMs = response.Request.Timing.ResponseStart - response.Request.Timing.RequestStart;

                    await page.GroupEnd();
                    if (!failOnTimeout || !(totalTimeMs > timeoutInMilliseconds))
                    {
                        return response;
                    }

                    var message = new StringBuilder()
                        .AppendLine("Response time exceeded timeout.")
                        .AppendLine($"  Method     : RunAndWaitForResponse")
                        .AppendLine($"  Description: {description}")
                        .AppendLine($"  API        : {response.Url}")
                        .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                        .AppendLine($"  Actual Time: {totalTimeMs / 1000}s")
                        .Append($"  Current URL: {page.Url}")
                        .ToString();

                    throw new TestException(message);
                });
        }

        /// <summary>
        /// Waits for the main frame to navigate to a URL matching the given regular expression,
        /// then waits for the page to reach DOMContentLoaded before returning.
        ///
        /// Pattern Demonstrated: Post-navigation URL assertion
        ///   After triggering a navigation (e.g., clicking a link or submitting a form),
        ///   call this method to block until the browser's address bar reflects the expected
        ///   route. The regex match is exact — the full URL is tested, so partial patterns
        ///   must include wildcards (e.g., ".*dashboard.*").
        ///
        ///   Internally uses <c>WaitForURLAsync</c> with <c>WaitUntilState.DOMContentLoaded</c>
        ///   so the page is minimally interactive before the test continues.
        ///   With failOnTimeout enabled, timeout becomes TestException and other errors propagate.
        ///   Otherwise the wait remains best-effort.
        ///
        /// When to Use:
        ///   - After clicking a nav link: await page.WaitForURL("After nav", ".*dashboard.*");
        ///   - After OAuth redirect:      await page.WaitForURL("Post-login", ".*home.*");
        ///   - Avoid using this for same-page query-string changes; prefer WaitForLoadState instead.
        ///
        /// Example Usage:
        ///   await page.WaitForURL("Redirected to home", ".*\\/home$");
        ///   await page.WaitForURL("Dashboard loaded", ".*dashboard.*", timeoutInSeconds: 30);
        /// </summary>
        /// <param name="description">Label shown in the test log group for this wait step.</param>
        /// <param name="urlRegex">Regular expression string to match against the full page URL.</param>
        /// <param name="timeoutInSeconds">Maximum seconds to wait for the URL match. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on timeout. Defaults to false (swallow and continue).</param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForURL(string description,
            string urlRegex,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false)
        {
            await Helper.TimeAction(
                $"WaitForURL — waiting for page URL to match '{urlRegex}' (timeout: {timeoutInSeconds}s)",
                async () =>
                {
                    try
                    {
                        await page.GroupStart(description);

                        var timeoutInMilliseconds = timeoutInSeconds.GetMillisecondsFromSeconds();

                        await page.WaitForURLAsync(new Regex(urlRegex), new PageWaitForURLOptions { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = timeoutInMilliseconds });
                        await page.GroupEnd();
                    } catch (TimeoutException ex)
                    {
                        await page.GroupEnd();
                        var message = new StringBuilder()
                            .AppendLine("Timed out waiting for URL match.")
                            .AppendLine("  Method     : WaitForURL")
                            .AppendLine($"  Description: {description}")
                            .AppendLine($"  URL Pattern: {urlRegex}")
                            .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        if (failOnTimeout)
                        {
                            throw new TestException(message);
                        }
                    } catch (Exception)
                    {
                        try
                        {
                            await page.GroupEnd();
                        } catch (Exception groupError) when (failOnTimeout)
                        {
                            TestLogs.Log.Info($"Could not close URL wait tracing group: {groupError.Message}");
                        }

                        if (failOnTimeout)
                        {
                            throw;
                        }
                    }
                });
        }

        /// <summary>
        /// Waits for a URL predicate using native millisecond timeout and navigation-state options.
        /// Errors, including timeout, propagate unchanged so callers can retry bounded wait slices.
        /// </summary>
        public async Task WaitForURL(
            string description,
            Func<string, bool> urlPredicate,
            PageWaitForURLOptions options)
        {
            await Helper.TimeAction(description, async () =>
            {
                await page.GroupStart(description);
                try
                {
                    await page.WaitForURLAsync(urlPredicate, options);
                } catch (Exception)
                {
                    try
                    {
                        await page.GroupEnd();
                    } catch (Exception groupError)
                    {
                        TestLogs.Log.Info($"Could not close URL wait tracing group: {groupError.Message}");
                    }

                    throw;
                }

                await page.GroupEnd();
            });
        }

        /// <summary>
        /// Waits for every element currently matched
        /// the specified selector state. Iterates by index so each element is checked individually.
        ///
        /// Pattern Demonstrated: Multi-element state wait
        ///   Takes a snapshot of the matched count via <c>CountAsync()</c>, then calls
        ///   <c>WaitForAsync</c> on each <c>Nth(i)</c> locator in sequence.
        ///   This is appropriate when a set of elements must all settle (e.g., all rows visible,
        ///   all spinners hidden) before the test can proceed.
        ///
        /// Important Behavior Notes:
        ///   - The count is snapshotted at call time. Elements added to the DOM after the count
        ///     is taken will not be included in the wait.
        ///   - Exceptions are swallowed — if any element times out, the loop continues.
        ///     This is intentional for loading indicators that may or may not exist.
        ///   - For a single element, prefer <see cref="WaitForLocatorState"/> instead.
        ///   - Called internally by <see cref="WaitForPageToLoad"/> for each loading indicator selector.
        ///
        /// Example Usage:
        ///   await page.WaitForAll("All rows visible", page.Locator("tr.data-row"), WaitForSelectorState.Visible);
        ///   await page.WaitForAll("Spinners gone", page.Locator(".spinner"), WaitForSelectorState.Hidden, timeoutInSeconds: 30);
        /// </summary>
        /// <param name="description">Label shown in the test log group for this wait step.</param>
        /// <param name="locator">The locator whose matched elements will each be waited on.</param>
        /// <param name="waitForSelectorState">The desired selector state to wait for on each element.</param>
        /// <param name="timeoutInSeconds">Maximum seconds to wait per element. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on timeout. Defaults to false (swallow and continue).</param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForAll(string description,
            ILocator locator,
            WaitForSelectorState waitForSelectorState,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false)
        {
            await Helper.TimeAction(
                $"WaitForAll — waiting for all elements matching '{description}' to reach state '{waitForSelectorState.Description()}' (timeout: {timeoutInSeconds}s)",
                async () =>
                {
                    try
                    {
                        await page.GroupStart(description);

                        var timeoutInMilliseconds = timeoutInSeconds.GetMillisecondsFromSeconds();
                        var count = await locator.CountAsync();

                        for (var i = 0; i < count; ++i)
                        {
                            await locator
                                .Nth(i)
                                .WaitForAsync(new LocatorWaitForOptions
                                {
                                    State = waitForSelectorState,
                                    Timeout = timeoutInMilliseconds
                                });
                        }

                        await page.GroupEnd();
                    } catch (TimeoutException ex)
                    {
                        await page.GroupEnd();
                        var message = new StringBuilder()
                            .AppendLine("Timed out waiting for all elements to reach state.")
                            .AppendLine("  Method     : WaitForAll")
                            .AppendLine($"  Description: {description}")
                            .AppendLine($"  State      : {waitForSelectorState.Description()}")
                            .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        if (failOnTimeout)
                        {
                            throw new TestException(message);
                        }
                    } catch (Exception)
                    {
                        await page.GroupEnd();
                    }
                });
        }

        /// <summary>
        /// Waits for the page to be fully ready by sequentially checking DOM readiness,
        /// jQuery AJAX activity, and Angular HTTP pending requests — only running each
        /// framework check when that framework is detected on the page.
        ///
        /// Pattern Demonstrated: Framework-aware composite page wait
        ///   This method is the most thorough single-call page readiness check.
        ///   It runs the following steps in order:
        ///     1. WaitForDomToLoad()      — confirms document.readyState === 'complete'
        ///     2. WaitForJQueryToLoad()   — skipped if jQuery is not present on the page
        ///     3. WaitForAngularToLoad()  — skipped if Angular is not present on the page
        ///
        ///   Framework detection uses IsJQueryUsedAsync() and IsAngularUsedAsync() so this
        ///   method is safe to call on any page regardless of which libraries it uses.
        ///   Exceptions are swallowed — if any step fails (e.g., jQuery is detected but
        ///   times out), the method continues rather than failing the test.
        ///
        /// When to Use vs WaitForLoadState(shouldWaitForPage: true):
        ///   Prefer WaitForLoadState(shouldWaitForPage: true) for most waits — it checks app
        ///   loading indicators (spinners, overlays) via WaitForPageToLoad() which is more
        ///   direct. Use WaitForCompletePageToLoad() when you specifically need DOM + framework
        ///   idle confirmation without relying on visible loading selectors.
        ///
        /// Example Usage:
        ///   await page.WaitForCompletePageToLoad();
        ///   await page.WaitForCompletePageToLoad(failOnTimeout: true);
        /// </summary>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on timeout (propagated from inner checks). Defaults to false (swallow and continue).</param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForCompletePageToLoad(bool failOnTimeout = false)
        {
            await Helper.TimeAction(
                "WaitForCompletePageToLoad — waiting for DOM readiness then jQuery and Angular idle checks (if present)",
                async () =>
                {
                    try
                    {
                        await page.GroupStart("Waiting For Complete Page To Load");
                        await page.WaitForDomToLoad(failOnTimeout);

                        if (await page.IsJQueryUsedAsync())
                        {
                            await page.WaitForJQueryToLoad(failOnTimeout);
                        }

                        if (await page.IsAngularUsedAsync())
                        {
                            await page.WaitForAngularToLoad(failOnTimeout);
                        }

                        await page.GroupEnd();
                    } catch (TestException)
                    {
                        // Inner check threw with failOnTimeout — close group and let it propagate
                        await page.GroupEnd();
                        throw;
                    } catch (Exception ex)
                    {
                        await page.GroupEnd();
                        var message = new StringBuilder()
                            .AppendLine("Failed waiting for complete page to load.")
                            .AppendLine("  Method     : WaitForCompletePageToLoad")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        if (failOnTimeout)
                        {
                            throw new TestException(message);
                        }
                    }
                });
        }

        /// <summary>
        /// Waits for the browser's document
        /// <c>document.readyState === 'complete'</c> in the page context.
        ///
        /// Pattern Demonstrated: JavaScript evaluation-based DOM readiness check
        ///   Playwright's <c>WaitForLoadStateAsync(Load)</c> also waits for <c>readyState === 'complete'</c>,
        ///   but this method uses a direct JS evaluation, which is useful when you need a
        ///   lightweight re-check after dynamic content changes without triggering a full
        ///   Playwright load-state transition.
        ///
        ///   Called internally by <see cref="WaitForCompletePageToLoad"/> as the first step
        ///   in the DOM → jQuery → Angular readiness chain.
        ///   Exceptions are swallowed — a timeout here does not fail the test.
        ///
        /// Example Usage:
        ///   await page.WaitForDomToLoad();
        /// </summary>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on failure. Defaults to false (swallow and continue).</param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForDomToLoad(bool failOnTimeout = false)
        {
            await Helper.TimeAction(
                "WaitForDomToLoad — evaluating document.readyState === 'complete' to confirm the DOM is fully parsed",
                async () =>
                {
                    try
                    {
                        await page.GroupStart("Waiting For Dom to Load");
                        await page.EvaluateAsync<int>("async () => { return document.readyState === 'complete' }");
                        await page.GroupEnd();
                    } catch (Exception ex)
                    {
                        await page.GroupEnd();
                        var message = new StringBuilder()
                            .AppendLine("Timed out waiting for DOM to load.")
                            .AppendLine("  Method     : WaitForDomToLoad")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        if (failOnTimeout)
                        {
                            throw new TestException(message);
                        }
                    }
                });
        }

        /// <summary>
        /// Waits for jQuery
        /// <c>jQuery.active === 0</c> in the page context.
        ///
        /// Pattern Demonstrated: jQuery AJAX idle check
        ///   <c>jQuery.active</c> is a counter maintained by jQuery that increments for each
        ///   in-flight AJAX request and decrements on completion. Evaluating it to 0 confirms
        ///   that no jQuery-managed network calls are pending at the moment of the check.
        ///
        ///   This is a point-in-time snapshot, not a continuous poll — if new requests start
        ///   after the evaluation returns 0, they will not be caught. For robust waiting,
        ///   this method is used as part of the chain in <see cref="WaitForCompletePageToLoad"/>.
        ///
        ///   Only called when jQuery is detected via IsJQueryUsedAsync(). Exceptions are swallowed.
        ///
        /// Example Usage:
        ///   await page.WaitForJQueryToLoad();
        /// </summary>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on failure. Defaults to false (swallow and continue).</param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForJQueryToLoad(bool failOnTimeout = false)
        {
            await Helper.TimeAction(
                "WaitForJQueryToLoad — evaluating jQuery.active === 0 to confirm no in-flight AJAX requests",
                async () =>
                {
                    try
                    {
                        await page.GroupStart("Waiting For JQuery");
                        await page.EvaluateAsync("jQuery.active === 0");
                        await page.GroupEnd();
                    } catch (Exception ex)
                    {
                        await page.GroupEnd();
                        var message = new StringBuilder()
                            .AppendLine("Timed out waiting for jQuery to idle.")
                            .AppendLine("  Method     : WaitForJQueryToLoad")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        if (failOnTimeout)
                        {
                            throw new TestException(message);
                        }
                    }
                });
        }

        /// <summary>
        /// Waits for AngularJS
        /// the <c>$http.pendingRequests</c> array length via the page's Angular injector.
        ///
        /// Pattern Demonstrated: AngularJS HTTP idle check
        ///   The JS expression checks three conditions in sequence:
        ///     1. window.angular !== undefined    — Angular is loaded on the page
        ///     2. angular.element(document.body).injector() !== undefined — the injector is ready
        ///     3. injector.get('$http').pendingRequests.length === 0       — no HTTP calls in flight
        ///
        ///   All three must be true for the evaluation to return truthy. If Angular is not fully
        ///   bootstrapped yet, the check safely returns false without throwing.
        ///
        ///   Note: This targets AngularJS (1.x) specifically via <c>angular.element</c> and
        ///   <c>$http</c>. Angular 2+ apps do not expose this API; for those, rely on
        ///   <see cref="WaitForPageToLoad"/> with app-specific loading indicators instead.
        ///
        ///   Only called when Angular is detected via IsAngularUsedAsync(). Exceptions are swallowed.
        ///
        /// Example Usage:
        ///   await page.WaitForAngularToLoad();
        /// </summary>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> on failure. Defaults to false (swallow and continue).</param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForAngularToLoad(bool failOnTimeout = false)
        {
            await Helper.TimeAction(
                "WaitForAngularToLoad — evaluating AngularJS $http.pendingRequests.length === 0 to confirm no in-flight HTTP calls",
                async () =>
                {
                    try
                    {
                        await page.GroupStart("Waiting For Angular");
                        await page.EvaluateAsync<int>(@"async () => {
                          return (window.angular !== undefined) 
                           && (angular.element(document.body).injector() !== undefined) 
                           && (angular.element(document.body).injector().get('$http').pendingRequests.length === 0)
                         }");
                        await page.GroupEnd();
                    } catch (Exception ex)
                    {
                        await page.GroupEnd();
                        var message = new StringBuilder()
                            .AppendLine("Timed out waiting for Angular to idle.")
                            .AppendLine("  Method     : WaitForAngularToLoad")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();
                        if (failOnTimeout)
                        {
                            throw new TestException(message);
                        }
                    }
                });
        }

        /// <summary>
        /// Waits for the page to reach a specific load state
        /// for all common loading indicators (spinners, bars, overlays) to disappear.
        /// 
        /// Pattern Demonstrated: Configurable wait with grouped logging
        ///   - description is required and appears in test logs for traceability
        ///   - shouldWaitForPage = false: uses Playwright's built-in WaitForLoadStateAsync only
        ///   - shouldWaitForPage = true: additionally waits for all app loading indicators to hide
        ///   - GroupStart/GroupEnd wraps the wait in a named log group for readability
        /// 
        /// Hard Fail vs Soft Fail (failOnTimeout):
        ///   true  → throws TestException on timeout with full context (description,
        ///            load state, timeout, current URL). Use when the wait is required
        ///            for the test to continue meaningfully.
        ///   false (default) → swallows the timeout and continues. Use when the wait is
        ///            best-effort (e.g. cleanup steps, optional loading bars).
        /// 
        /// When to Use:
        ///   - After navigation: await page.WaitForLoadState("After navigate", shouldWaitForPage: true)
        ///   - After form submit: await page.WaitForLoadState("After save")
        ///   - Soft fail: await page.WaitForLoadState("Best-effort wait", failOnTimeout: false)
        /// 
        /// Example Usage:
        ///   await page.WaitForLoadState("Loading home page");
        ///   await page.WaitForLoadState("After delete", shouldWaitForPage: true, timeoutInSeconds: 30);
        ///   await page.WaitForLoadState("Optional spinner", failOnTimeout: false);
        ///   await page.WaitForLoadState(); // uses auto-generated description: "WaitForLoadState | LoadState: DOMContentLoaded | Timeout: 60s"
        /// </summary>
        /// <param name="description">
        /// Label shown in test logs. If null or empty, a default description is generated
        /// from the load state, selector state, and timeout values.
        /// </param>
        /// <param name="loadState">Playwright load state to wait for. Defaults to DOMContentLoaded.</param>
        /// <param name="shouldWaitForPage">If true, also waits for all app loading indicators to disappear.</param>
        /// <param name="timeoutInSeconds">Maximum seconds to wait before timeout. Defaults to 60.</param>
        /// <param name="failOnTimeout">
        /// If true, throws <see cref="TestException"/> on timeout with full context.
        /// If false (default), swallows the timeout and continues — use for best-effort or cleanup waits.
        /// </param>
        /// <param name="waitForNewPageLoad">
        /// If true, anchors the wait to an async SPA navigation by first tolerating the framework-configured
        /// preloader (<see cref="PlaywrightSettings.PRELOADER_SELECTOR"/>) appearing, then waiting for it to
        /// clear, before running the normal load-state/page-ready checks. This prevents the "ready"/"hidden"
        /// checks from passing instantly against the stale previous page during an asynchronous route change.
        /// Preloader appearance is tolerant — navigations that never show it do not cause a timeout. Defaults to false.
        /// </param>
        /// <exception cref="TestException">
        /// Thrown on timeout when failOnTimeout is true — includes description, load state,
        /// timeout value, and current URL so the failure is immediately actionable.
        /// </exception>
        public async Task WaitForLoadState(
            string description = "",
            LoadState loadState = LoadState.DOMContentLoaded,
            bool shouldWaitForPage = false,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false,
            bool waitForNewPageLoad = false)
        {
            if (string.IsNullOrEmpty(description))
            {
                // Auto-generate a description from the parameter values so the log group
                // is always identifiable even when the caller omits a label
                description = shouldWaitForPage
                    ? $"WaitForPageToLoad | Timeout: {timeoutInSeconds}s"
                    : $"WaitForLoadState | LoadState: {loadState} | Timeout: {timeoutInSeconds}s";
            }

            var why = shouldWaitForPage
                ? $"WaitForLoadState — waiting for all app loading indicators (timeout: {timeoutInSeconds}s)"
                : $"WaitForLoadState — waiting for Playwright load state '{loadState}' (timeout: {timeoutInSeconds}s)";

            await Helper.TimeAction(
                why,
                async () =>
                {
                    try
                    {
                        await page.GroupStart(description);

                        var timeoutInMs = timeoutInSeconds.GetMillisecondsFromSeconds();

                        // When a navigation is expected, anchor the wait to the actual load cycle:
                        // tolerate the preloader appearing (some navigations skip it) then wait for it
                        // to clear. This prevents "ready"/"hidden" checks from passing instantly against
                        // the stale previous page during an async SPA route change.
                        if (waitForNewPageLoad)
                        {
                            await page.WaitForPreloaderCycle(timeoutInSeconds: timeoutInSeconds, failOnTimeout: failOnTimeout);
                        }

                        if (!shouldWaitForPage)
                        {
                            await page.WaitForLoadStateAsync(loadState, new PageWaitForLoadStateOptions { Timeout = timeoutInMs });
                        } else
                        {
                            await page.WaitForPageToLoad(timeoutInSeconds, failOnTimeout);
                        }

                        await page.GroupEnd();
                    } catch (TimeoutException ex)
                    {
                        // Close the log group before handling so logs remain well-formed
                        await page.GroupEnd();

                        var message = new StringBuilder()
                            .AppendLine("Timed out waiting for load state.")
                            .AppendLine("  Method     : WaitForLoadState")
                            .AppendLine($"  Description: {description}")
                            .AppendLine($"  Load State : {loadState}")
                            .AppendLine($"  Timeout    : {timeoutInSeconds}s")
                            .AppendLine($"  Current URL: {page.Url}")
                            .Append($"  Original   : {ex.Message}")
                            .ToString();

                        if (failOnTimeout)
                        {
                            throw new TestException(message);
                        }
                    } catch (TestException)
                    {
                        // Inner WaitForPageToLoad threw with failOnTimeout — close group and propagate
                        await page.GroupEnd();
                        throw;
                    } catch (Exception)
                    {
                        try
                        {
                            await page.GroupEnd();
                        } catch (Exception groupError) when (failOnTimeout)
                        {
                            TestLogs.Log.Info($"Could not close load-state tracing group: {groupError.Message}");
                        }

                        if (failOnTimeout)
                        {
                            throw;
                        }
                    }
                });
        }

        /// <summary>
        /// Waits for the application's full-page navigation preloader to run its complete
        /// appear → disappear cycle, anchoring load waits to an asynchronous SPA route change.
        ///
        /// WHY THIS EXISTS
        /// ---------------
        /// SPA navigation is asynchronous: when a route change is triggered, the new preloader
        /// (framework-configured via <see cref="PlaywrightSettings.PRELOADER_SELECTOR"/>) has not
        /// appeared yet, and DOM/framework readiness still reflects the stale previous page. A plain
        /// "wait until hidden / wait until ready" therefore passes instantly, before the real load
        /// cycle begins. This method first waits (tolerantly) for the preloader to <b>appear</b>, then
        /// waits for it to become <b>hidden</b>, so subsequent readiness checks observe the new page.
        ///
        /// TOLERANT APPEARANCE
        /// -------------------
        /// Some navigations never render the preloader (cached routes, no-op transitions). The
        /// appearance wait is therefore best-effort: if the preloader does not show within
        /// <see cref="PlaywrightSettings.PRELOADER_APPEARANCE_TIMEOUT_SECONDS"/>, the exception is
        /// swallowed and the method proceeds to the "hidden" wait — so it never introduces a false timeout.
        ///
        /// The preloader selector is owned by the framework (<see cref="PlaywrightSettings.PRELOADER_SELECTOR"/>)
        /// and overridable from test context properties (e.g. .runsettings) — page objects never hardcode it.
        ///
        /// Example Usage:
        ///   await page.WaitForPreloaderCycle();
        ///   await page.WaitForLoadState("After nav", shouldWaitForPage: true, waitForNewPageLoad: true);
        /// </summary>
        /// <param name="appearanceTimeoutInSeconds">
        /// Maximum seconds to tolerate the preloader appearing. If null, uses
        /// <see cref="PlaywrightSettings.PRELOADER_APPEARANCE_TIMEOUT_SECONDS"/>.
        /// </param>
        /// <param name="timeoutInSeconds">Maximum seconds to wait for the preloader to become hidden. Defaults to 60.</param>
        /// <param name="failOnTimeout">
        /// If true, throws <see cref="TestException"/> if the preloader never becomes hidden.
        /// The appearance wait is always tolerant regardless of this flag. Defaults to false.
        /// </param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForPreloaderCycle(
            int? appearanceTimeoutInSeconds = null,
            int timeoutInSeconds = 60,
            bool failOnTimeout = false)
        {
            // Bound the tolerant appearance wait by the caller timeout so the documented
            // timeout remains a true maximum even when the preloader never appears.
            var appearanceTimeout = Math.Min(
                appearanceTimeoutInSeconds ?? PlaywrightSettings.PRELOADER_APPEARANCE_TIMEOUT_SECONDS,
                timeoutInSeconds);
            var preloader = page.Locator(PlaywrightSettings.PRELOADER_SELECTOR);

            await Helper.TimeAction(
                $"WaitForPreloaderCycle — anchoring to navigation via preloader '{PlaywrightSettings.PRELOADER_SELECTOR}' (appear tolerant: {appearanceTimeout}s, hidden timeout: {timeoutInSeconds}s)",
                async () =>
                {
                    await page.GroupStart($"Waiting For Preloader Cycle: {PlaywrightSettings.PRELOADER_SELECTOR}");
                    try
                    {
                        // Step 1 — tolerant appearance wait: never fails the test if the preloader is skipped.
                        await page.WaitForLocatorState(preloader.First, WaitForSelectorState.Visible, appearanceTimeout, failOnTimeout: false);

                        // Step 2 — wait for the preloader to clear, marking the end of the load cycle.
                        await page.WaitForLocatorState(preloader.First, WaitForSelectorState.Hidden, timeoutInSeconds, failOnTimeout);
                    } finally
                    {
                        // Always close the group so a failOnTimeout throw from the hidden wait
                        // does not leave subsequent grouped test output unbalanced.
                        await page.GroupEnd();
                    }
                });
        }

        /// <summary>
        /// Waits for all known app-level loading indicators to reach the specified selector state.
        /// Called internally by WaitForLoadState(string, LoadState, bool, WaitForSelectorState, int, bool)
        /// when <c>shouldWaitForPage: true</c> is passed.
        ///
        /// Pattern Demonstrated: Comprehensive loading indicator coverage
        ///   Different parts of the application use different patterns to signal that content
        ///   is loading. This method waits for ALL of the following selectors so the test
        ///   does not proceed until every known indicator has settled:
        ///
        ///     Selector                              Description
        ///     ─────────────────────────────────     ─────────────────────────────────────────
        ///     //div[@id='loading-bar-spinner']      AngularJS loading bar spinner icon
        ///     //div[@id='loading-bar']              AngularJS progress bar at top of page
        ///     .is-loading                           CSS class applied to loading containers
        ///     .loading-message                      Text overlay shown during data fetch
        ///     //span[@class='loading-spinner']      Inline spinner elements
        ///     //hpc-loading-state                   Custom HPC loading state web component
        ///     //*[@placeholder='Loading...']        Inputs whose placeholder signals loading
        ///     GetByText("Loading...")               Visible "Loading..." text nodes
        ///     //span[@class='ag-overlay-loading-center']  ag-Grid loading overlay
        ///     id=loading-bar                        ID-based loading bar (alternate selector)
        ///
        ///   Each indicator is passed to <see cref="WaitForAll"/> which iterates every matched
        ///   element individually. Exceptions per indicator are swallowed so a missing selector
        ///   does not abort the remaining checks.
        ///
        /// When to Use Directly vs. via WaitForLoadState:
        ///   Prefer calling <c>await page.WaitForLoadState("...", shouldWaitForPage: true)</c>
        ///   in test code — it provides description logging and timeout handling on top of this method.
        ///   Call this directly only if you need the loading-indicator checks without the
        ///   surrounding load-state wait.
        ///
        /// Example Usage:
        ///   await page.WaitForPageToLoad(WaitForSelectorState.Hidden);
        ///   await page.WaitForPageToLoad(WaitForSelectorState.Hidden, timeoutInSeconds: 30);
        /// </summary>
        /// <param name="timeoutInSeconds">Maximum seconds to wait per indicator. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> when any indicator times out. Defaults to false (swallow and continue).</param>
        public async Task WaitForPageToLoad(
            int timeoutInSeconds = 60,
            bool failOnTimeout = false)
        {
            var waitForSelectorState = WaitForSelectorState.Hidden;
            await Helper.TimeAction(
                $"WaitForPageToLoad — waiting for all app loading indicators (spinners, bars, overlays) to reach '{waitForSelectorState}' state (timeout: {timeoutInSeconds}s)",
                async () =>
                {
                    try
                    {
                        await page.GroupStart("Waiting For Page To Load");

                        var timeoutInMs = timeoutInSeconds.GetMillisecondsFromSeconds();
                        await page.WaitForAll("Loading Bar Spinner", page.Locator("//div[@id = 'loading-bar-spinner']"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Loading Bar", page.Locator("//div[@id = 'loading-bar']"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Is Loading", page.Locator(".is-loading"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Loading Message", page.Locator(".loading-message"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Loading Spinner", page.Locator("//span[@class = 'loading-spinner']"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Loading State", page.Locator("//hpc-loading-state"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Loading...", page.Locator("//*[@placeholder = 'Loading...']"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Loading...", page.GetByText("Loading..."), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Loading Center Overlay", page.Locator("//span[@class = 'ag-overlay-loading-center']"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Loading Bar", page.Locator("id=loading-bar"), waitForSelectorState, timeoutInMs, failOnTimeout);
                        await page.WaitForAll("Signing you in...", page.GetByText("Signing you in..."), waitForSelectorState, timeoutInMs, failOnTimeout);

                        await page.GroupEnd();
                    } catch (TestException)
                    {
                        // WaitForAll threw with failOnTimeout — close group and propagate
                        await page.GroupEnd();
                        throw;
                    } catch (Exception)
                    {
                        await page.GroupEnd();
                    }
                });
        }

        /// <summary>
        /// Waits for the "Logging in..." heading to become hidden, confirming that the OAuth
        /// authentication redirect has completed and the application is ready to use.
        ///
        /// Pattern Demonstrated: Auth redirect completion guard
        ///   After navigating to a post-auth callback URL, the app briefly renders a
        ///   "Logging in..." heading while it processes and validates the OAuth token.
        ///   Tests that proceed before this heading disappears may interact with elements
        ///   that are not yet rendered or with a session that is not yet established.
        ///
        ///   This method wraps <see cref="WaitForLocatorState"/> targeting the first
        ///   <c>role=heading</c> element with name "Logging in..." and waits for it to
        ///   reach the <c>Hidden</c> state. Exceptions are swallowed so if the heading
        ///   never appears (e.g., auth was already cached), the test continues normally.
        ///
        /// Recommended Auth Navigation Pattern:
        ///   await page.GotoAsync(postAuthUrl);
        ///   await page.WaitForLoggingInToBeHidden();       // ← wait for OAuth handshake
        ///   await page.WaitForLoadState("Page ready", shouldWaitForPage: true);
        ///
        /// Example Usage:
        ///   await page.WaitForLoggingInToBeHidden();
        ///   await page.WaitForLoggingInToBeHidden(timeoutInSeconds: 90); // longer for slow SSO
        /// </summary>
        /// <param name="timeoutInSeconds">Maximum seconds to wait for auth to complete. Defaults to 60.</param>
        /// <param name="failOnTimeout">If true, throws <see cref="TestException"/> if the heading never disappears. Defaults to false (swallow and continue).</param>
        /// <returns>A task representing the asynchronous wait operation.</returns>
        public async Task WaitForLoggingInToBeHidden(
            int timeoutInSeconds = 60,
            bool failOnTimeout = false)
        {
            await Helper.TimeAction(
                $"WaitForLoggingInToBeHidden — waiting for the OAuth 'Logging in...' heading to disappear, confirming the auth redirect has completed (timeout: {timeoutInSeconds}s)",
                async () =>
                {
                    await page.WaitForLocatorState(page.GetByRole(AriaRole.Heading, new() { NameString = "Logging in..." }).First, WaitForSelectorState.Hidden, timeoutInSeconds, failOnTimeout);
                });
        }
    }
}