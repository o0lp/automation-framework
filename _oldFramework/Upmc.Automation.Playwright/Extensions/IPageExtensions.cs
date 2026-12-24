#nullable enable
#pragma warning disable CS8625
// ReSharper disable InconsistentNaming
using Upmc.Automation.Playwright.Reporting;

namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Provides extension methods for Playwright <see cref="IPage"/> objects to simplify and standardize element selection by test id, role, node type, and attributes for automated UI testing.
/// </summary>
public static class IPageExtensions
{
    extension(IPage page)
    {
        /// <summary>
        /// Starts a new tracing group for the specified page, allowing related tracing events to be grouped under a
        /// common name.
        /// </summary>
        /// <remarks>Use this method to logically group tracing events for analysis or debugging purposes.
        /// Tracing groups can help organize trace data when working with complex scenarios involving multiple actions
        /// or events.</remarks>
        /// <param name="name">The name of the tracing group. This value is used to identify and organize related tracing events.</param>
        /// <param name="options">Optional settings that configure the behavior of the tracing group. If null, default options are used.</param>
        /// <returns>A task that represents the asynchronous operation of starting the tracing group.</returns>
        public async Task GroupStart(string name, TracingGroupOptions options = null!)
        {
            await page.Context.Tracing.GroupAsync(name, options: options);
        }

        /// <summary>
        /// Ends the current tracing group for the specified page, finalizing the collection of tracing data within the
        /// group.
        /// </summary>
        /// <remarks>This method is typically used in conjunction with tracing group start methods to
        /// delimit sections of tracing data. Ending a tracing group allows the collected trace information to be
        /// finalized and made available for analysis.</remarks>
        /// <returns>A task that represents the asynchronous operation of ending the tracing group.</returns>
        public async Task GroupEnd() => await page.Context.Tracing.GroupEndAsync();

        /// <summary>
        /// Navigates to the specified URL and waits for the given state. Captures a screenshot and logs network information if navigation fails.
        /// </summary>
        /// <param name="url">The URL to navigate to.</param>
        /// <param name="options">The options for navigation.</param>
        /// <returns>The response from the navigation request.</returns>
        public async Task<IResponse?> NavigateTo(string url, PageGotoOptions? options = null)
        {
            return await page.Goto(url, options);
        }

        /// <summary>
        /// Navigates to the specified URL and waits for the given state. Captures a screenshot and logs network information if navigation fails.
        /// </summary>
        /// <param name="url">The URL to navigate to.</param>
        /// <param name="options">The options for navigation.</param>
        /// <returns>The response from the navigation request.</returns>
        public async Task<IResponse?> Goto(string url, PageGotoOptions? options = null)
        {
            var response = await page.GotoAsync(url, options);
            ObservedNavigationsRecorder.RunRecordNavigation(page.Url);
            return response;
        }

        /// <summary>
        /// Gets Locators By Test ID
        /// </summary>
        /// <param name="selector"></param>
        /// <param name="customIdAttribute"></param>
        /// <param name="role"></param>
        /// <param name="nth"></param>
        /// <returns></returns>
        public ILocator GetBySel(
            string selector,
            string customIdAttribute = "",
            AriaRole role = default,
            int nth = 0) => page.GetByTestId(selector, customIdAttribute, role, nth);

        /// <summary>
        /// Gets Locators By Test ID
        /// </summary>
        /// <param name="selector"></param>
        /// <param name="role"></param>
        /// <param name="nth"></param>
        /// <param name="customIdAttribute"></param>
        /// <returns></returns>
        public ILocator GetByTestId(
            string selector,
            string customIdAttribute = "",
            AriaRole role = default,
            int nth = 0)
        {
            var locator = !customIdAttribute.IsNullOrEmpty()
                ? page.Locator($"[{customIdAttribute}=\"{selector}\"]").First
                : page.GetByTestId(selector).First;

            locator = role switch
            {
                AriaRole.Textbox => locator.GetLocatorInput(nth),
                AriaRole.Button => locator.GetLocatorButton(nth),
                _ => locator
            };

            return locator;
        }

        /// <summary>
        /// Gets the used JavaScript heap size for UI performance analysis.
        /// </summary>
        /// <returns>The used JS heap size in bytes.</returns>
        public async Task<long> GetPageUsedJSHeapSize() => await page
            .EvaluateAsync<long>("async () => {return window.performance.memory.usedJSHeapSize}");

        /// <summary>
        /// Gets the JavaScript heap size limit for the current page.
        /// </summary>
        /// <returns>The JS heap size limit in bytes.</returns>
        public async Task<long> GetPageJsHeapSizeLimit() => await page
            .EvaluateAsync<long>("async () => {return window.performance.memory.jsHeapSizeLimit}");

        /// <summary>
        /// Gets the total JavaScript heap size for the current page.
        /// </summary>
        /// <returns>The total JS heap size in bytes.</returns>
        public async Task<long> GetPageTotalJSHeapSize() => await page
            .EvaluateAsync<long>("async () => {return window.performance.memory.totalJSHeapSize}");

        /// <summary>
        /// Determines if JQuery is used on the page.
        /// </summary>
        /// <returns>True if JQuery is present; otherwise, false.</returns>
        public async Task<bool> IsJQueryUsedAsync()
        {
            var isJquery = await page.EvaluateAsync<bool>("async () => { return window.jQuery != undefined }");
            return (bool?)isJquery ?? false;
        }

        /// <summary>
        /// Determines if Angular is used on the page.
        /// </summary>
        /// <returns>True if Angular is present; otherwise, false.</returns>
        public async Task<bool> IsAngularUsedAsync()
        {
            var isAngular = await page.EvaluateAsync<bool>("async () => { if (window.angular) { return true; }}");
            return (bool?)isAngular ?? false;
        }

        /// <summary>
        /// Returns a locator for an element matching the specified HTML attribute and value.
        /// Equivalent to the CSS selector <c>[attribute="value"]</c>.
        /// </summary>
        /// <param name="attribute">The HTML attribute name to match (e.g., <c>data-testid</c>, <c>aria-label</c>).</param>
        /// <param name="selector">The expected value of the attribute.</param>
        /// <param name="nth">Zero-based index of the matching element to return when multiple matches exist. Defaults to <c>0</c>.</param>
        /// <returns>An <see cref="ILocator"/> scoped to the matched element.</returns>
        public ILocator LocatorByAttributeValue(
            string attribute,
            string selector,
            int nth = 0) => page.Locator($"[{attribute}=\"{selector}\"]").Nth(nth);
    }
}