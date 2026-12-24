#nullable enable
using System.IO;
using Upmc.Automation.Domain.Axe;
using Upmc.Automation.Playwright.Enums;
using Upmc.Automation.Playwright.Reporting;

// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Playwright.Base;

/// <summary>
/// Provides base functionality for page objects, including navigation, logging, network tracing, and utility methods for Playwright automation.
/// </summary>
public class PageBase
{
    /// <summary>
    /// The Playwright page instance used for tracing operations.
    /// </summary>
    public IPage _page;

    /// <summary>
    /// Logging instance used for capturing automation logs and events.
    /// </summary>
    public BaseLog _logging;

    /// <summary>
    /// Locator for input elements on the page, initialized using a default XPath.
    /// </summary>
    public ILocator _input;

    /// <summary>
    /// Gets or sets the regular expression pattern used to verify the current page URL.
    /// </summary>
    public string _pageUrlRegex;

    // Per-IPage network logging state, shared across every PageBase instance that
    // wraps the same IPage. Using a ConditionalWeakTable means:
    //   1. All PageBase instances for the same IPage share one dedup set and
    //      one "handlers registered" flag — so handlers are never added twice.
    //   2. State is automatically cleaned up when the IPage is garbage-collected.
    //
    // Thread-safety for parallel tests:
    //   - _handlersRegistered uses Interlocked.CompareExchange so the check-and-set
    //     is atomic — two threads racing on the first call cannot both register handlers.
    //   - LoggedLines is a ConcurrentDictionary so TryAdd() and Clear() are safe when
    //     called concurrently from Playwright's event thread and the test thread.
    private sealed class NetworkLogState
    {
        // 0 = not yet registered, 1 = registered.
        // Updated atomically via Interlocked so parallel calls cannot double-register.
        public int HandlersRegistered;
        public readonly ConcurrentDictionary<string, byte> LoggedLines = new();
    }
    private static readonly ConditionalWeakTable<IPage, NetworkLogState> _networkLogStates = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="PageBase"/> class.
    /// </summary>
    /// <param name="page">The Playwright page instance.</param>
    /// <param name="logging">The logging instance for capturing events.</param>
    public PageBase(IPage page, BaseLog logging)
    {
        _page = page;
        _logging = logging;
        _input = page.Locator(Constants.InputXPath).First;
        _pageUrlRegex = string.Empty;

        // Record navigation for test coverage analysis, even if we're just waiting for conditions on the current page (no new navigation)
        ObservedNavigationsRecorder.RunRecordNavigation(_page.Url);
    }

    /// <summary>
    /// Navigates to the specified URL and waits for the given state. Captures a screenshot and logs network information if navigation fails.
    /// </summary>
    /// <param name="url">The URL to navigate to.</param>
    /// <param name="waitUntilState">The state to wait for after navigation. Defaults to DOMContentLoaded.</param>
    /// <returns>The response from the navigation request.</returns>
    /// <exception cref="TestException">Thrown if navigation fails, returns no HTTP response, or returns a non-2xx status. Navigation exceptions are preserved as the inner exception.</exception>
    public async Task<IResponse> GotoAsync(
        string url,
        WaitUntilState waitUntilState = WaitUntilState.DOMContentLoaded)
    {
        // Log the start of navigation for debugging and diagnostics
        var safeUrl = url.RedactSensitiveQueryParameters();
        _logging.Info($"Starting navigation to {safeUrl}");

        // Subscribe to network events to capture all HTTP traffic during navigation
        LogAllNetworkInformation();

        // Record start time for performance metrics and test coverage reporting
        var startedUtc = DateTime.UtcNow;
        IResponse? response = null;
        Exception? navigationException = null;

        try
        {
            // Attempt navigation - this is the actual browser navigation call
            response = await _page.Goto(url, new PageGotoOptions
            {
                WaitUntil = waitUntilState
            });
        } catch (Exception ex)
        {
            // Capture any navigation exceptions (timeouts, network errors, etc.)
            // Don't throw yet - we want to record the failure for reporting
            navigationException = ex;
        }

        // Record completion time for duration calculation
        var completedUtc = DateTime.UtcNow;

        if (navigationException is not null || response is null)
        {
            var reason = navigationException is null
                ? "No HTTP response was returned."
                : $"{navigationException.GetType().Name}: {navigationException.Message.RedactSensitiveQueryParameters()}";
            var errorMsg = $"Navigation to {safeUrl} failed while waiting for {waitUntilState}. " +
                $"Current page URL: {_page.Url.RedactSensitiveQueryParameters()}. {reason}";
            var failure = navigationException is null
                ? new TestException(errorMsg)
                : new TestException(errorMsg, navigationException);

            _logging.Error(errorMsg);
            ObservedNavigationsRecorder.RunRecordNavigation(url, startedUtc, completedUtc, failure);
            throw failure;
        }

        // Check if response status is successful (2xx range: 200-299)
        // We use < 200 || >= 300 instead of != 200 to accept all success codes
        if (response.Status < 200 || response.Status >= 300)
        {
            var errorMsg = $"Navigation to {safeUrl} failed: Expected 2xx status but got {response.Status}. URL: {response.Url.RedactSensitiveQueryParameters()}";

            // Generate unique screenshot filename with timestamp for failed navigations
            var path = $"{Helper.GetScreenshotPath()}\\screenshot_toast_{DateTime.Now:yyyyMMddHHmmss}.png";

            // Capture full-page screenshot to help diagnose the failure
            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = path,
                FullPage = true,  // Captures entire scrollable page, not just viewport
            });

