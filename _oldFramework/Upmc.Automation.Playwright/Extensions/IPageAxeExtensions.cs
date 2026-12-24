#nullable enable
using System.Diagnostics;
using Upmc.Automation.Domain.Axe;

namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Provides Playwright <see cref="IPage"/> extension methods for running axe-core
/// accessibility checks without relying on third-party .NET wrappers, and for
/// exercising the browser's actual Tab or Shift+Tab focus traversal.
/// </summary>
/// <remarks>
/// <para>
/// Tab-order accessibility cannot be completely determined by automation alone.
/// Automation can observe objective browser behavior, such as where focus moves after
/// Tab or Shift+Tab, whether focus becomes stuck, whether an unexpected element receives
/// focus, or whether an application-defined dialog focus cycle behaves as expected.
/// It cannot, without application context, determine whether that sequence preserves the
/// meaning and operability of the user workflow.
/// </para>
/// <para>
/// WCAG 2.4.3 Focus Order requires sequential focus navigation to preserve meaning and
/// operability. There is not necessarily one universal valid sequence. Application state,
/// dynamically revealed controls, dialogs, menus, and other interactions can legitimately
/// change the sequence that is meaningful to the user. A generic algorithm therefore should
/// not infer correctness from DOM order, screen position, X/Y coordinates, or the presence
/// of tabindex alone.
/// </para>
/// <para>
/// The tab-order methods deliberately separate those responsibilities: the consuming
/// application defines the expected focus sequence through <see cref="FocusTarget"/>
/// instances, and these methods verify that the browser actually follows that declared
/// sequence. In other words, the library automates focus traversal while the consuming
/// application defines focus correctness. A passing result does not independently prove
/// that the declared expectation satisfies WCAG 2.4.3; the application team or
/// accessibility reviewer remains responsible for declaring a meaningful sequence.
/// </para>
/// <para>
/// Use <c>RunAxe</c> for programmatically detectable rules and <c>TestTabOrder</c> for
/// application-specific keyboard behavior. Manual accessibility review may still be
/// necessary where judging whether a focus sequence is meaningful requires human judgment.
/// </para>
/// </remarks>
public static class IPageAxeExtensions
{
    private const string InitialFocusDescription = "<initial-focus>";

    private const string NoActiveElementDescription = "<none>";

    private const string UnavailableElementDescription = "<unavailable>";

    private const string FocusedElementSelector = ":focus";

    private const int MaximumDescribedTextLength = 80;

    private static readonly string[] DescribedAttributeNames = ["id", "name", "aria-label", "role"];

    private static readonly JsonSerializerOptions AxeJsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    extension(IPage page)
    {
        /// <summary>
        /// Ensures axe-core is available in the current page and executes
        /// <c>axe.run(document)</c>.
        /// </summary>
        /// <returns>
        /// A deserialized <see cref="AxeResults"/> payload containing violations,
        /// incomplete checks, passes, and inapplicable checks.
        /// </returns>
        public async Task<AxeResults> RunAxe()
        {
            await page.EnsureAxeCoreLoaded();
            var currentPageUrl = page.Url;

            var rawJson = await page.EvaluateAsync<string>(AxeScripts.RunAndSerialize);

            if (string.IsNullOrWhiteSpace(rawJson))
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine("axe.run returned an empty JSON payload.");
                messageBuilder.AppendLine($"Page URL: {currentPageUrl}");
                messageBuilder.AppendLine("This usually means axe-core did not execute or returned an unexpected value.");
                messageBuilder.AppendLine("Debugging steps:");
                messageBuilder.AppendLine("1. Verify the page is fully loaded before calling RunAxe.");
                messageBuilder.AppendLine("2. Confirm AXE_SCRIPT_URL points to a reachable axe.min.js file.");
                messageBuilder.AppendLine("3. Open browser devtools and check for JavaScript errors on the page.");
                messageBuilder.AppendLine("4. Re-run with network logging enabled to verify script fetch success.");
                throw new TestException(messageBuilder.ToString());
            }

            AxeResults axeResults;
            try
            {
                axeResults = JsonSerializer.Deserialize<AxeResults>(rawJson, AxeJsonSerializerOptions) ?? new AxeResults();
            } catch (JsonException e)
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine("Failed to deserialize axe.run JSON payload into AxeResults.");
                messageBuilder.AppendLine($"Page URL: {currentPageUrl}");
                messageBuilder.AppendLine("This usually indicates the JSON shape differs from the expected AxeResults model.");
                messageBuilder.AppendLine("Debugging steps:");
                messageBuilder.AppendLine("1. Log and inspect the rawJson payload returned by axe.run.");
                messageBuilder.AppendLine("2. Validate that model properties map to the JSON fields.");
                messageBuilder.AppendLine("3. Check whether a new axe-core version changed response structure.");
                messageBuilder.AppendLine("4. Confirm PropertyNameCaseInsensitive mapping is still appropriate.");
                messageBuilder.AppendLine("Raw Json: ");
                messageBuilder.AppendLine(rawJson);
                throw new TestException(messageBuilder.ToString(), e);
            }

