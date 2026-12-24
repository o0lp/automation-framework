#nullable enable
using System.Text.Json;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// Provides Selenium <see cref="IWebDriver"/> extension methods for running axe-core accessibility checks.
/// </summary>
public static class IWebDriverAxeExtensions
{
    private static readonly JsonSerializerOptions AxeJsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    extension(IWebDriver driver)
    {
        /// <summary>
        /// Ensures axe-core is available in the current page and executes <c>axe.run(document)</c>.
        /// </summary>
        /// <returns>
        /// A deserialized <see cref="AxeResults"/> payload containing violations,
        /// incomplete checks, passes, and inapplicable checks.
        /// </returns>
        public AxeResults RunAxe()
        {
            driver.EnsureAxeCoreLoaded();
            var currentPageUrl = driver.Url;

            var rawJsonResult = driver.GetJavascriptExecutor().ExecuteAsyncScript(AxeScripts.SeleniumRunAndSerialize);
            var rawJson = rawJsonResult?.ToString();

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

            if (rawJson.StartsWith("__AXE_ERROR__", StringComparison.Ordinal))
            {
                throw new TestException($"axe.run execution failed on page '{currentPageUrl}'. {rawJson}");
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

        private void EnsureAxeCoreLoaded()
        {
            var isLoaded = driver.ExecuteJavascript<bool>(AxeScripts.SeleniumIsLoaded);
            if (isLoaded)
            {
                return;
            }

            var scriptUrl = JsonSerializer.Serialize(DomainSettings.AXE_SCRIPT_URL);

            var loadAxeScript = $@"
                var callback = arguments[arguments.length - 1];
                if (typeof window.axe !== 'undefined') {{
                    callback('already-loaded');
                    return;
                }}

                var script = document.createElement('script');
                script.src = {scriptUrl};
                script.onload = function() {{ callback('loaded'); }};
                script.onerror = function() {{ callback('error'); }};
                document.head.appendChild(script);
                ";

            var loadedResult = driver.GetJavascriptExecutor().ExecuteAsyncScript(loadAxeScript)?.ToString();

            if (!string.Equals(loadedResult, "loaded", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(loadedResult, "already-loaded", StringComparison.OrdinalIgnoreCase))
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine($"Unable to load axe-core from '{DomainSettings.AXE_SCRIPT_URL}'.");
                messageBuilder.AppendLine($"Page URL: {driver.Url}");
                messageBuilder.AppendLine("This usually means the script URL is invalid, blocked, or unreachable from the test runtime.");
                messageBuilder.AppendLine("Debugging steps:");
                messageBuilder.AppendLine("1. Verify AXE_SCRIPT_URL is a valid absolute http/https URL.");
                messageBuilder.AppendLine("2. Open the URL in a browser from the test environment to confirm access.");
                messageBuilder.AppendLine("3. Check proxy/firewall settings and TLS/certificate trust.");
                messageBuilder.AppendLine("4. Confirm the endpoint returns JavaScript content without redirects/errors.");
                throw new TestException(messageBuilder.ToString());
            }

            isLoaded = driver.ExecuteJavascript<bool>(AxeScripts.SeleniumIsLoaded);
            if (!isLoaded)
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine($"Unable to load axe-core for accessibility validation from '{DomainSettings.AXE_SCRIPT_URL}'.");
                messageBuilder.AppendLine($"Page URL: {driver.Url}");
                messageBuilder.AppendLine("The script tag injection completed, but window.axe is still undefined.");
                messageBuilder.AppendLine("Debugging steps:");
                messageBuilder.AppendLine("1. Confirm the URL serves a compatible axe.min.js file.");
                messageBuilder.AppendLine("2. Check browser console for CSP errors blocking script execution.");
                messageBuilder.AppendLine("3. Verify the page is not navigating/reloading immediately after script injection.");
                messageBuilder.AppendLine("4. Re-run with tracing/screenshots to inspect timing and page state.");
                throw new TestException(messageBuilder.ToString());
            }
        }
    }
}