            // Log error to test output for immediate visibility
            _logging.Error(errorMsg);

            // Record the failed navigation for test coverage analysis (if enabled)
            ObservedNavigationsRecorder.RunRecordNavigation(response, startedUtc, completedUtc, navigationException);

            // Now throw the exception to fail the test with clear error message
            throw new TestException(errorMsg);
        }

        // Navigation successful - log for test diagnostics
        _logging.Info($"Successfully navigated to {safeUrl} with status {response.Status}");

        // Record the successful navigation for test coverage analysis (if enabled)
        ObservedNavigationsRecorder.RunRecordNavigation(response, startedUtc, completedUtc, navigationException);

        // Return response for further assertions (status, headers, etc.)
        return response;
    }

    /// <summary>
    /// Returns a new page object after performing the specified action and waiting for DOM content to load.
    /// Optionally logs network information.
    /// </summary>
    /// <typeparam name="T">The type of the page object.</typeparam>
    /// <param name="action">The action to perform before returning the new page object.</param>
    /// <param name="pageObject">The page object instance to return.</param>
    /// <param name="logNetworkInformation">Whether to log network information before returning. Defaults to true.</param>
    /// <param name="options">Options for waiting during navigation.</param>
    /// <param name="loadState">The load state to wait for.</param>
    /// <param name="locator">The locator to interact with during navigation.</param>
    /// <param name="selectorState">The state to wait for the locator to be in.</param>
    /// <param name="url">The URL to navigate to.</param>
    /// <param name="timeoutInSeconds">The timeout in seconds for the navigation.</param>
    /// <returns>The page object instance.</returns>
    public async Task<T> NewPageObject<T>(
        Action action,
        T pageObject,
        bool logNetworkInformation = true,
        WaitingOptions options = WaitingOptions.Default,
        LoadState loadState = LoadState.DOMContentLoaded,
        ILocator? locator = null,
        WaitForSelectorState selectorState = WaitForSelectorState.Visible,
        string? url = "",
        int timeoutInSeconds = 60)
    {
        return await NewPageObject(
            () =>
            {
                action();
                return Task.CompletedTask;
            },
            pageObject,
            logNetworkInformation,
            options,
            loadState,
            locator,
            selectorState,
            url,
            timeoutInSeconds);
    }

    /// <summary>
    /// Returns a new page object after performing the specified asynchronous action and waiting for DOM content to load.
    /// </summary>
    /// <typeparam name="T">The type of the page object.</typeparam>
    /// <param name="action">The asynchronous action to perform before returning the new page object.</param>
    /// <param name="pageObject">The page object instance to return.</param>
    /// <param name="logNetworkInformation">Whether to log network information before returning. Defaults to true.</param>
    /// <param name="options">Options for waiting during navigation.</param>
    /// <param name="loadState">The load state to wait for.</param>
    /// <param name="locator">The locator to interact with during navigation.</param>
    /// <param name="selectorState">The state to wait for the locator to be in.</param>
    /// <param name="url">The URL to navigate to.</param>
    /// <param name="timeoutInSeconds">The timeout in seconds for the navigation.</param>
    /// <returns>The page object instance.</returns>
    public async Task<T> NewPageObject<T>(
        Func<Task> action,
        T pageObject,
        bool logNetworkInformation = true,
        WaitingOptions options = WaitingOptions.Default,
        LoadState loadState = LoadState.DOMContentLoaded,
        ILocator? locator = null,
        WaitForSelectorState selectorState = WaitForSelectorState.Visible,
        string? url = "",
        int timeoutInSeconds = 60)
    {
        await action.Invoke();
        return await NewPageObject(
            pageObject,
            logNetworkInformation,
            options,
            loadState,
            locator,
            selectorState,
            url,
            timeoutInSeconds);
    }

    /// <summary>
    /// Returns a new page object after waiting for DOM content to load. Optionally logs network information.
    /// </summary>
    /// <typeparam name="T">The type of the page object.</typeparam>
    /// <param name="pageObject">The page object instance to return.</param>
    /// <param name="logNetworkInformation">Whether to log network information before returning. Defaults to true.</param>
    /// <param name="options"></param>
    /// <param name="loadState">The load state to wait for. Defaults to DOMContentLoaded.</param>
    /// <param name="selectorState"></param>
    /// <param name="url"></param>
    /// <param name="timeoutInSeconds">The timeout in seconds for waiting. Defaults to 60.</param>
    /// <param name="locator">The locator to wait for. Defaults to null.</param>
    /// <returns>The provided page object after waiting for load state.</returns>
    public async Task<T> NewPageObject<T>(
        T pageObject,
        bool logNetworkInformation = true,
        WaitingOptions options = WaitingOptions.Default,
        LoadState loadState = LoadState.DOMContentLoaded,
        ILocator? locator = null,
        WaitForSelectorState selectorState = WaitForSelectorState.Visible,
        string? url = "",
        int timeoutInSeconds = 60)
    {
        switch (options)
        {
            case WaitingOptions.WaitForLocatorState when locator == null:
            case WaitingOptions.WaitForUrl when string.IsNullOrEmpty(url):
            case WaitingOptions.WaitForResponseStatus when string.IsNullOrEmpty(url):
            case WaitingOptions.WaitForResponse when string.IsNullOrEmpty(url):
                return pageObject;
            case WaitingOptions.WaitForPageToLoad:
            case WaitingOptions.WaitForCompletePageToLoad:
            case WaitingOptions.WaitForDomToLoad:
            case WaitingOptions.WaitForLoadState:
            case WaitingOptions.WaitForLoggingIn:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(options), options, null);
        }

        var pageObjectName = typeof(T).FullName!.Split('.').Last();
        await _page.RunAndWait(
                action: () =>
                {
                    if (pageObjectName.IsNullOrEmpty())
                    {
                        pageObjectName = "Page";
                    }

                    if (logNetworkInformation)
                    {
                        LogAllNetworkInformation();
                    }
                },
                options: options,
                urlOrPredicate: url!,
                locator: locator!,
                waitForSelectorState: selectorState,
                description: $"Waiting for {pageObjectName} to be ready",
                loadState: loadState,
                timeoutInSeconds: timeoutInSeconds
            );

        // Record navigation for test coverage analysis, even if we're just waiting for conditions on the current page (no new navigation)
        ObservedNavigationsRecorder.RunRecordNavigation(_page.Url);
        return pageObject;
    }

    /// <summary>
    /// Navigates to a new page by performing the specified action (e.g., clicking a link) and waiting for the expected URL or predicate to be satisfied.
    /// </summary>
    /// <param name="pageObject">The page object representing the current page.</param>
    /// <param name="url">The URL to navigate to.</param>
    /// <param name="urlOrPredicate">The expected URL or predicate to wait for.</param>
    /// <param name="options">Options for waiting during navigation.</param>
    /// <returns>The page object representing the new page.</returns>
    public async Task<T> NavigateToPage<T>(
        T pageObject,
        string url,
        string urlOrPredicate,
        WaitingOptions options = WaitingOptions.WaitForUrl)
    {
        return await NavigateToPage(
            pageObject,
            new NavigateToPageOptions
            {
                Action = async () => await GotoAsync(url),
                UrlOrPredicate = urlOrPredicate,
                Url = urlOrPredicate,
                WaitingOptions = options
            });
    }

    /// <summary>
    /// Navigates to a new page by performing the specified action (e.g., clicking a link) and waiting for the expected URL or predicate to be satisfied.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="pageObject">The page object representing the current page.</param>
    /// <param name="locator">The locator for the element to interact with.</param>
    /// <param name="urlOrPredicate">The expected URL or predicate to wait for.</param>
    /// <param name="responseStatus">The expected HTTP response status.</param>
    /// <param name="options">Options for waiting during navigation.</param>
    /// <returns>The page object representing the new page.</returns>
    public async Task<T> NavigateToPage<T>(
        T pageObject,
        ILocator locator,
        string urlOrPredicate,
        int responseStatus = 200,
        WaitingOptions options = WaitingOptions.WaitForUrl)
    {
        return await NavigateToPage(
            pageObject,
            new NavigateToPageOptions
            {
                Action = async () => await locator.ClickAsync(),
                UrlOrPredicate = urlOrPredicate,
                Url = urlOrPredicate,
                ResponseStatus = responseStatus,
                WaitingOptions = options
            });
    }

    /// <summary>
    /// Navigates to a new page by executing the configured action and waiting for the expected URL or predicate.
    /// Additional wait behavior is controlled through the options object.
    /// </summary>
    /// <typeparam name="T">The type of page object to return.</typeparam>
    /// <param name="pageObject">The page object representing the destination page.</param>
    /// <param name="options">The navigation configuration including action, waits, and logging behavior.</param>
    /// <returns>The destination page object once the navigation wait conditions are satisfied.</returns>
    public async Task<T> NavigateToPage<T>(
        T pageObject,
        NavigateToPageOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var waitValue = string.IsNullOrWhiteSpace(options.Url)
            ? options.UrlOrPredicate
            : options.Url;

        var pageObjectName = typeof(T).FullName!.Split('.').Last();
        if (pageObjectName.IsNullOrEmpty())
        {
            pageObjectName = "Page";
        }

        await _page.RunAndWait(
            action: async () =>
            {
                if (options.LogNetworkInformation)
                {
                    LogAllNetworkInformation();
                }

                await options.Action.Invoke();
            },
            options: options.WaitingOptions,
            loadState: options.LoadState,
            locator: options.Locator!,
            waitForSelectorState: options.SelectorState,
            urlOrPredicate: waitValue,
            responseStatus: options.ResponseStatus,
            timeoutInSeconds: options.TimeoutInSeconds,
            description: $"Navigating to {pageObjectName}");

        // Record navigation for test coverage analysis.
        ObservedNavigationsRecorder.RunRecordNavigation(_page.Url);
        return pageObject;
    }

    /// <summary>
    /// Navigates to a new page by performing the specified asynchronous action (e.g., clicking a link) and waiting for the expected URL or predicate to be satisfied.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="pageObject">The page object representing the current page.</param>
    /// <param name="action">The asynchronous action to perform (e.g., clicking a link).</param>
    /// <param name="logNetworkInformation">Whether to log network information during navigation.</param>
    /// <param name="options">Options for waiting during navigation.</param>
    /// <param name="loadState">The load state to wait for.</param>
    /// <param name="locator">The locator to interact with during navigation.</param>
    /// <param name="selectorState">The state to wait for the locator to be in.</param>
    /// <param name="url">The URL to navigate to.</param>
    /// <param name="timeoutInSeconds">The timeout in seconds for the navigation.</param>
    /// <returns></returns>
    public async Task<T> NavigateToPage<T>(
        T pageObject,
        Func<Task> action,
        bool logNetworkInformation = true,
        WaitingOptions options = WaitingOptions.Default,
        LoadState loadState = LoadState.DOMContentLoaded,
        ILocator? locator = null,
        WaitForSelectorState selectorState = WaitForSelectorState.Visible,
        string? url = "",
        int timeoutInSeconds = 60)
    {
        return await NavigateToPage(
            pageObject,
            new NavigateToPageOptions
            {
                Action = action,
                LogNetworkInformation = logNetworkInformation,
                WaitingOptions = options,
                LoadState = loadState,
                Locator = locator,
                SelectorState = selectorState,
                Url = url,
                UrlOrPredicate = url ?? string.Empty,
                TimeoutInSeconds = timeoutInSeconds,
            });
    }

    /// <summary>
    /// Enables comprehensive network activity logging for the current page, capturing HTTP requests, responses, and browser console messages.
    /// This method subscribes to page events and logs all network traffic, which is useful for debugging and test diagnostics.
    /// </summary>
    /// <remarks>
    /// <para><b>What Gets Logged:</b></para>
    /// <list type="bullet">
    /// <item><b>Current Page URL</b>: The URL of the page being monitored</item>
    /// <item><b>Outgoing Requests</b>: All HTTP requests made by the page (AJAX, fetch, XHR, resource loading)</item>
    /// <item><b>Incoming Responses</b>: HTTP responses with status codes and URLs</item>
    /// <item><b>Console Errors</b>: JavaScript errors logged to the browser console</item>
    /// <item><b>Console Warnings</b>: JavaScript warnings logged to the browser console</item>
    /// </list>
    /// <para><b>When to Use:</b></para>
    /// <list type="bullet">
    /// <item>Debugging failing tests to see what network calls were made</item>
    /// <item>Investigating slow page loads or timeouts</item>
    /// <item>Verifying API calls are made correctly during UI interactions</item>
    /// <item>Capturing console errors that might indicate JavaScript issues</item>
    /// </list>
    /// <para><b>Performance Note:</b> This method is automatically called by <c>GotoAsync()</c> and <c>NewPageObject()</c> methods. 
    /// You typically don't need to call it manually unless you want to start logging in the middle of a test.</para>
    /// <para><b>Thread Safety:</b> Event handlers are added safely. Exceptions during logging are caught and ignored to prevent test failures.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Example 1: Manual logging activation
    /// var loginPage = new LoginPage(Page, Logging);
    /// loginPage.LogAllNetworkInformation();  // Start logging
    /// await loginPage.ClickLoginButton();    // All network calls will be logged
    /// 
    /// // Example 2: In a page object to debug API calls
    /// public async Task SubmitFormAsync()
    /// {
    ///     LogAllNetworkInformation();  // Enable logging before form submission
    ///     await _page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).ClickAsync();
    ///     // Check test logs for API requests made after clicking Submit
    /// }
    /// 
    /// // Example 3: Typical output in test logs
    /// // On Page: https://example.com/login
    /// // >> POST https://api.example.com/auth/login
    /// // &lt;&lt; 200 https://api.example.com/auth/login
    /// // >> GET https://example.com/dashboard
    /// // &lt;&lt; 200 https://example.com/dashboard
    /// // Error text: TypeError: Cannot read property 'value' of null
    /// </code>
    /// </example>
    public void LogAllNetworkInformation()
    {
        try
        {
            // Get (or lazily create) the state bucket for this specific IPage instance.
            // All PageBase objects wrapping the same IPage share this one object.
            var state = _networkLogStates.GetOrCreateValue(_page);

            // Reset the dedup set so this logging session starts fresh.
            // ConcurrentDictionary.Clear() is thread-safe.
            state.LoggedLines.Clear();

            // Atomically claim handler registration — only the first caller (value goes
            // from 0 → 1) registers handlers. Any parallel caller that loses the race
            // sees originalValue == 1 and skips registration entirely.
            if (Interlocked.CompareExchange(ref state.HandlersRegistered, 1, 0) == 0)
            {
                // Log all outgoing requests
                _page.Request += (_, request) =>
                {
                    var pageState = _networkLogStates.GetOrCreateValue(_page);
                    var line = $">> {request.Method} {request.Url.RedactSensitiveQueryParameters()}";
                    if (pageState.LoggedLines.TryAdd(line, 0))
                    {
                        _logging.Info(line);
                    }
                };

                // Log all incoming responses
                _page.Response += (_, response) =>
                {
                    var pageState = _networkLogStates.GetOrCreateValue(_page);
                    var line = $"<< {response.Status} {response.Url.RedactSensitiveQueryParameters()}";
                    if (pageState.LoggedLines.TryAdd(line, 0))
                    {
                        _logging.Info(line);
                    }
                };

                // Log console errors and warnings
                _page.Console += (_, msg) =>
                {
                    var pageState = _networkLogStates.GetOrCreateValue(_page);
                    switch (msg.Type)
                    {
                        case "error":
                            {
                                var line = $"Error text: {msg.Text}";
                                if (pageState.LoggedLines.TryAdd(line, 0))
                                {
                                    _logging.Info(line);
                                }

                                break;
                            }
                        case "warning":
                            {
                                var line = $"Warning text: {msg.Text}";
                                if (pageState.LoggedLines.TryAdd(line, 0))
                                {
                                    _logging.Info(line);
                                }

                                break;
                            }
                    }
                };
            }

            var setupMessage = new StringBuilder()
                .AppendLine($"On Page: {_page.Url.RedactSensitiveQueryParameters()}")
                .Append("Network logging enabled — outgoing requests (>>), incoming responses (<<), and console errors/warnings will be captured.");
            _logging.Info(setupMessage.ToString());
        } catch (Exception)
        {
            // ignored
        }
    }

    /// <summary>
    /// Runs a JavaScript heap check for UI performance and logs the used heap size.
    /// </summary>
    /// <returns>The used JavaScript heap size in bytes.</returns>
    public async Task<long> RunJsHeapCheck()
    {
        var jsHeapMessage = new StringBuilder().AppendLine($"Running JsHeap Verifications on {_page.Url}");
        var usedMemory = await _page.GetPageUsedJSHeapSize();
        var usedMemorySizeSuffix = usedMemory.GetSizeSuffix();

        jsHeapMessage
            .AppendLine($"window.performance.memory.usedJSHeapSize - {usedMemory} bytes")
            .AppendLine($"usedJSHeapSize: {usedMemorySizeSuffix}");
        _logging.Info(jsHeapMessage.ToString());
        LogAllNetworkInformation();
        return usedMemory;
    }

    /// <summary>
    /// Runs accessibility testing using axe-core and logs incomplete and violation nodes.
    /// </summary>
    /// <param name="reportDescription">
    /// An optional description used to name Axe report artifacts.
    /// If not provided, the artifact name is derived from the current page URL.
    /// </param>
    /// <param name="throwOnViolations">
    /// When <see langword="true"/>, throws a <see cref="TestException"/> if any accessibility violations are found.
    /// </param>
    /// <param name="takeScreenshotOnViolations">
    /// When <see langword="true"/>, captures a single full-page screenshot before throwing for accessibility violations.
    /// </param>
    /// <param name="ignoredRules">
    /// Optional list of Axe rule ids to suppress from violation failure evaluation.
    /// </param>
    /// <param name="ignoredRuleTargets">
    /// Optional list of rule-target suppressions to exclude specific violation nodes.
    /// </param>
    /// <returns>The results of the axe-core accessibility check.</returns>
    public async Task<AxeResults> RunAxeCheck(
        string reportDescription = "",
        bool throwOnViolations = true,
        bool takeScreenshotOnViolations = true,
        IReadOnlyList<string>? ignoredRules = null,
        IReadOnlyList<AxeIgnoredRuleTarget>? ignoredRuleTargets = null)
    {
        var artifactName = GetAxeArtifactName(reportDescription, _page.Url);
        var rawAxeResults = await _page.RunAxe();
        var suppressionResult = AxeSuppressionProcessor.Apply(rawAxeResults, ignoredRules, ignoredRuleTargets);
        var axeResults = suppressionResult.FilteredResults;

        if (suppressionResult.UnusedIgnoredRules.Count > 0 || suppressionResult.UnusedIgnoredRuleTargets.Count > 0)
        {
            var messageBuilder = new StringBuilder()
                .AppendLine("Axe suppression configuration includes entries that did not match any current violations.")
                .AppendLine("Remove stale suppressions before re-running the test.");

            if (suppressionResult.UnusedIgnoredRules.Count > 0)
            {
                messageBuilder.AppendLine($"Unused ignored rules: {string.Join(", ", suppressionResult.UnusedIgnoredRules)}");
            }

            if (suppressionResult.UnusedIgnoredRuleTargets.Count <= 0)
            {
                throw new TestException(messageBuilder.ToString());
            }

            messageBuilder.AppendLine("Unused ignored rule targets:");

            foreach (var unusedRuleTarget in suppressionResult.UnusedIgnoredRuleTargets)
            {
                messageBuilder.AppendLine($"- RuleId='{unusedRuleTarget.RuleId}', Target='{unusedRuleTarget.Target}'");
            }

            throw new TestException(messageBuilder.ToString());
        }

        var incompleteNodesCount = axeResults.Incomplete.Sum(x => x.Nodes.Count);
        var axeResultsRootDirectory = Helper.GetPathFromFolderName("", @"Reporting\AxeResults");
        var axeRunDirectory = Path.Combine(axeResultsRootDirectory, $"{artifactName}_axe_run_{DateTime.Now:yyyyMMddHHmmssfff}");
        Directory.CreateDirectory(axeRunDirectory);

        string? violationScreenshotPath = null;
        if (takeScreenshotOnViolations && axeResults.Violations.Count > 0)
        {
            violationScreenshotPath = Path.Combine(axeRunDirectory, $"{artifactName}_axe_violations.png");
            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = violationScreenshotPath,
                FullPage = true,
            });

            _logging.AddResultFilePath(violationScreenshotPath);
        }

        string? axeReportPath = null;
        string? axeReportWriteError = null;

        try
        {
            axeReportPath = await AxeHtmlReportWriter.WriteReportAsync(
                axeResults,
                _page.Url,
                violationScreenshotPath,
                axeRunDirectory,
                artifactName);

            if (!string.IsNullOrWhiteSpace(axeReportPath))
            {
                _logging.AddResultFilePath(axeReportPath);
            }
        } catch (Exception ex)
        {
            axeReportWriteError = ex.Message;
        }

        var axeMessage = AxeLogMessageBuilder.BuildScanLogMessage(
            axeResults,
            _page.Url,
            axeReportPath,
            axeReportWriteError);

        if (suppressionResult.SuppressedRuleCount > 0 || suppressionResult.SuppressedNodeCount > 0)
        {
            axeMessage += Environment.NewLine +
                          $"[AXE][SUPPRESSION] Suppressed Rules: {suppressionResult.SuppressedRuleCount}, Suppressed Nodes: {suppressionResult.SuppressedNodeCount}";
        }

        _logging.Info(axeMessage);

        if (throwOnViolations && axeResults.Violations.Count > 0)
        {
            var axeTestExceptionMessage = AxeLogMessageBuilder.BuildViolationExceptionMessage(
                axeResults,
                _page.Url,
                axeReportPath,
                violationScreenshotPath);
            throw new TestException(axeTestExceptionMessage);
        }

        return axeResults;
    }

    private static string GetAxeArtifactName(string reportDescription, string pageUrl)
    {
        const int maxArtifactNameLength = 80;

        var rawArtifactName = reportDescription;
        var useCamelCase = true;

        if (string.IsNullOrWhiteSpace(rawArtifactName))
        {
            rawArtifactName = pageUrl;

            if (Uri.TryCreate(pageUrl, UriKind.Absolute, out var parsedUrl))
            {
                var pathSegments = parsedUrl.AbsolutePath
                    .Split('/', StringSplitOptions.RemoveEmptyEntries);

                if (pathSegments.Length == 0)
                {
                    rawArtifactName = parsedUrl.Host.Split('.').FirstOrDefault() ?? parsedUrl.Host;
                    useCamelCase = false;
                } else
                {
                    rawArtifactName = pathSegments.Last();
                    useCamelCase = rawArtifactName.Any(character => !char.IsLetterOrDigit(character));
                }
            }
        }

        var words = new List<string>();
        var currentWord = new StringBuilder();

        foreach (var character in rawArtifactName)
        {
            if (char.IsLetterOrDigit(character))
            {
                currentWord.Append(character);
                continue;
            }

            if (currentWord.Length > 0)
            {
                words.Add(currentWord.ToString());
                currentWord.Clear();
            }
        }

        if (currentWord.Length > 0)
        {
            words.Add(currentWord.ToString());
        }

        var formattedName = string.Concat(words.Select(word =>
        {
            var lowerWord = word.ToLowerInvariant();
            return char.ToUpperInvariant(lowerWord[0]) + lowerWord[1..];
        }));

        if (!useCamelCase)
        {
            formattedName = formattedName.ToLowerInvariant();
        }

        if (string.IsNullOrWhiteSpace(formattedName))
        {
            throw new TestException("RunAxeCheck could not derive a valid artifact name from reportDescription or page URL.");
        }

        if (formattedName.Length > maxArtifactNameLength)
        {
            formattedName = formattedName[..maxArtifactNameLength];
        }

        return formattedName;
    }
}