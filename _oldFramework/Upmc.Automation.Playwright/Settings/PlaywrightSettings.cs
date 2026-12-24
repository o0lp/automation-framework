// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Playwright.Settings;

/// <summary>
/// Provides static Playwright framework settings, including accessibility script configuration.
/// Uses safe defaults for local and CI runs while allowing teams to override values from
/// test context properties (for example, from .runsettings).
/// </summary>
public class PlaywrightSettings
{
    /// <summary>
    /// Gets or sets whether to launch a persistent context. Defaults to false.
    /// Legacy and slow: starts a new browser process and temporary profile per test. Prefer the default isolated context
    /// with <c>PlaywrightBase.EnsureAuthenticatedAsync</c> to reuse a login.
    /// This is an opt-in setting, meaning that if the property is not specified in the configuration, it will default to false.
    /// </summary>
    public static bool LAUNCH_PERSISTENT_CONTEXT;

    /// <summary>
    /// Gets or sets whether tests must use the Playwright MSTest pooled browser (one browser process per test worker,
    /// reused across tests, with a fresh isolated <c>IBrowserContext</c> per test) even when
    /// <see cref="LAUNCH_PERSISTENT_CONTEXT"/> is enabled. Defaults to false (opt-in).
    /// Combine with <c>PlaywrightBase.EnsureAuthenticatedAsync</c> to reuse a login without a persistent profile.
    /// Browser, channel and headless choice stay controlled by PageTest (<c>Playwright.BrowserName</c>,
    /// <c>Playwright.LaunchOptions.Channel</c>, <c>Playwright.LaunchOptions.Headless</c> runsettings or an overridden <c>LaunchOptionsAsync</c>).
    /// </summary>
    public static bool SHARE_BROWSER;

    /// <summary>
    /// Gets or sets the selector for the application's full-page navigation preloader
    /// (the "loading screen" overlay shown while an SPA route renders).
    /// Owned by the framework so page objects never hardcode the selector.
    /// Defaults to <c>div.loading-screen</c>. Override from test context properties (e.g. .runsettings)
    /// when an application uses a different busy indicator during route transitions.
    /// </summary>
    public static string PRELOADER_SELECTOR = "div.loading-screen";

    /// <summary>
    /// Gets or sets the maximum number of seconds to wait for the navigation preloader to
    /// <b>appear</b> when anchoring a load wait to an async SPA navigation. This appearance wait
    /// is tolerant: if the preloader never shows within this window (some navigations skip it),
    /// the wait continues without failing. Defaults to 30 seconds.
    /// </summary>
    public static int PRELOADER_APPEARANCE_TIMEOUT_SECONDS = 30;

    /// <summary>
    /// Gets or sets the Playwright tracing mode: <c>on</c> (default; trace every test, save on failure or when
    /// <c>TraceOnPass</c> is set), <c>off</c> (no tracing), or <c>retain-on-failure</c> (trace every test but only
    /// save the trace when the test fails). Unrecognized values fall back to <c>on</c>.
    /// </summary>
    public static string TRACE_MODE = "on";

    /// <summary>
    /// Gets or sets how long, in minutes, a cached authentication state stays valid. Defaults to 30.
    /// </summary>
    public static int AUTH_STATE_TTL_MINUTES = 30;

    /// <summary>
    /// Gets or sets whether cached authentication state is also written to disk so later runs can reuse it.
    /// Defaults to false. The files contain session tokens; they are written to a git-ignored folder.
    /// </summary>
    public static bool AUTH_STATE_PERSIST;

    /// <summary>
    /// Gets or sets the folder for persisted authentication state. Defaults to <c>.playwright-auth</c> under the test output folder.
    /// </summary>
    public static string AUTH_STATE_DIRECTORY;

    /// <summary>
    /// Initializes static domain settings from the provided properties dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing domain configuration values.</param>
    public PlaywrightSettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(LAUNCH_PERSISTENT_CONTEXT),
            nameof(SHARE_BROWSER),
            nameof(PRELOADER_SELECTOR),
            nameof(PRELOADER_APPEARANCE_TIMEOUT_SECONDS),
            nameof(TRACE_MODE),
            nameof(AUTH_STATE_TTL_MINUTES),
            nameof(AUTH_STATE_PERSIST),
            nameof(AUTH_STATE_DIRECTORY)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue?.ToString() : null;
            switch (attribute)
            {
                case nameof(LAUNCH_PERSISTENT_CONTEXT):
                    if (!string.IsNullOrEmpty(contextValue))
                    {
                        _ = bool.TryParse(contextValue, out LAUNCH_PERSISTENT_CONTEXT);
                    }
                    break;
                case nameof(SHARE_BROWSER):
                    if (!string.IsNullOrEmpty(contextValue))
                    {
                        _ = bool.TryParse(contextValue, out SHARE_BROWSER);
                    }
                    break;
                case nameof(PRELOADER_SELECTOR):
                    if (!string.IsNullOrEmpty(contextValue))
                    {
                        PRELOADER_SELECTOR = contextValue;
                    }
                    break;
                case nameof(PRELOADER_APPEARANCE_TIMEOUT_SECONDS):
                    if (!string.IsNullOrEmpty(contextValue) && int.TryParse(contextValue, out var appearanceTimeout))
                    {
                        PRELOADER_APPEARANCE_TIMEOUT_SECONDS = appearanceTimeout;
                    }
                    break;
                case nameof(TRACE_MODE):
                    if (!string.IsNullOrWhiteSpace(contextValue))
                    {
                        var mode = contextValue.Trim().ToLowerInvariant();
                        TRACE_MODE = mode is "off" or "on" or "retain-on-failure" ? mode : "on";
                    }
                    break;
                case nameof(AUTH_STATE_TTL_MINUTES):
                    if (!string.IsNullOrEmpty(contextValue) && int.TryParse(contextValue, out var ttl) && ttl > 0)
                    {
                        AUTH_STATE_TTL_MINUTES = ttl;
                    }
                    break;
                case nameof(AUTH_STATE_PERSIST):
                    if (!string.IsNullOrEmpty(contextValue))
                    {
                        _ = bool.TryParse(contextValue, out AUTH_STATE_PERSIST);
                    }
                    break;
                case nameof(AUTH_STATE_DIRECTORY):
                    if (!string.IsNullOrWhiteSpace(contextValue))
                    {
                        AUTH_STATE_DIRECTORY = contextValue;
                    }
                    break;
            }
        });
    }

    /// <summary>
    /// Sets the static Playwright settings by initializing a new instance of the PlaywrightSettings class with the provided properties dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing Playwright configuration values.</param>
    public static void SetPlaywrightSettings(IDictionary<string, object> properties)
    {
        _ = new PlaywrightSettings(properties);
    }
}