            if (axeResults.Violations.Count == 0 &&
                axeResults.Incomplete.Count == 0 &&
                axeResults.Passes.Count == 0 &&
                axeResults.Inapplicable.Count == 0)
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine("axe.run returned no results. Violations, Incomplete, Passes, and Inapplicable are all empty.");
                messageBuilder.AppendLine($"Page URL: {currentPageUrl}");
                messageBuilder.AppendLine("This usually means axe-core execution did not run correctly on the current page context.");
                messageBuilder.AppendLine("Debugging steps:");
                messageBuilder.AppendLine("1. Ensure page navigation completed and dynamic content has finished rendering.");
                messageBuilder.AppendLine("2. Confirm axe-core is loaded in the same frame/context being scanned.");
                messageBuilder.AppendLine("3. Verify no script errors are interrupting axe.run execution.");
                messageBuilder.AppendLine("4. Try running axe.run(document) manually in the browser console for this page.");
                throw new TestException(messageBuilder.ToString());
            }

            return axeResults;
        }

        private async Task EnsureAxeCoreLoaded()
        {
            var isLoaded = await page.EvaluateAsync<bool>(AxeScripts.IsLoaded);
            if (isLoaded)
            {
                return;
            }

            try
            {
                await page.AddScriptTagAsync(new PageAddScriptTagOptions
                {
                    Url = DomainSettings.AXE_SCRIPT_URL
                });
            } catch (Exception e)
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine($"Unable to load axe-core from '{DomainSettings.AXE_SCRIPT_URL}'.");
                messageBuilder.AppendLine($"Page URL: {page.Url}");
                messageBuilder.AppendLine("This usually means the script URL is invalid, blocked, or unreachable from the test runtime.");
                messageBuilder.AppendLine("Debugging steps:");
                messageBuilder.AppendLine("1. Verify AXE_SCRIPT_URL is a valid absolute http/https URL.");
                messageBuilder.AppendLine("2. Open the URL in a browser from the test environment to confirm access.");
                messageBuilder.AppendLine("3. Check proxy/firewall settings and TLS/certificate trust.");
                messageBuilder.AppendLine("4. Confirm the endpoint returns JavaScript content without redirects/errors.");
                throw new TestException(messageBuilder.ToString(), e);
            }

            isLoaded = await page.EvaluateAsync<bool>(AxeScripts.IsLoaded);
            if (!isLoaded)
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine($"Unable to load axe-core for accessibility validation from '{DomainSettings.AXE_SCRIPT_URL}'.");
                messageBuilder.AppendLine($"Page URL: {page.Url}");
                messageBuilder.AppendLine("The script tag injection completed, but window.axe is still undefined.");
                messageBuilder.AppendLine("Debugging steps:");
                messageBuilder.AppendLine("1. Confirm the URL serves a compatible axe.min.js file.");
                messageBuilder.AppendLine("2. Check browser console for CSP errors blocking script execution.");
                messageBuilder.AppendLine("3. Verify the page is not navigating/reloading immediately after script injection.");
                messageBuilder.AppendLine("4. Re-run with tracing/screenshots to inspect timing and page state.");
                throw new TestException(messageBuilder.ToString());
            }
        }

        /// <summary>
        /// Exercises keyboard focus traversal in the configured direction and compares the
        /// observed focus sequence with the supplied application-defined sequence.
        ///
        /// Example Usage:
        ///   var result = await page.TestTabOrder(
        ///   [
        ///       new FocusTarget { Name = "First Name", Locator = p => p.GetByLabel("First Name") },
        ///       new FocusTarget { Name = "Last Name", Locator = p => p.GetByLabel("Last Name") },
        ///       new FocusTarget { Name = "Save", Locator = p => p.GetByRole(AriaRole.Button, new() { Name = "Save" }) }
        ///   ]);
        /// </summary>
        /// <param name="focusTargets">Expected focus sequence declared by the application.</param>
        /// <param name="options">Optional traversal and diagnostics options.</param>
        /// <returns>The observed traversal result.</returns>
        public async Task<TabOrderResult> TestTabOrder(
            IReadOnlyCollection<FocusTarget> focusTargets,
            TabOrderOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(focusTargets);

            var tabOrderOptions = options ?? new TabOrderOptions();
            tabOrderOptions.Validate(nameof(options));

            var includedTargets = new List<FocusTarget>();

            foreach (var target in focusTargets)
            {
                if (await target.IsIncluded(page))
                {
                    includedTargets.Add(target);
                }
            }

            if (includedTargets.Count < 2)
            {
                throw new ArgumentException(
                    "At least two included focus targets are required.",
                    nameof(focusTargets));
            }

            if (tabOrderOptions.Direction == FocusNavigationDirection.Reverse)
            {
                includedTargets.Reverse();
            }

            var result = new TabOrderResult();
            var firstTarget = includedTargets[0];
            var firstLocator = await page.FindUsableFocusLocator(firstTarget, tabOrderOptions);

            if (tabOrderOptions.InitializeFocus)
            {
                await page.InitializeFocus(firstTarget, firstLocator, tabOrderOptions);
            }

            var initialDescription = await page.DescribeActiveElement();

            if (!await page.IsActiveElement(firstLocator))
            {
                result.Add(new FocusTransition(
                    Step: 1,
                    ExpectedTarget: firstTarget.Name,
                    PreviousElement: InitialFocusDescription,
                    ActualElement: initialDescription,
                    Passed: false,
                    FailureReason:
                        $"Expected initial focus on '{firstTarget.Name}', " +
                        $"but focus was on '{initialDescription}'."));

                return result;
            }

            var initialValidationError = await page.ValidateFocusTarget(firstTarget, firstLocator);

            if (initialValidationError is not null)
            {
                result.Add(new FocusTransition(
                    Step: 1,
                    ExpectedTarget: firstTarget.Name,
                    PreviousElement: InitialFocusDescription,
                    ActualElement: initialDescription,
                    Passed: false,
                    FailureReason: initialValidationError));

                return result;
            }

            result.Add(new FocusTransition(
                Step: 1,
                ExpectedTarget: firstTarget.Name,
                PreviousElement: InitialFocusDescription,
                ActualElement: initialDescription,
                Passed: true));

            for (var index = 1; index < includedTargets.Count; index++)
            {
                var transition = await page.NavigateToExpectedTarget(
                    index + 1,
                    includedTargets[index],
                    tabOrderOptions);

                result.Add(transition);

                if (!transition.Passed)
                {
                    break;
                }
            }

            return result;
        }

        /// <summary>
        /// Verifies one focus-cycle boundary, such as wrapping from the final control in a modal
        /// dialog to its first control, or from the first control to the final control with Shift+Tab.
        ///
        /// Example Usage:
        ///   var transition = await page.TestFocusWrap(closeButtonTarget, dialogTitleTarget);
        /// </summary>
        /// <param name="fromTarget">Target that receives focus before the keyboard action.</param>
        /// <param name="expectedTarget">Target expected to receive focus after the keyboard action.</param>
        /// <param name="options">Optional traversal and diagnostics options.</param>
        /// <returns>The observed focus transition.</returns>
        public async Task<FocusTransition> TestFocusWrap(
            FocusTarget fromTarget,
            FocusTarget expectedTarget,
            TabOrderOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(fromTarget);
            ArgumentNullException.ThrowIfNull(expectedTarget);

            var tabOrderOptions = options ?? new TabOrderOptions();
            tabOrderOptions.Validate(nameof(options));

            var fromLocator = await page.FindUsableFocusLocator(fromTarget, tabOrderOptions);

            if (tabOrderOptions.InitializeFocus)
            {
                await page.InitializeFocus(fromTarget, fromLocator, tabOrderOptions);
            }

            var previousDescription = await page.DescribeActiveElement();

            if (!await page.IsActiveElement(fromLocator))
            {
                return new FocusTransition(
                    Step: 1,
                    ExpectedTarget: expectedTarget.Name,
                    PreviousElement: previousDescription,
                    ActualElement: previousDescription,
                    Passed: false,
                    FailureReason:
                        $"Expected focus to start on '{fromTarget.Name}', " +
                        $"but focus was on '{previousDescription}'.");
            }

            var previousElement = await page.GetActiveElementHandle();

            try
            {
                await page.PressFocusNavigationKey(tabOrderOptions);

                if (tabOrderOptions.AfterNavigation is not null)
                {
                    await tabOrderOptions.AfterNavigation(page);
                }

                if (!await page.WaitForFocusChange(previousElement, tabOrderOptions))
                {
                    return new FocusTransition(
                        Step: 1,
                        ExpectedTarget: expectedTarget.Name,
                        PreviousElement: previousDescription,
                        ActualElement: previousDescription,
                        Passed: false,
                        FailureReason:
                            $"Focus did not move from '{previousDescription}' after " +
                            $"{tabOrderOptions.Direction} keyboard navigation.");
                }
            } catch (PlaywrightException e)
            {
                return new FocusTransition(
                    Step: 1,
                    ExpectedTarget: expectedTarget.Name,
                    PreviousElement: previousDescription,
                    ActualElement: UnavailableElementDescription,
                    Passed: false,
                    FailureReason:
                        $"Unable to observe focus movement from '{previousDescription}'. The page " +
                        $"context was likely replaced by a navigation during " +
                        $"{tabOrderOptions.Direction} keyboard navigation. Original: {e.Message}");
            } finally
            {
                await previousElement.DisposeQuietly();
            }

            var actualDescription = await page.DescribeActiveElement();
            var expectedLocator = await page.FindUsableFocusLocator(expectedTarget, tabOrderOptions);

            if (!await page.IsActiveElement(expectedLocator))
            {
                return new FocusTransition(
                    Step: 1,
                    ExpectedTarget: expectedTarget.Name,
                    PreviousElement: previousDescription,
                    ActualElement: actualDescription,
                    Passed: false,
                    FailureReason:
                        $"Expected focus to wrap to '{expectedTarget.Name}', " +
                        $"but focus moved to '{actualDescription}'.");
            }

            var validationError = await page.ValidateFocusTarget(expectedTarget, expectedLocator);

            if (validationError is not null)
            {
                return new FocusTransition(
                    Step: 1,
                    ExpectedTarget: expectedTarget.Name,
                    PreviousElement: previousDescription,
                    ActualElement: actualDescription,
                    Passed: false,
                    FailureReason: validationError);
            }

            return new FocusTransition(
                Step: 1,
                ExpectedTarget: expectedTarget.Name,
                PreviousElement: previousDescription,
                ActualElement: actualDescription,
                Passed: true);
        }

        /// <summary>
        /// Returns a diagnostic description of the currently focused element.
        /// </summary>
        /// <returns>A tag-and-attribute summary of the focused element.</returns>
        public async Task<string> DescribeActiveElement()
        {
            var focused = page.Locator(FocusedElementSelector).First;

            if (await focused.CountAsync() == 0)
            {
                return NoActiveElementDescription;
            }

            var attributes = new List<string>();

            foreach (var attributeName in DescribedAttributeNames)
            {
                var value = await focused.GetAttributeAsync(attributeName);

                if (!string.IsNullOrWhiteSpace(value))
                {
                    attributes.Add($"{attributeName}=\"{value}\"");
                }
            }

            var text = (await focused.InnerTextAsync()).Trim();

            if (!string.IsNullOrWhiteSpace(text))
            {
                var shortenedText = text.Length > MaximumDescribedTextLength
                    ? $"{text[..MaximumDescribedTextLength]}..."
                    : text;

                attributes.Add($"text=\"{shortenedText}\"");
            }

            var tagName = (await focused.EvaluateAsync<string>("element => element.tagName")).ToLowerInvariant();

            return attributes.Count == 0
                ? $"<{tagName}>"
                : $"<{tagName} {string.Join(' ', attributes)}>";
        }

        /// <summary>
        /// Determines whether the element resolved by the supplied locator currently has focus.
        /// </summary>
        /// <param name="locator">Locator resolving the element to compare with <c>document.activeElement</c>.</param>
        /// <returns>True when the located element is the focused element.</returns>
        public async Task<bool> IsActiveElement(ILocator locator) =>
            await locator.EvaluateAsync<bool>("element => element === document.activeElement");

        private async Task<FocusTransition> NavigateToExpectedTarget(
            int step,
            FocusTarget expectedTarget,
            TabOrderOptions options)
        {
            var previousDescription = await page.DescribeActiveElement();
            var unexpectedElements = new List<string>();
            var unexpectedCount = 0;

            while (true)
            {
                var previousElement = await page.GetActiveElementHandle();

                try
                {
                    await page.PressFocusNavigationKey(options);

                    if (options.AfterNavigation is not null)
                    {
                        await options.AfterNavigation(page);
                    }

                    if (!await page.WaitForFocusChange(previousElement, options))
                    {
                        return new FocusTransition(
                            Step: step,
                            ExpectedTarget: expectedTarget.Name,
                            PreviousElement: previousDescription,
                            ActualElement: await page.DescribeActiveElement(),
                            Passed: false,
                            FailureReason:
                                $"Focus did not move from '{previousDescription}' after " +
                                $"{options.Direction} keyboard navigation.",
                            UnexpectedElements: unexpectedElements);
                    }
                } catch (PlaywrightException e)
                {
                    return new FocusTransition(
                        Step: step,
                        ExpectedTarget: expectedTarget.Name,
                        PreviousElement: previousDescription,
                        ActualElement: UnavailableElementDescription,
                        Passed: false,
                        FailureReason:
                            $"Unable to observe focus movement from '{previousDescription}' while " +
                            $"looking for '{expectedTarget.Name}'. The page context was likely replaced " +
                            $"by a navigation during {options.Direction} keyboard navigation. " +
                            $"Original: {e.Message}",
                        UnexpectedElements: unexpectedElements);
                } finally
                {
                    await previousElement.DisposeQuietly();
                }

                var actualDescription = await page.DescribeActiveElement();
                var expectedLocator = await page.FindUsableFocusLocator(expectedTarget, options);

                if (await page.IsActiveElement(expectedLocator))
                {
                    var validationError = await page.ValidateFocusTarget(expectedTarget, expectedLocator);

                    if (validationError is not null)
                    {
                        return new FocusTransition(
                            Step: step,
                            ExpectedTarget: expectedTarget.Name,
                            PreviousElement: previousDescription,
                            ActualElement: actualDescription,
                            Passed: false,
                            FailureReason: validationError,
                            UnexpectedElements: unexpectedElements);
                    }

                    return new FocusTransition(
                        Step: step,
                        ExpectedTarget: expectedTarget.Name,
                        PreviousElement: previousDescription,
                        ActualElement: actualDescription,
                        Passed: true,
                        UnexpectedElements: unexpectedElements);
                }

                unexpectedElements.Add(actualDescription);
                unexpectedCount++;

                if (unexpectedCount > options.MaximumUnexpectedElements)
                {
                    return new FocusTransition(
                        Step: step,
                        ExpectedTarget: expectedTarget.Name,
                        PreviousElement: previousDescription,
                        ActualElement: actualDescription,
                        Passed: false,
                        FailureReason:
                            $"Expected focus on '{expectedTarget.Name}' using locator " +
                            $"'{expectedLocator}', but encountered " +
                            $"'{string.Join(" -> ", unexpectedElements)}'.",
                        UnexpectedElements: unexpectedElements);
                }

                previousDescription = actualDescription;
            }
        }

        private async Task<ILocator> FindUsableFocusLocator(FocusTarget target, TabOrderOptions options)
        {
            var locator = target.Locator(page);

            try
            {
                await locator.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = (float)options.ElementTimeout.TotalMilliseconds
                });

                if (!await locator.IsEnabledAsync())
                {
                    var messageBuilder = new StringBuilder();
                    messageBuilder.AppendLine($"Focus target '{target.Name}' is visible but not enabled.");
                    messageBuilder.AppendLine($"Locator : {locator}");
                    messageBuilder.AppendLine($"Page URL: {page.Url}");
                    throw new TestException(messageBuilder.ToString());
                }
            } catch (PlaywrightException e)
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine($"Focus target '{target.Name}' did not become visible and enabled.");
                messageBuilder.AppendLine($"Locator : {locator}");
                messageBuilder.AppendLine($"Timeout : {options.ElementTimeout.TotalSeconds}s");
                messageBuilder.AppendLine($"Page URL: {page.Url}");
                messageBuilder.AppendLine($"Original: {e.Message}");
                throw new TestException(messageBuilder.ToString(), e);
            }

            return locator;
        }

        private async Task InitializeFocus(FocusTarget target, ILocator locator, TabOrderOptions options)
        {
            if (options.FocusInitializer is not null)
            {
                await options.FocusInitializer(page, locator);
            } else
            {
                await locator.FocusAsync(new LocatorFocusOptions
                {
                    Timeout = (float)options.ElementTimeout.TotalMilliseconds
                });
            }

            if (!await page.IsActiveElement(locator))
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine($"Unable to establish focus on '{target.Name}'.");
                messageBuilder.AppendLine($"Locator       : {locator}");
                messageBuilder.AppendLine($"Active element: {await page.DescribeActiveElement()}");
                messageBuilder.AppendLine($"Page URL      : {page.Url}");
                throw new TestException(messageBuilder.ToString());
            }
        }

        private async Task PressFocusNavigationKey(TabOrderOptions options)
        {
            if (options.Navigate is not null)
            {
                await options.Navigate(page, options.Direction);
                return;
            }

            var key = options.Direction == FocusNavigationDirection.Forward ? "Tab" : "Shift+Tab";

            await page.Keyboard.PressAsync(key);
        }

        private async Task<string?> ValidateFocusTarget(FocusTarget target, ILocator locator)
        {
            if (target.Validate is null || await target.Validate(page, locator))
            {
                return null;
            }

            return target.ValidationFailureMessage ??
                   $"Application validation failed for focus target '{target.Name}'.";
        }

        private async Task<bool> WaitForFocusChange(IJSHandle previousElement, TabOrderOptions options)
        {
            var stopwatch = Stopwatch.StartNew();

            while (true)
            {
                var focusMoved = await page.EvaluateAsync<bool>(
                    "element => element !== document.activeElement",
                    previousElement);

                if (focusMoved)
                {
                    return true;
                }

                if (stopwatch.Elapsed >= options.FocusTimeout)
                {
                    return false;
                }

                await Task.Delay(options.PollingInterval);
            }
        }

        private async Task<IJSHandle> GetActiveElementHandle() =>
            await page.EvaluateHandleAsync("() => document.activeElement");
    }

    /// <summary>
    /// Disposes a handle without surfacing failures caused by a destroyed execution context.
    /// A navigation during traversal invalidates the handle, and disposing it from a finally
    /// block would otherwise replace the original failure with a less useful exception.
    /// </summary>
    private static async Task DisposeQuietly(this IJSHandle handle)
    {
        try
        {
            await handle.DisposeAsync();
        } catch (PlaywrightException)
        {
            // The execution context is already gone, so the handle no longer needs releasing.
        }
    }
}
