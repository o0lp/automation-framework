#nullable enable
#pragma warning disable CS8625
// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Playwright.Extensions;

/// <summary>
/// Provides extension methods for Playwright <see cref="IPage"/> to read, write, and clear
/// browser <c>localStorage</c>, including helpers for LaunchDarkly feature-flag overrides.
/// </summary>
/// <remarks>
/// All methods execute JavaScript in the context of the current page origin, so they are
/// subject to the same-origin policy. Call these after the page has navigated to the target
/// origin, otherwise <c>localStorage</c> will belong to a different origin than the app.
/// </remarks>
public static class IPageLocalStorageExtensions
{
    extension(IPage page)
    {
        /// <summary>
        /// Returns the raw string stored under <paramref name="name"/> in <c>localStorage</c>,
        /// or <see langword="null"/> if the key does not exist.
        /// </summary>
        /// <param name="name">The exact <c>localStorage</c> key to look up.</param>
        /// <returns>
        /// The stored string value, or <see langword="null"/> when the key is absent.
        /// </returns>
        /// <example>
        /// Read back a plain string value:
        /// <code>
        /// string token = await page.GetLocalStorageValueByName("auth_token");
        /// Assert.That(token, Is.Not.Null);
        /// </code>
        /// Read and deserialize a JSON value (e.g. a flag override object):
        /// <code>
        /// string raw = await page.GetLocalStorageValueByName("MY-CUSTOM-APP-FF-OVERRIDE-KEY");
        /// var flags = JsonSerializer.Deserialize&lt;Dictionary&lt;string, object&gt;&gt;(raw!);
        /// Assert.That(flags!["MyApp_new-ui"].ToString(), Is.EqualTo("true"));
        /// </code>
        /// </example>
        public async Task<string?> GetLocalStorageValueByName(
            string name) => await page.LocalStorage.GetItemAsync(name);

        /// <summary>
        /// Removes every key/value pair from <c>localStorage</c> for the current origin.
        /// </summary>
        /// <remarks>
        /// Use this in test teardown or <c>[TearDown]</c> / <c>AfterEachAsync</c> hooks to
        /// ensure a clean state between test runs so that one test's overrides cannot
        /// bleed into the next.
        /// </remarks>
        /// <returns>A <see cref="Task"/> that completes when <c>localStorage</c> has been cleared.</returns>
        /// <example>
        /// Clear storage after a test that writes feature-flag overrides:
        /// <code>
        /// [TearDown]
        /// public async Task Teardown()
        /// {
        ///     await page.ClearLocalStorage();
        /// }
        /// </code>
        /// </example>
        public async Task ClearLocalStorage()
        {
            await page.EvaluateAsync("localStorage.clear()");
        }

        /// <summary>
        /// Writes <paramref name="value"/> into <c>localStorage</c> under <paramref name="key"/>.
        /// </summary>
        /// <typeparam name="T">
        /// The type of the value to store. <see cref="string"/> values are stored verbatim;
        /// all other types are serialized to a JSON string via <see cref="JsonSerializer"/>.
        /// </typeparam>
        /// <param name="key">The <c>localStorage</c> key to write to.</param>
        /// <param name="value">The value to persist.</param>
        /// <returns>A <see cref="Task"/> that completes when the item has been written.</returns>
        /// <example>
        /// Store a plain string (e.g. an auth token):
        /// <code>
        /// await page.SetLocalStorageItem("auth_token", "Bearer eyJhbGci...");
        /// </code>
        /// Store a boolean flag:
        /// <code>
        /// await page.SetLocalStorageItem("debug_mode", true);
        /// // localStorage value → "true"
        /// </code>
        /// Store an integer:
        /// <code>
        /// await page.SetLocalStorageItem("retry_count", 3);
        /// // localStorage value → "3"
        /// </code>
        /// Store a complex object (serialized to JSON):
        /// <code>
        /// await page.SetLocalStorageItem("user_prefs", new { Theme = "dark", FontSize = 14 });
        /// // localStorage value → {"Theme":"dark","FontSize":14}
        /// </code>
        /// </example>
        public async Task SetLocalStorageItem<T>(string key, T value)
        {
            var serialized = value as string ?? JsonSerializer.Serialize(value);
            await page.LocalStorage.SetItemAsync(key, serialized);
        }

        /// <summary>
        /// Writes a LaunchDarkly feature-flag override object into <c>localStorage</c> under
        /// <paramref name="key"/> so the application reads the overrides instead of the
        /// values streamed from the LaunchDarkly SDK.
        /// </summary>
        /// <param name="key">
        /// The <c>localStorage</c> key your application reads for LD overrides
        /// (e.g. <c>"MY-CUSTOM-APP-FF-OVERRIDE-KEY"</c>).
        /// </param>
        /// <param name="flags">
        /// A dictionary whose keys are flag names and whose values are the desired overrides.
        /// Values are typically <see cref="bool"/> or <see cref="string"/>, but any
        /// JSON-serializable type is accepted.
        /// </param>
        /// <returns>A <see cref="Task"/> that completes when the override has been written.</returns>
        /// <remarks>
        /// The dictionary is serialized to a JSON object and stored as a single
        /// <c>localStorage</c> string. Navigate to the target page <em>after</em> calling
        /// this method, or call it before any JavaScript that reads the override key, to
        /// guarantee the flags are in place before the SDK initializes.
        /// </remarks>
        /// <example>
        /// Enable one flag, disable another, and set a string variation:
        /// <code>
        /// await page.SetFeatureFlagOverrideKey("MY-CUSTOM-APP-FF-OVERRIDE-KEY", new Dictionary&lt;string, object&gt;
        /// {
        ///     ["MyApp_new-ui"]             = true,
        ///     ["MyApp_advanced-filtering"] = false,
        ///     ["MyApp_audit-logging"]      = "verbose"
        /// });
        /// </code>
        /// Combine with <see cref="ClearLocalStorage"/> in teardown to avoid state leakage:
        /// <code>
        /// [TearDown]
        /// public async Task Teardown() => await page.ClearLocalStorage();
        /// </code>
        /// </example>
        public async Task SetFeatureFlagOverrideKey(
            string key,
            Dictionary<string, object> flags)
        {
            await page.SetLocalStorageItem(key, flags);
        }
    }
}