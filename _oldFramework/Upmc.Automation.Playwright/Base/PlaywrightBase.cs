using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;
using System.IO;
using Upmc.Automation.Api.Authentication.OAuth;
using Upmc.Automation.Api.Authentication.SalesForce;
using Upmc.Automation.Api.Enums;
using Upmc.Automation.Domain.Totp;
using Upmc.Automation.Playwright.Auth;
using Upmc.Automation.Playwright.Reporting;
#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.

// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Base;

/// <summary>
/// Provides base test functionality for Playwright page objects, including setup, cleanup, tracing, and assertion helpers.
/// <para>
/// <b>Inheriting from this class:</b>
/// <list type="bullet">
/// <item>Call <c>SetRunsettings(context)</c> from your <c>ClassInitialize</c> so framework settings (including <c>TRACE_MODE</c> and the <c>AUTH_STATE_*</c> settings) are loaded.</item>
/// <item>To avoid a browser login per test, call <see cref="EnsureAuthenticatedAsync"/> at the start of each test (see its remarks); the login runs once per key and later tests start with the cached authenticated state.</item>
/// <item>To supply your own browser context (advanced), override <c>ContextOverride</c>.</item>
/// </list>
/// </para>
/// <code>
/// protected override string AuthStateKey =&gt; "user|app|env"; // optional: preload cached state into each new context
/// [TestMethod]
/// public async Task MyTest()
/// {
///     await EnsureAuthenticatedAsync("user|app|env", () =&gt; LoginMicrosoftAndNavigate(...));
///     // ... test body
/// }
/// </code>
/// <para>
/// Performance: the default isolated context already runs on Playwright MSTest's pooled per-worker browser (one browser process
/// reused across tests, a fresh context per test, relaunched only after a failed test). <c>LAUNCH_PERSISTENT_CONTEXT</c> is a legacy,
/// slow option (new browser process and profile per test); set <c>SHARE_BROWSER=true</c> to force the pooled browser, and use
/// <see cref="EnsureAuthenticatedAsync"/> to reuse the login.
/// </para>
/// </summary>
[TestClass]
public class PlaywrightBase : PageTest
{
    /// <summary>
    /// The logging instance used for capturing test logs and events.
    /// </summary>
    public BaseLog Logging;

    /// <summary>
    /// Indicates whether tracing should be performed on test pass.
    /// </summary>
    public bool TraceOnPass;

    /// <summary>
    /// Tracks whether tracing is currently running.
    /// </summary>
    private bool _traceIsRunning;

    private readonly ConcurrentQueue<string> _browserLifecycleEvents = new();
    private IPage _observedPage;
    private IBrowserContext _observedContext;
    private IBrowser _observedBrowser;
    private volatile bool _cleanupStarted;

    /// <summary>
    /// Stores the persistent browser context when using LaunchPersistentContextAsync.
    /// </summary>
    private IBrowserContext _persistentContext;

    /// <summary>
    /// Stores the temporary user data directory path for cleanup.
    /// </summary>
    private string _tempUserDataDir;

    /// <summary>
    /// Stores the Playwright instance for proper disposal.
    /// </summary>
    private IPlaywright _playwrightInstance;

    /// <summary>
    /// The base page object for UI interactions.
    /// </summary>
    public PageBase BasePage { get; private set; }

    /// <summary>
    /// Cleans up the test environment after test execution.
    /// </summary>
    /// <returns>A task representing the asynchronous cleanup operation.</returns>
    [TestCleanup]
    public async Task PlaywrightBaseTestCleanup()
    {
        _cleanupStarted = true;
        // Write navigation recording artifact
        if (DomainSettings.ENABLE_OBSERVED_NAVIGATION_RECORDER)
        {
            FlushObservedNavigations();
        }

        try
        {
            if (Logging == null)
            {
                Console.WriteLine("Playwright test initialization did not complete; no trace was started by PlaywrightBase.");
                return;
            }

            FlushBrowserLifecycleEvents();
            await RunTestCleanup();
        } finally
        {
            try
            {
                if (Logging != null)
                {
                    AttachRegisteredResultFiles();
                }
            } finally
            {
                try
                {
                    await DisposePersistentContext();
                } finally
                {
                    StopObservingBrowserLifecycle();
                }
            }
        }
    }

    private void ObserveBrowserLifecycle()
    {
        _observedPage = BasePage._page;
        _observedContext = EffectiveContext;
        _observedBrowser = _observedContext?.Browser;
        if (_observedPage != null)
        {
            _observedPage.Close += OnPageClosed;
            _observedPage.Crash += OnPageCrashed;
        }
        if (_observedContext != null)
        {
            _observedContext.Close += OnContextClosed;
        }

        if (_observedBrowser != null)
        {
            _observedBrowser.Disconnected += OnBrowserDisconnected;
        }
    }

    private void RecordBrowserLifecycleEvent(string eventName) =>
        _browserLifecycleEvents.Enqueue($"{DateTimeOffset.UtcNow:O} {eventName} (cleanup started: {_cleanupStarted})");

    private void OnPageClosed(object sender, IPage page) => RecordBrowserLifecycleEvent("Page closed");
    private void OnPageCrashed(object sender, IPage page) => RecordBrowserLifecycleEvent("Page crashed");
    private void OnContextClosed(object sender, IBrowserContext context) => RecordBrowserLifecycleEvent("Browser context closed");
    private void OnBrowserDisconnected(object sender, IBrowser browser) => RecordBrowserLifecycleEvent("Browser disconnected");

    private void StopObservingBrowserLifecycle()
    {
        if (_observedPage != null)
        {
            _observedPage.Close -= OnPageClosed;
            _observedPage.Crash -= OnPageCrashed;
        }
        if (_observedContext != null)
        {
            _observedContext.Close -= OnContextClosed;
        }

        if (_observedBrowser != null)
        {
            _observedBrowser.Disconnected -= OnBrowserDisconnected;
        }

        _observedPage = null;
        _observedContext = null;
        _observedBrowser = null;
        FlushBrowserLifecycleEvents();
    }

    private static string SanitizeFileName(string value) =>
        string.Join("_", (string.IsNullOrWhiteSpace(value) ? "test" : value).Split(Path.GetInvalidFileNameChars()));

    private void FlushBrowserLifecycleEvents()
    {
        while (_browserLifecycleEvents.TryDequeue(out var entry))
        {
            Logging?.WriteLine($"Playwright lifecycle: {entry}");
        }
    }

    /// <summary>
    /// Gets whether each test should start in an isolated context using <see cref="SharedStorageState"/>.
    /// Override to opt in to sharing an authenticated state across otherwise isolated test contexts.
    /// </summary>
    /// <remarks>
    /// The derived test class owns authentication, state lifetime, synchronization, expiry handling, and cleanup.
    /// Storage state can contain credentials and must not be logged or committed. It does not include session storage.
    /// The opt-in disables the persistent browser profile and cannot be combined with a persistent or custom context
    /// override. It does not coordinate other test processes.
    /// After a successful login, a derived class can save <c>await Page.Context.StorageStateAsync()</c> in its own
    /// class-scoped field and return it from <see cref="SharedStorageState"/> for subsequent tests. Clear the field
    /// during class cleanup and serialize or otherwise synchronize concurrent access to that session.
    /// </remarks>
    protected virtual bool UseSharedStorageState => false;

    /// <summary>
    /// Gets the Playwright storage-state JSON to load into a new test context when
    /// <see cref="UseSharedStorageState"/> is enabled. Return null for a clean bootstrap context.
    /// </summary>
    protected virtual string SharedStorageState => null;

    /// <summary>
    /// Creates context options using the configured defaults or, when opted in, a copy with the shared in-memory state.
    /// </summary>
    /// <returns>Options for the new isolated test context.</returns>
    public override BrowserNewContextOptions ContextOptions()
    {
        var defaults = base.ContextOptions();
        if (!UseSharedStorageState)
        {
            var key = AuthStateKey;
            if (string.IsNullOrWhiteSpace(key) || !AuthStateCache.TryGet(key, out var cached))
            {
                return defaults;
            }

            _preloadedAuthKey = key;
            _preloadedAuthCapturedUtc = cached.CapturedUtc;
            _authStateInUse = true;
            return new BrowserNewContextOptions(defaults)
            {
                StorageStatePath = null,
                StorageState = cached.StorageStateJson
            };
        }

        return new BrowserNewContextOptions(defaults)
        {
            StorageStatePath = null,
            StorageState = SharedStorageState
        };
    }

    /// <summary>
    /// Gets the framework auth-state cache key (for example <c>user|app|environment</c>) whose cached state should be
    /// loaded into each new test context. Return null (default) to not preload; <see cref="EnsureAuthenticatedAsync"/>
    /// still works and applies the cached state to the already created context. Ignored when <see cref="UseSharedStorageState"/> is enabled.
    /// </summary>
    protected virtual string AuthStateKey => null;

    private string _preloadedAuthKey;
    private DateTimeOffset _preloadedAuthCapturedUtc;
    private bool _authStateInUse;

    /// <summary>
    /// Ensures the test's browser context is authenticated, logging in at most once per <paramref name="key"/> across
    /// all tests in the run (thread-safe, single-flight) and reusing the captured state afterward.
    /// </summary>
    /// <remarks>
    /// On a cache miss or expiry (<c>AUTH_STATE_TTL_MINUTES</c>) the <paramref name="loginAction"/> runs in this test's context, then
    /// <c>StorageStateAsync()</c> is captured and cached. On a hit the login is skipped and the cached cookies and localStorage are applied
    /// (or were already loaded by <see cref="ContextOptions"/> when <see cref="AuthStateKey"/> is overridden); the caller still navigates to the
    /// page it needs. If the application rejects a cached session, call <see cref="AuthStateCache.Invalidate"/> and run the login directly.
    /// Storage state can contain credentials and is never logged. Playwright storage state excludes sessionStorage; pass
    /// <paramref name="captureSessionStorage"/> to capture the current page's sessionStorage after login and restore it through an
    /// init script (the best effort, single origin, applied on subsequent navigations).
    /// </remarks>
    /// <param name="key">Cache key such as <c>user|app|environment</c>.</param>
    /// <param name="loginAction">The existing login routine, for example <c>LoginMicrosoftAndNavigate</c>.</param>
    /// <param name="captureSessionStorage">Also capture and restore sessionStorage.</param>
    /// <param name="timeToLive">Optional TTL override.</param>
    /// <returns>True when the login action ran; false when cached state was reused.</returns>
    public async Task<bool> EnsureAuthenticatedAsync(
        string key,
        Func<Task> loginAction,
        bool captureSessionStorage = false,
        TimeSpan? timeToLive = null)
    {
        ArgumentNullException.ThrowIfNull(loginAction);
        _authStateInUse = true;

        var result = await AuthStateCache.GetOrCreateAsync(key, async () =>
        {
            await loginAction();
            var storageState = await EffectiveContext.StorageStateAsync();
            var sessionStorage = captureSessionStorage ? await CaptureSessionStorageAsync() : null;
            return new AuthState(storageState, sessionStorage, DateTimeOffset.UtcNow);
        }, timeToLive);

        if (result.Created)
        {
            return true;
        }

        var preloaded = _preloadedAuthKey == key && _preloadedAuthCapturedUtc == result.State.CapturedUtc;
        await ApplyAuthStateAsync(result.State, applyStorage: !preloaded);
        return false;
    }

    private async Task<string> CaptureSessionStorageAsync()
    {
        try
        {
            return await Page.EvaluateAsync<string>(
                "() => JSON.stringify({ origin: location.origin, data: Object.fromEntries(Object.entries(sessionStorage)) })");
        } catch (Exception e)
        {
            Logging?.Info($"Unable to capture sessionStorage: {e.GetType().Name}");
            return null;
        }
    }

    private async Task ApplyAuthStateAsync(AuthState state, bool applyStorage)
    {
        var context = EffectiveContext;
        if (context == null)
        {
            return;
        }

        if (applyStorage)
        {
            using var document = JsonDocument.Parse(state.StorageStateJson);
            var root = document.RootElement;
            if (root.TryGetProperty("cookies", out var cookieElements) && cookieElements.GetArrayLength() > 0)
            {
                var cookies = cookieElements.EnumerateArray().Select(ToCookie).ToList();
                await context.AddCookiesAsync(cookies);
            }

            if (root.TryGetProperty("origins", out var origins))
            {
                foreach (var origin in origins.EnumerateArray())
                {
                    if (!origin.TryGetProperty("localStorage", out var items) || items.GetArrayLength() == 0)
                    {
                        continue;
                    }

                    var data = new Dictionary<string, string>();
                    foreach (var item in items.EnumerateArray())
                    {
                        data[item.GetProperty("name").GetString() ?? string.Empty] = item.GetProperty("value").GetString();
                    }

                    var payload = JsonSerializer.Serialize(new { origin = origin.GetProperty("origin").GetString(), data });
                    await context.AddInitScriptAsync(
                        "(() => { const s = " + payload + "; if (location.origin !== s.origin) return; " +
                        "for (const [k, v] of Object.entries(s.data)) { localStorage.setItem(k, v); } })();");
                }
            }
        }

        if (!string.IsNullOrEmpty(state.SessionStorageJson))
        {
            await context.AddInitScriptAsync(
                "(() => { const s = " + state.SessionStorageJson + "; if (location.origin !== s.origin) return; " +
                "for (const [k, v] of Object.entries(s.data)) { if (sessionStorage.getItem(k) === null) { sessionStorage.setItem(k, v); } } })();");
        }
    }

    private static Microsoft.Playwright.Cookie ToCookie(JsonElement element)
    {
        string Text(string name) => element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        bool Flag(string name) => element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;

        var cookie = new Microsoft.Playwright.Cookie
        {
            Name = Text("name"),
            Value = Text("value"),
            Domain = Text("domain"),
            Path = Text("path"),
            HttpOnly = Flag("httpOnly"),
            Secure = Flag("secure"),
            SameSite = Text("sameSite") switch
            {
                "Strict" => SameSiteAttribute.Strict,
                "None" => SameSiteAttribute.None,
                _ => SameSiteAttribute.Lax
            }
        };
        if (element.TryGetProperty("expires", out var expires) && expires.ValueKind == JsonValueKind.Number && expires.GetDouble() > 0)
        {
            cookie.Expires = (float)expires.GetDouble();
        }

        return cookie;
    }

    /// <summary>
    /// Gets whether test initialization should use the configured persistent browser profile.
    /// Override to require an isolated context for each test.
    /// </summary>
    /// <remarks>
    /// Ignores <c>LAUNCH_PERSISTENT_CONTEXT</c> when <c>SHARE_BROWSER</c> is enabled, so tests use PageTest's pooled per-worker browser.
    /// </remarks>
    protected virtual bool UsePersistentContext => !UseSharedStorageState && !DomainSettings.IS_AGENT && PlaywrightSettings.LAUNCH_PERSISTENT_CONTEXT && !PlaywrightSettings.SHARE_BROWSER;

    /// <summary>
    /// Initializes the test environment before test execution.
    /// </summary>
    /// <returns>A task representing the asynchronous setup operation.</returns>
    [TestInitialize]
    public async Task PlaywrightBaseTestTestInitialize()
    {
        // Initialize logging infrastructure for this test execution
        Logging = new BaseLog([]);
        _ = new TestLogs(new BaseLog(Logging.GetLogEntries()));

        if (UseSharedStorageState && (UsePersistentContext || ContextOverride != null))
        {
            throw new TestException("Shared storage state requires the isolated test context; disable persistent and custom context overrides.");
        }

        // Decide whether to use persistent context (saved profile) or default context (clean slate)
        // Persistent contexts preserve cookies/localStorage between tests but don't work in CI/CD pipelines
        if (UsePersistentContext)
        {
            // Use persistent profile - will close PageTest's default browser and launch our own
            // LaunchPersistentContextAsync will set both Page and BasePage
            await LaunchPersistentContextAsync("");
        } else
        {
            // Use the standard PageTest browser context (isolated, clean state per test)
            BasePage = new PageBase(Page, Logging);
        }

        ObserveBrowserLifecycle();

        // Restore sessionStorage for a context preloaded from the auth cache (storage state excludes it)
        if (_preloadedAuthKey != null && AuthStateCache.TryGet(_preloadedAuthKey, out var preloadedState))
        {
            await ApplyAuthStateAsync(preloadedState, applyStorage: false);
        }

        // Begin Playwright trace recording for debugging failed tests
        await StartTrace();
    }

    /// <summary>
    /// Initializes class-level settings, including shared settings for the test context.
    /// </summary>
    /// <param name="context">The test context containing configuration properties.</param>
    public static void SetPlaywrightSettings(TestContext context)
    {
        PlaywrightSettings.SetPlaywrightSettings(context.Properties);
    }

    /// <summary>
    /// Initializes class-level settings, including shared settings for the test context.
    /// </summary>
    /// <param name="context">The test context containing configuration properties.</param>
    public static void SetDomainSettings(TestContext context)
    {
        DomainSettings.SetDomainSettings(context.Properties);
    }

    /// <summary>
    /// Initializes class-level settings, including shared settings for the test context.
    /// </summary>
    /// <param name="context">The test context containing configuration properties.</param>
    /// <param name="settings">Specifies which API settings to apply.</param>
    public static void SetApiSettings(TestContext context, ApiSettingsToApply settings)
    {
        ApiSettings.SetSharedSettings(context.Properties, settings: settings);
    }

    /// <summary>
    /// Initializes class-level settings, including shared settings for the test context.
    /// </summary>
    /// <param name="context">The test context containing configuration properties.</param>
    /// <param name="settings">Specifies which API settings to apply (default is all settings).</param>
    public static void SetRunsettings(TestContext context, ApiSettingsToApply settings = ApiSettingsToApply.All)
    {
        SetPlaywrightSettings(context);
        SetDomainSettings(context);
        SetApiSettings(context, settings);
    }

    /// <summary>
    /// Flushes observed navigations to a raw artifact file for reporting and coverage analysis.
    /// This method should be called from an [AssemblyCleanup] method in your test class.
    /// </summary>
    public static void FlushObservedNavigations()
    {
        if (!DomainSettings.ENABLE_OBSERVED_NAVIGATION_RECORDER)
        {
            return;
        }

        try
        {
            ObservedNavigationsRecorder.FlushRawArtifact();
        } catch (Exception e)
        {
            Console.WriteLine($"Failed to flush observed navigations: {e.Message}");
        }
    }

    /// <summary>
    /// Attaches any files registered in the test log to the current test result.
    /// </summary>
    private void AttachRegisteredResultFiles()
    {
        var resultFilePaths = Logging.GetResultFilePaths();
        if (resultFilePaths.Count == 0)
        {
            return;
        }

        foreach (var path in resultFilePaths)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                continue;
            }

            try
            {
                TestContext.AddResultFile(path);
            } catch (Exception)
            {
                // ignored
            }
        }

        Logging.ClearResultFilePaths();
    }

    /// <summary>
    /// Launches a persistent browser context using Microsoft Playwright, with specified options such as browser channel, headless mode, and base URL. The method initializes the page object for the first page in the browser context and assigns it to the BasePage class for use in tests.
    /// </summary>
    /// <remarks>
    /// Legacy/slow: every call launches a separate browser process with its own profile (the default PageTest context is still
    /// created and then closed). Prefer the default isolated context (pooled per-worker browser; see <c>SHARE_BROWSER</c>) with <see cref="EnsureAuthenticatedAsync"/>.
    /// A persistent profile needs its own browser process, so it cannot be shared.
    /// </remarks>
    /// <param name="url">The base URL to navigate to.</param>
    /// <param name="browserChannel">The browser channel to use (default: "msedge"). Options: "chrome", "msedge", "firefox", "brave".</param>
    /// <param name="headless">Whether to run in headless mode (default: false).</param>
    /// <param name="customUserDataDir">Optional custom user data directory. If null, creates a unique temporary directory for this test.</param>
    /// <param name="useExistingProfile">If true, uses the default browser profile. If false (default), creates an isolated profile. WARNING: Using existing profile prevents parallel test execution.</param>
    /// <returns></returns>
    public async Task LaunchPersistentContextAsync(
        string url,
        string browserChannel = "msedge",
        bool headless = false,
        string customUserDataDir = null,
        bool useExistingProfile = false)
    {
        // Close the default browser context created by PageTest to avoid having two browsers open
        // PageTest auto-creates a browser on initialization, but we need our own persistent one
        try
        {
            await Context.CloseAsync();
        } catch (Exception)
        {
            // Ignore - context may already be closed or not initialized yet
        }

        if (_persistentContext != null)
        {
            await DisposePersistentContext();
        }

        // Reuse PageTest's per-worker Playwright driver instead of spawning a new driver process for every test
        var playwright = Playwright;

        // Determine where browser profile data (cookies, localStorage, cache) should be stored
        string userDataDir;
        if (customUserDataDir != null)
        {
            // Use explicitly provided directory (for custom profile management)
            userDataDir = customUserDataDir;
        } else if (useExistingProfile)
        {
            // Use the actual installed browser's profile directory
            // WARNING: This prevents parallel test execution due to profile locking!
            userDataDir = GetUserDataDir(browserChannel);
        } else
        {
            // Create a unique temporary isolated profile for this test
            // This is the recommended approach - allows parallel execution and avoids conflicts
            var safeName = SanitizeFileName(TestContext.TestName);
            _tempUserDataDir = Path.Combine(
                Path.GetTempPath(),
                "PlaywrightTests",
                $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N")[..8]}"
            );
            Directory.CreateDirectory(_tempUserDataDir);
            userDataDir = _tempUserDataDir;
        }

        // Configure browser launch options for persistent context
        var options = new BrowserTypeLaunchPersistentContextOptions
        {
            Channel = browserChannel,  // Specific browser: "chrome", "msedge", "firefox", etc.
            Headless = headless,       // Run without visible UI (faster, good for CI/CD)
            BaseURL = url              // Base URL for relative navigations
        };

        // Select the appropriate browser engine based on the requested channel
        var browserType = browserChannel?.ToLower() switch
        {
            "firefox" => playwright.Firefox,
            "webkit" or "safari" => playwright.Webkit,
            _ => playwright.Chromium // Chrome, Edge, Brave all use Chromium engine
        };

        // Launch the browser with the persistent profile/context
        _persistentContext = await browserType.LaunchPersistentContextAsync(userDataDir, options);

        // Chromium usually opens one page, but other engines may not.
        var newPage = _persistentContext.Pages.FirstOrDefault() ?? await _persistentContext.NewPageAsync();

        // Update our BasePage helper to use the persistent context's page
        BasePage = new PageBase(newPage, Logging);

        // Also update PageTest's Page property so existing test code still works
        // We need reflection because PageTest.Page has a private setter
        var pageProperty = typeof(PageTest).GetProperty(nameof(Page));
        if (pageProperty != null)
        {
            pageProperty.SetValue(this, newPage);
        }

        if (_observedPage != null)
        {
            StopObservingBrowserLifecycle();
            ObserveBrowserLifecycle();
        }
    }

    /// <summary>
    /// Navigates to a pre-authenticated login URL using the Resource Owner Password Credentials (ROPC) flow.
    /// This method programmatically generates a login URL with OAuth tokens, bypassing the interactive login UI, and navigates directly to that URL for testing purposes.
    /// </summary>
    /// <param name="url">The base URL for authentication redirection (e.g., the application's login callback endpoint).</param>
    /// <param name="applicationId">The unique application ID for which the session is being established. This identifies the target application in the user session service.</param>
    /// <param name="tokenUri">The token URI endpoint used to obtain session details from the user session service.</param>
    /// <param name="b2c">Optional OAuthB2C configuration containing credentials and policy details. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="options">Optional navigation options for the page.goto call.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task LoginPostAuthRoute(
        string url,
        string applicationId,
        string tokenUri,
        OAuthB2C? b2c = null,
        PageGotoOptions? options = null)
    {
        // Use Resource Owner Password Credentials (ROPC) flow to generate a login URL
        // This bypasses the interactive login UI and uses test credentials programmatically
        // The "20" parameter is the tenant/environment ID
        var (loginUrl, _) = await OAuthToken.GetPostAuthRouteLoginDetailsB2C(url, applicationId, tokenUri, b2c);

        // Navigate directly to the pre-authenticated URL (includes OAuth tokens in URL)
        await Page.Goto(loginUrl, options);
    }

    /// <summary>
    /// Logs into Salesforce using the Resource Owner Password Credentials (ROPC) flow to obtain session cookies, which are then injected into the browser context.
    /// This allows tests to bypass the Salesforce login page and directly access authenticated pages.
    /// </summary>
    /// <param name="url">The URL to navigate to after logging in.</param>
    /// <param name="b2c">Optional OAuthB2C configuration containing credentials and policy details. If null, default settings from AuthenticationSettings are used.</param>
    /// <param name="options">Optional navigation options for the page.goto call.</param>
    /// <param name="salesForceDomainUrl">The Salesforce domain URL to use for setting the cookie domain. If null or empty, the default from SalesForceSettings.SALES_FORCE_BASE_URL is used.</param>
    /// <param name="employerPlaceType">The type of employer place (e.g., Aca or Muw) to use for obtaining the Salesforce session cookies.</param>
    /// <param name="useApiLogin">Whether to use the API login method to obtain Salesforce session cookies. If false, the login page will be used.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task LoginSalesForce(
        string url,
        OAuthB2C b2c = null,
        PageGotoOptions options = null,
        string salesForceDomainUrl = "",
        EmployerPlaceType employerPlaceType = EmployerPlaceType.Aca,
        bool useApiLogin = true
        )
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var navigationUri)
            || (navigationUri.Scheme != Uri.UriSchemeHttps && navigationUri.Scheme != Uri.UriSchemeHttp))
        {
            throw new TestException("Salesforce login URL must be a valid absolute HTTP or HTTPS URL.");
        }

        Uri cookieDomainUri = null;
        string username = null;
        string password = null;
        string automationTotpSecret = null;

        if (useApiLogin)
        {
            var cookieDomain = string.IsNullOrWhiteSpace(salesForceDomainUrl)
                ? SalesForceSettings.SALES_FORCE_BASE_URL
                : salesForceDomainUrl;

            if (!Uri.TryCreate(cookieDomain, UriKind.Absolute, out cookieDomainUri)
                || cookieDomainUri.Scheme != Uri.UriSchemeHttps)
            {
                throw new TestException("Salesforce cookie domain must be configured as a valid absolute HTTPS URL.");
            }
        } else
        {
            b2c ??= SalesForceToken.CreateEmployerPlaceB2CSettings(employerPlaceType);
            username = b2c.UserName;
            password = Encryption.TryDecrypt(b2c.Password);
            automationTotpSecret = SalesForceSettings.SALES_FORCE_TOTP_SECRET;

            if (string.IsNullOrWhiteSpace(username)
                || string.IsNullOrWhiteSpace(password)
                || string.IsNullOrWhiteSpace(automationTotpSecret))
            {
                var errorMessage = new StringBuilder()
                    .AppendLine("Salesforce login configuration is incomplete.");

                if (string.IsNullOrWhiteSpace(username))
                {
                    errorMessage.AppendLine("Username is null or empty. Double Check Salesforce and employer place runsettings.");
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    errorMessage.AppendLine("Password is null or empty. Double Check Salesforce and employer place runsettings.");
                }

                if (string.IsNullOrWhiteSpace(automationTotpSecret))
                {
                    errorMessage.AppendLine("TOTP secret (SALES_FORCE_TOTP_SECRET) is null or empty.")
                        .AppendLine("Ensure that SALES_FORCE_TOTP_SECRET is set in the runsettings file.");
                }

                throw new TestException(errorMessage.ToString());
            }
        }

        if (useApiLogin)
        {
            // Run Steps 1–4 of the SAML flow to obtain the Salesforce sid session cookies.
            var sidCookies = await SalesForceToken.GetSalesforceSidCookies(b2c, employerPlaceType);

            // Inject all Salesforce session cookies into the browser context before navigating.
            // Salesforce uses cookie-based sessions for browser access; injecting sid bypasses the login page.
            var playwrightCookies = sidCookies
                .Select(raw =>
                {
                    var name = raw.Split('=')[0].Trim();
                    var value = raw.Split(';')[0][(name.Length + 1)..].Trim();
                    return new Microsoft.Playwright.Cookie
                    {
                        Name = name,
                        Value = value,
                        Domain = cookieDomainUri!.Host,
                        Path = "/",
                        Secure = true,
                        HttpOnly = true
                    };
                })
                .ToList();

            await Page.Context.AddCookiesAsync(playwrightCookies);
        }

        options ??= new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        };
        if (url != null)
        {
            await Page.Goto(url, options);
        }

        if (!useApiLogin)
        {
            // Salesforce's accessible button name varies by org (for example, "Log In to Sandbox").
            var loginButton = Page.GetByRole(AriaRole.Button, new() { Name = "Log In", Exact = false });
            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" }).FillAsync(username!);
            await loginButton.ClickAsync();
            await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync(password!);
            await loginButton.ClickAsync();

            // Generate the code immediately before entering it to reduce the chance of expiry during login.
            var verificationCode = TotpCodeGenerator.GenerateCode(Encryption.TryDecrypt(automationTotpSecret!));
            try
            {
                await Page.GetByRole(AriaRole.Textbox, new() { Name = "Verification Code" }).FillAsync(verificationCode);
                await Page.GetByRole(AriaRole.Button, new() { Name = "Verify" }).ClickAsync();
                await Page.WaitForAll("Signing you in...", Page.GetByText("Signing you in..."), WaitForSelectorState.Hidden);
            } catch (PlaywrightException e)
            {
                SalesForceToken.TotpErrorMessage(e);
            }
        }
    }

    private static string ResolveScreenshotPrefix(string appUrl)
    {
        if (!Uri.TryCreate(appUrl, UriKind.Absolute, out var uri))
        {
            return "app";
        }

        var rawPrefix = uri.Host.Split('.')[0];
        var sanitizedPrefix = SanitizeScreenshotPrefix(rawPrefix);
        return string.IsNullOrWhiteSpace(sanitizedPrefix) ? "app" : sanitizedPrefix;
    }

    private static string SanitizeScreenshotPrefix(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : new string(value.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
    }

    private static async Task<string> BuildFirewallMessageAsync(string message, string screenshotDetails, string currentUrl)
    {
        var sb = new StringBuilder();
        sb.AppendLine(message);
        sb.AppendLine("Unexpected additional Microsoft sign-in verification screen was displayed.");
        sb.AppendLine($"Current URL: {currentUrl.RedactSensitiveQueryParameters()}");
        sb.AppendLine($"Agent Name: {NetworkMachineInfo.GetAgentName()}");
        sb.AppendLine($"Private IP: {NetworkMachineInfo.GetPrivateIpAddresses()}");
        sb.AppendLine($"Public IP: {await NetworkMachineInfo.GetPublicIpAddressAsync()}");
        sb.AppendLine("Please double-check the on-prem agent firewall rules.");
        sb.Append(screenshotDetails);
        return sb.ToString();
    }

    /// <summary>
    /// Logs into a Microsoft account using the provided credentials and navigates to the specified application URL.
    /// This method handles Microsoft username/password submission and waits to leave the Microsoft login endpoint.
    /// Application landing URL validation is opt-in; consumers remain responsible for application readiness.
    /// It also captures screenshots on failure and provides detailed error messages for troubleshooting.
    /// </summary>
    /// <param name="appUrl">The application URL used to start login. When waitForApplicationUrl is enabled, the landing origin and path
    /// must match (ignoring a trailing slash), as must query and fragment when explicitly supplied.</param>
    /// <param name="username">The username for the Microsoft account.</param>
    /// <param name="password">The password for the Microsoft account.</param>
    /// <param name="microsoftOnlineLoginUrl">The URL of the Microsoft online login page.</param>
    /// <param name="screenshotPrefix">The prefix to use for screenshot filenames.</param>
    /// <param name="usernameField">The locator for the username input field.</param>
    /// <param name="nextButton">The locator for the next button.</param>
    /// <param name="passwordField">The locator for the password input field.</param>
    /// <param name="signInButton">The locator for the sign-in button.</param>
    /// <param name="navigationTimeoutMs">The positive timeout in milliseconds for sign-in submission and the subsequent Microsoft departure
    /// or optional landing wait. No destination DOM wait occurs unless waitForApplicationUrl is true.
    /// Failure diagnostics may take additional time. Consumers must assert application readiness.</param>
    /// <param name="throwErrorForNullUserDetails">If true, the method will throw a TestException when username or password is null.</param>
    /// <param name="checkForNullUrl">If true, the method will check for a null or unexpected URL and navigate to the appUrl if necessary.</param>
    /// <param name="enableLogging">If true, the method will log each step of the login process.</param>
    /// <param name="waitForApplicationUrl">If true, also wait for the configured application landing URL and DOM content.
    /// Defaults to false: leaving Microsoft is not a claim that the application is authenticated or ready.</param>
    /// <returns></returns>
    /// <exception cref="TestException"></exception>
    public async Task LoginMicrosoftAndNavigate(
        string appUrl,
        string username,
        string password,
        string microsoftOnlineLoginUrl = null,
        string screenshotPrefix = null,
        ILocator usernameField = null,
        ILocator nextButton = null,
        ILocator passwordField = null,
        ILocator signInButton = null,
        int navigationTimeoutMs = 10000,
        bool throwErrorForNullUserDetails = true,
        bool checkForNullUrl = true,
        bool enableLogging = true,
        bool waitForApplicationUrl = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(navigationTimeoutMs);
        var targetUri = waitForApplicationUrl ? new Uri(appUrl, UriKind.Absolute) : null;

        void LogStep(string message)
        {
            if (enableLogging)
            {
                Logging.WriteLine(message);
            }
        }

        LogStep("Microsoft login: starting login flow.");

        if (throwErrorForNullUserDetails)
        {
            LogStep("Microsoft login: validating required user credentials.");
            if (username is null || password is null)
            {
                var nullUserDetailsErrorMessage = new StringBuilder();
                nullUserDetailsErrorMessage.AppendLine("Microsoft login cannot start because required user credentials were null.");
                nullUserDetailsErrorMessage.AppendLine($"App URL: {appUrl.RedactSensitiveQueryParameters()}");
                nullUserDetailsErrorMessage.AppendLine($"Username is null: {username is null}");
                nullUserDetailsErrorMessage.AppendLine($"Password is null: {password is null}");
                nullUserDetailsErrorMessage.AppendLine("Verify the credential source (runsettings, environment variables, or secure test configuration) before retrying.");

                throw new TestException(nullUserDetailsErrorMessage.ToString());
            }
        }

        LogStep("Microsoft login: resolving Microsoft online login URL.");
        microsoftOnlineLoginUrl = string.IsNullOrWhiteSpace(microsoftOnlineLoginUrl)
            ? DomainSettings.MICROSOFT_ONLINE_LOGIN_URL
            : microsoftOnlineLoginUrl;

        microsoftOnlineLoginUrl = string.IsNullOrWhiteSpace(microsoftOnlineLoginUrl)
            ? "https://login.microsoftonline.com/"
            : microsoftOnlineLoginUrl;
        var microsoftLoginUri = new Uri(microsoftOnlineLoginUrl, UriKind.Absolute);

        screenshotPrefix = string.IsNullOrWhiteSpace(screenshotPrefix)
            ? ResolveScreenshotPrefix(appUrl)
            : SanitizeScreenshotPrefix(screenshotPrefix);
        if (string.IsNullOrWhiteSpace(screenshotPrefix))
        {
            screenshotPrefix = "app";
        }

        LogStep("Microsoft login: resolving page locators.");

        usernameField ??= BasePage._page.GetByLabel("Enter your email, phone, or Skype.")
            .Or(BasePage._page.GetByRole(AriaRole.Textbox, new() { Name = "Enter your email, phone, or Skype" }))
            .Or(BasePage._page.Locator("input[type='email'][name='loginfmt']"))
            .First;

        nextButton ??= BasePage._page.GetByRole(AriaRole.Button, new() { Name = "Next" })
            .Or(BasePage._page.Locator("input[type='submit'][data-report-event='Signin_Submit']"))
            .First;

        passwordField ??= BasePage._page.GetByLabel("Password")
            .Or(BasePage._page.Locator("input[name='passwd'][type='password']"))
            .First;

        signInButton ??= BasePage._page.GetByRole(AriaRole.Button, new() { Name = "Sign in" })
            .Or(BasePage._page.Locator("input[type='submit'][data-report-event='Signin_Submit'][value='Sign in']"))
            .First;

        if (checkForNullUrl)
        {
            LogStep("Microsoft login: validating current URL context.");
            var currentUrl = BasePage._page.Url;
            var isMissingOrBlankUrl = string.IsNullOrWhiteSpace(currentUrl) ||
                                      currentUrl.Equals("about:blank", StringComparison.OrdinalIgnoreCase);
            var isUnexpectedUrl = !string.IsNullOrWhiteSpace(currentUrl) &&
                                  !currentUrl.StartsWith(appUrl, StringComparison.OrdinalIgnoreCase) &&
                                  !IsMicrosoftLoginUrl(currentUrl);

            if (isMissingOrBlankUrl || isUnexpectedUrl)
            {
                LogStep($"Microsoft login: current URL is invalid for login flow. Navigating to {appUrl.RedactSensitiveQueryParameters()}");
                await BasePage.GotoAsync(appUrl);
            }
        }

        LogStep("Microsoft login: waiting for Microsoft online login URL.");
        await BasePage._page.WaitForURL("Microsoft login: waiting for login endpoint",
            IsMicrosoftLoginUrl, new PageWaitForURLOptions());

        LogStep("Microsoft login: entering username and selecting Next.");
        await usernameField.ClearAndFill(username);
        await nextButton.ClickAsync();

        LogStep("Microsoft login: waiting for password screen.");
        await BasePage._page.Locator("#displayName").WaitForAsync(new LocatorWaitForOptions
        { State = WaitForSelectorState.Visible });

        LogStep("Microsoft login: entering password.");
        await passwordField.ClearAndFill(password);

        var unexpectedSignInVerificationPrompt = BasePage._page
            .GetByRole(AriaRole.Heading, new() { Name = "Approve sign in request" })
            .Or(BasePage._page.GetByRole(AriaRole.Heading, new() { Name = "Verify your identity" }))
            .Or(BasePage._page.GetByText("Approve sign in request"))
            .Or(BasePage._page.GetByText("Verify your identity"))
            .First;

        LogStep("Microsoft login: clicking Sign in (attempt 1).");
        var navigationTimer = Stopwatch.StartNew();
        var submitted = false;

        LogStep(waitForApplicationUrl
            ? "Microsoft login: waiting for application landing URL and DOM readiness."
            : "Microsoft login: waiting to leave the Microsoft login endpoint.");
        while (true)
        {
            if (BasePage._page.IsClosed)
            {
                throw new PlaywrightException("Microsoft login failed because the original page was closed before login completion.");
            }

            if (await IsUnexpectedVerificationDetectedAsync())
            {
                LogStep("Microsoft login: unexpected additional verification detected after sign-in submission.");
                await FailWithScreenshot("UnexpectedSignInVerification", "Unexpected additional sign-in verification screen appeared after clicking Sign in.", true);
            }

            if (!waitForApplicationUrl && !IsMicrosoftLoginUrl(BasePage._page.Url))
            {
                LogStep("Microsoft login: left the Microsoft login endpoint; application readiness is the caller's responsibility.");
                return;
            }

            var remainingMs = navigationTimeoutMs - navigationTimer.Elapsed.TotalMilliseconds;
            if (remainingMs <= 0)
            {
                LogStep("Microsoft login: navigation deadline exceeded; failing.");
                await FailWithScreenshot("SignInNavigationFailure", waitForApplicationUrl
                    ? $"Sign in did not navigate to '{appUrl.RedactSensitiveQueryParameters()}' within {navigationTimeoutMs}ms."
                    : $"Sign in did not leave the Microsoft login endpoint within {navigationTimeoutMs}ms.");
            }

            try
            {
                // Short bounded waits also let us detect verification challenges during delayed redirects.
                var waitOptions = new PageWaitForURLOptions
                {
                    Timeout = (float)Math.Min(remainingMs, 250),
                    WaitUntil = waitForApplicationUrl ? WaitUntilState.DOMContentLoaded : WaitUntilState.Commit
                };
                if (!submitted)
                {
                    await BasePage._page.RunAndWait(
                        action: async () =>
                        {
                            // Check actionability without submitting, then bypass the locator's implicit navigation wait.
                            await signInButton.ClickAsync(new LocatorClickOptions
                            {
                                Timeout = (float)remainingMs,
                                Trial = true
                            });
                            var clickRemainingMs = navigationTimeoutMs - navigationTimer.Elapsed.TotalMilliseconds;
                            if (clickRemainingMs <= 0)
                            {
                                throw new TimeoutException("Sign in actionability checks exhausted the navigation deadline.");
                            }

                            var bounds = await signInButton.BoundingBoxAsync(new LocatorBoundingBoxOptions
                            {
                                Timeout = (float)clickRemainingMs
                            });
                            if (bounds is null)
                            {
                                throw new PlaywrightException("Microsoft login could not submit Sign in because the button was no longer visible after actionability checks.");
                            }

                            if (navigationTimer.Elapsed.TotalMilliseconds >= navigationTimeoutMs)
                            {
                                throw new TimeoutException("Sign in positioning exhausted the navigation deadline.");
                            }

                            await BasePage._page.Mouse.ClickAsync(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
                            submitted = true;
                            // The click and URL slices share one deadline.
                            var waitRemainingMs = navigationTimeoutMs - navigationTimer.Elapsed.TotalMilliseconds;
                            if (waitRemainingMs <= 0)
                            {
                                throw new TimeoutException("Sign in submission exhausted the navigation deadline.");
                            }

                            waitOptions.Timeout = (float)Math.Min(waitRemainingMs, 250);
                        },
                        urlPredicate: IsLoginCompleteUrl,
                        options: waitOptions,
                        description: "Microsoft login: submitting Sign in and observing navigation");
                } else
                {
                    await BasePage._page.WaitForURL("Microsoft login: observing navigation",
                        IsLoginCompleteUrl, waitOptions);
                }

                if (waitForApplicationUrl && IsApplicationLandingUrl(BasePage._page.Url))
                {
                    LogStep("Microsoft login: login flow completed.");
                    return;
                }
            } catch (TimeoutException)
            {
                if (!submitted)
                {
                    await FailWithScreenshot("SignInNavigationFailure", $"Sign in submission did not complete within {navigationTimeoutMs}ms.");
                }

                // Retry until the deadline while continuing to check for Microsoft verification prompts.
            }
        }

        async Task FailWithScreenshot(string fileSuffix, string message, bool includeFirewallDetails = false)
        {
            var path = Path.Combine(Helper.GetScreenshotPath(), $"{screenshotPrefix}_{fileSuffix}_{DateTime.Now:yyyyMMddHHmmss}.png");
            var screenshotDetails = $"Screenshot: {path}";

            try
            {
                await BasePage._page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = path,
                    FullPage = true,
                    Timeout = Math.Min(navigationTimeoutMs, 5000)
                });
            } catch (Exception ex)
            {
                screenshotDetails = $"Screenshot capture failed: {ex.Message}";
            }

            if (includeFirewallDetails)
            {
                throw new TestException(await BuildFirewallMessageAsync(message, screenshotDetails, BasePage._page.Url));
            }

            throw new TestException($"{message} {screenshotDetails}");
        }

        bool IsApplicationLandingUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var currentUri) &&
                   currentUri.Scheme.Equals(targetUri.Scheme, StringComparison.OrdinalIgnoreCase) &&
                   currentUri.Authority.Equals(targetUri.Authority, StringComparison.OrdinalIgnoreCase) &&
                   currentUri.AbsolutePath.TrimEnd('/').Equals(targetUri.AbsolutePath.TrimEnd('/'), StringComparison.Ordinal) &&
                   (string.IsNullOrEmpty(targetUri.Query) || currentUri.Query == targetUri.Query) &&
                   (string.IsNullOrEmpty(targetUri.Fragment) || currentUri.Fragment == targetUri.Fragment);
        }

        bool IsLoginCompleteUrl(string url) =>
            waitForApplicationUrl ? IsApplicationLandingUrl(url) : !IsMicrosoftLoginUrl(url);

        bool IsMicrosoftLoginUrl(string url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var currentUri) &&
            currentUri.Scheme.Equals(microsoftLoginUri.Scheme, StringComparison.OrdinalIgnoreCase) &&
            currentUri.Authority.Equals(microsoftLoginUri.Authority, StringComparison.OrdinalIgnoreCase);

        async Task<bool> IsUnexpectedVerificationDetectedAsync()
        {
            if (IsMicrosoftLoginUrl(BasePage._page.Url))
            {
                return await unexpectedSignInVerificationPrompt.IsVisibleAsync();
            }

            return false;
        }
    }

    /// <summary>
    /// Verifies a boolean value and returns an assertion result.
    /// </summary>
    /// <param name="value">The boolean value to verify.</param>
    /// <returns>An assertion object for boolean verification.</returns>
    public IAssertionsBool Verify(bool value) => Domain.Assertions.Assertions.Verify(value, new BaseLog(Logging.GetLogEntries()));

    /// <summary>
    /// Verifies a single string by comparing it to an empty string.
    /// </summary>
    /// <param name="actual">The string value to verify.</param>
    /// <returns>An assertion object for string verification.</returns>
    public IAssertionsStrings Verify(string actual) => Domain.Assertions.Assertions.Verify(actual, new BaseLog(Logging.GetLogEntries()));

    /// <summary>
    /// Verifies a single integer by comparing it to zero.
    /// </summary>
    /// <param name="actual">The integer value to verify.</param>
    /// <returns>An assertion object for integer verification.</returns>
    public IAssertionsIntegers Verify(int actual) => Domain.Assertions.Assertions.Verify(actual, new BaseLog(Logging.GetLogEntries()));

    /// <summary>
    /// Verifies a collection of lists of strings by comparing it to an empty list.
    /// </summary>
    /// <param name="actual">The collection of lists to verify.</param>
    /// <returns>An assertion object for collection verification.</returns>
    public IAssertionsCollections Verify(List<List<string>> actual) => Domain.Assertions.Assertions.Verify(actual, new BaseLog(Logging.GetLogEntries()));

    /// <summary>
    /// Verifies a list of strings by comparing it to an empty list.
    /// </summary>
    /// <param name="actual">The list of strings to verify.</param>
    /// <returns>An assertion object for list verification.</returns>
    public IAssertionsLists Verify(List<string> actual) => Domain.Assertions.Assertions.Verify(actual, new BaseLog(Logging.GetLogEntries()));

    /// <summary>
    /// Verifies a dynamic object by comparing it to an empty string.
    /// </summary>
    /// <param name="actual">The dynamic object to verify.</param>
    /// <returns>An assertion object for object verification.</returns>
    public IAssertionsObjects Verify(dynamic actual) => Domain.Assertions.Assertions.Verify(actual, new BaseLog(Logging.GetLogEntries()));

    /// <summary>
    /// Verifies an HTTP status code and returns an assertion result.
    /// </summary>
    /// <param name="actual">The HTTP status code to verify.</param>
    /// <returns>An assertion object for status code verification.</returns>
    public IAssertionsStatusCodes Verify(HttpStatusCode actual) => Domain.Assertions.Assertions.Verify(actual, new BaseLog(Logging.GetLogEntries()));

    /// <summary>
    /// Gets the browser context to override the default context. <br/>
    /// <b>Inheritors may override this property to supply a custom context they own and dispose themselves:</b>
    /// <code>
    /// protected override IBrowserContext ContextOverride =&gt; _myContext;
    /// </code>
    /// </summary>
    protected virtual IBrowserContext ContextOverride => null;

    /// <summary>
    /// Gets the effective browser context, using <see cref="ContextOverride"/> if set, then <see cref="_persistentContext"/> if available, otherwise uses the default <see cref="ContextTest.Context"/>.
    /// </summary>
    protected IBrowserContext EffectiveContext => ContextOverride ?? _persistentContext ?? Context;

    /// <summary>
    /// Gets whether tracing is disabled by the <c>TRACE_MODE</c> setting (<c>off</c>).
    /// </summary>
    private static bool TracingDisabled => string.Equals(PlaywrightSettings.TRACE_MODE, "off", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Gets whether traces are only kept for failed tests (<c>TRACE_MODE=retain-on-failure</c>).
    /// </summary>
    private static bool TraceRetainOnFailure => string.Equals(PlaywrightSettings.TRACE_MODE, "retain-on-failure", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Stops a running trace without saving it.
    /// </summary>
    private async Task DiscardTrace()
    {
        try
        {
            var context = EffectiveContext;
            if (context != null)
            {
                await context.Tracing.StopAsync();
            }
        } catch
        {
            // ignored - discarding is the best effort
        }
        _traceIsRunning = false;
    }

    /// <summary>
    /// Starts Playwright tracing if it is not already running.
    /// </summary>
    /// <returns>A task representing the asynchronous tracing start operation.</returns>
    private async Task StartTrace()
    {
        // Use the active context: custom override > persistent context > default PageTest context
        var context = EffectiveContext;
        if (context != null && !TracingDisabled)
        {
            if (_traceIsRunning)
            {
                try
                {
                    await context.Tracing.StopAsync();
                } catch
                {
                    // Ignore - trace may not have been running despite flag state
                }
                _traceIsRunning = false;
            }

            // Start recording trace with full fidelity for debugging
            await context.Tracing.StartAsync(new TracingStartOptions
            {
                Title = TestContext.TestName,  // Identifies this test in trace viewer
                Screenshots = true,            // Capture screenshots of each action
                Snapshots = true,              // Capture full DOM snapshots for time-travel debugging
                Sources = true                 // Include source code in trace for context
            });
            _traceIsRunning = true;
        }
    }

    /// <summary>
    /// Stops Playwright tracing and saves the trace file to the artifacts directory.
    /// </summary>
    /// <returns>A task representing the asynchronous tracing stop operation.</returns>
    private async Task StopTrace()
    {
        string path = null;
        try
        {
            var context = EffectiveContext;
            if (context == null)
            {
                _traceIsRunning = false;
                Logging.Info("Unable to save Playwright trace: no browser context is available.");
                return;
            }

            var directory = Helper.GetTracePath();
            var name = SanitizeFileName(TestContext.TestName);
            path = Path.Combine(directory, $"{name}_{DateTime.Now:yyyy_MM_dd_HH_mm_ss}_{Guid.NewGuid():N}.zip");

            await context.Tracing.StopAsync(new TracingStopOptions { Path = path });
            _traceIsRunning = false;
            if (!File.Exists(path) || new FileInfo(path).Length == 0)
            {
                Logging.Info($"Playwright did not create a non-empty trace file at {path}.");
                return;
            }

            var traceInformation = new StringBuilder();
            traceInformation.AppendLine("####################################################");
            traceInformation.AppendLine("Trace Information");
            traceInformation.AppendLine($"Stopping Trace for Test: {TestContext.TestName}");
            traceInformation.AppendLine($"Trace Created at {path}");
            traceInformation.AppendLine("Load the trace at https://trace.playwright.dev/");
            traceInformation.AppendLine("More information here https://playwright.dev/dotnet/docs/trace-viewer");
            traceInformation.AppendLine("####################################################");
            Logging.WriteLine(traceInformation.ToString());
            try
            {
                TestContext.AddResultFile(path);
                Logging.Info("Trace Added To Artifacts Page");
            } catch (Exception e)
            {
                Logging.Info($"Trace was saved at {path}, but could not be attached to the test result: {e}");
            }
        } catch (PlaywrightException e) when (e.Message.Contains("has been closed", StringComparison.OrdinalIgnoreCase))
        {
            _traceIsRunning = false;
            Logging.Info($"Unable to save Playwright trace{(path == null ? "" : $" to {path}")}: the page, browser context, or browser " +
                "was closed before cleanup. Review the preceding 'Playwright lifecycle' entries.");
        } catch (Exception e)
        {
            Logging.Info($"Unable to save Playwright trace{(path == null ? "" : $" to {path}")}: {e}");
        }
    }

    /// <summary>
    /// Captures a screenshot of the current page and saves it to a predefined path.
    /// </summary>
    /// <returns>A task representing the asynchronous screenshot operation.</returns>
    private async Task TakeScreenshot()
    {
        if (Page.IsClosed)
        {
            Logging.Info("Skipping screenshot capture because page is not available or already closed.");
            return;
        }

        var path = Path.Combine(Helper.GetScreenshotPath(),
            $"screenshot_{SanitizeFileName(TestContext.TestName)}_{DateTimeOffset.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..8]}.png");

        try
        {
            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = path,
                FullPage = true,
            });
        } catch (Exception e)
        {
            Logging.Info($"Unable to capture screenshot: {e.Message}");
            return;
        }

        try
        {
            TestContext.AddResultFile(path);
        } catch (Exception)
        {
            // ignored
        }

        Logging.WriteLine($"On Page: {Page.Url.RedactSensitiveQueryParameters()}");
        Logging.WriteLine($"Created Screenshot {path}");
    }

    /// <summary>
    /// Gets the default user data directory for the specified browser channel.
    /// </summary>
    /// <param name="browserChannel">The browser channel (e.g., "chrome", "msedge", "firefox", "brave").</param>
    /// <returns>The default user data directory path for the specified browser.</returns>
    private static string GetUserDataDir(string browserChannel)
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        return browserChannel?.ToLower() switch
        {
            "chrome" or "chromium" => Path.Combine(localAppData, "Google", "Chrome", "User Data"),
            "msedge" or "edge" => Path.Combine(localAppData, "Microsoft", "Edge", "User Data"),
            "firefox" => Path.Combine(appData, "Mozilla", "Firefox", "Profiles"),
            _ => Path.Combine(localAppData, "Microsoft", "Edge", "User Data") // Default to Edge
        };
    }

    /// <summary>
    /// Disposes of the persistent browser context and related resources if they were used during the test. This includes closing the browser context, disposing of the Playwright instance, and cleaning up any temporary user data directories created for isolated profiles. Errors during cleanup are logged but do not cause test failures. This method is called from the test cleanup routine to ensure proper resource management after tests that utilize a persistent context.
    /// </summary>
    /// <returns>A task representing the asynchronous disposal operation.</returns>
    private async Task DisposePersistentContext()
    {
        // Close and dispose persistent context if it was used during this test
        // (only applies when LaunchPersistentContextAsync was called)
        if (_persistentContext != null)
        {
            try
            {
                await _persistentContext.CloseAsync();
                _persistentContext = null;
            } catch (Exception e)
            {
                // Don't fail cleanup if context close fails - log and continue
                Console.WriteLine($"Error closing persistent context: {e.Message}");
            }
        }

        // Dispose the Playwright instance created during LaunchPersistentContextAsync
        if (_playwrightInstance != null)
        {
            try
            {
                _playwrightInstance.Dispose();
                _playwrightInstance = null;
            } catch (Exception e)
            {
                // Don't fail cleanup if dispose fails - log and continue
                Console.WriteLine($"Error disposing Playwright instance: {e.Message}");
            }
        }

        // Remove temporary user data directory created for isolated test execution
        if (!string.IsNullOrEmpty(_tempUserDataDir) && Directory.Exists(_tempUserDataDir))
        {
            try
            {
                // Brief delay to ensure browser has fully released all file locks.
                // Use shared timeout helpers so waits are standardized across the framework.
                await ApplicationTimeouts.Fast.WaitForCustomTaskAsync();
                Directory.Delete(_tempUserDataDir, recursive: true);
                _tempUserDataDir = null;
            } catch (Exception e)
            {
                // Directory may still be locked - not critical if cleanup fails
                Console.WriteLine($"Error cleaning up temp user data directory: {e.Message}");
            }
        }
    }

    /// <summary>
    /// Runs test cleanup logic, sets test case status, handles logging, tracing, and error reporting.
    /// Preserves an existing test failure instead of adding a duplicate cleanup exception.
    /// </summary>
    /// <returns>A task representing the asynchronous cleanup operation.</returns>
    /// <exception cref="TestException">Thrown if logged errors fail an otherwise passing test or the test outcome is invalid.</exception>
    private async Task RunTestCleanup()
    {
        UnitTestOutcome testResult;
        try
        {
            testResult = TestContext.CurrentTestOutcome;
        } catch (Exception e)
        {
            testResult = UnitTestOutcome.Failed;
            var errorMessage = new ErrorMessage($"\r\nTest Context was not properly set {e}");
            Logging.Error(errorMessage);
        }

        if (_traceIsRunning)
        {
            var saveTrace = testResult != UnitTestOutcome.Passed || Logging.ErrorCount > 0 || Logging.FailCount > 0 ||
                            (TraceOnPass && !TraceRetainOnFailure);
            if (saveTrace)
            {
                await StopTrace();
            } else
            {
                await DiscardTrace();
            }
        }

        // Cached/shared auth state is stored outside the page and its context is discarded per test.
        if (!_authStateInUse && !UseSharedStorageState && Page is { IsClosed: false })
        {
            try
            {
                await Page.ClearLocalStorage();
            } catch
            {
                // ignored
            }
        }

        TestOutcomes testOutcome;
        switch (testResult)
        {
            case UnitTestOutcome.Inconclusive:
                {
                    await Logging.DisposeBaseLogAsync();
                    Assert.Inconclusive();
                    return;
                }

            case UnitTestOutcome.InProgress:
            case UnitTestOutcome.Aborted:
                {
                    var errorMessage = new ErrorMessage("\r\nTest Aborted");
                    Logging.Error(errorMessage);
                    testOutcome = TestOutcomes.Fail;
                    break;
                }
            case UnitTestOutcome.Passed:
                {
                    if (Logging.ErrorCount == 0 && Logging.FailCount == 0)
                    {
                        testOutcome = TestOutcomes.Pass;
                        break;
                    }
                    testOutcome = TestOutcomes.Fail;
                    break;
                }
            case UnitTestOutcome.Unknown:
            case UnitTestOutcome.Timeout:
            case UnitTestOutcome.NotRunnable:
            case UnitTestOutcome.Failed:
            case UnitTestOutcome.Error:
            case UnitTestOutcome.NotFound:
                {
                    testOutcome = TestOutcomes.Fail;
                    break;
                }
            default:
                {
                    try
                    {
                        var errorMessage = new ErrorMessage("\r\n Test Failed due to unexpected error. UnitTestOutcome was NOT set");
                        Logging.Error(errorMessage);
                    } catch (Exception e)
                    {
                        Logging.Error($"\r\n Test Failed due to unexpected error - \r\n {e}");
                    }
                    testOutcome = TestOutcomes.Fail;
                    break;
                }
        }

        if (testOutcome != TestOutcomes.Fail)
        {
            await Logging.DisposeBaseLogAsync();
            return;
        }

        await TakeScreenshot();

        var baseLogErrors = Logging.LogEntries.Where(x => x.LogLevel is LogLevel.Fail or LogLevel.Error).ToList();
        var errors = new StringBuilder();

        baseLogErrors
            .ForEach(logError =>
            {
                if (logError.Error is null)
                {
                    // Handle case where Error object is null
                    if (!logError.Message.IsNullOrEmpty())
                    {
                        errors.AppendLine(logError.Message);
                    }
                } else if (logError.Message.IsNullOrEmpty())
                {
                    errors.AppendLine(logError.Error.FailureReason);
                } else
                {
                    errors.AppendLine($"{logError.Error.FailureReason} for '{logError.Message}'");
                }
            });
        var testName = TestContext.TestName;
        var currentlyRunningMethod = FindRunningTestMethod(testName, TestContext.FullyQualifiedTestClassName);

        if (currentlyRunningMethod is not null)
        {
            // Trying to find a custom Fail Tag as Text
            var expectedFailTag = currentlyRunningMethod
                .CustomAttributes
                .Any(x => x.ConstructorArguments.Any(y => string.Equals(y.Value?.ToString(), "fail", StringComparison.OrdinalIgnoreCase)));

            foreach (var customAttributeData in currentlyRunningMethod.CustomAttributes)
            {
                foreach (var customAttributeTypedArgument in customAttributeData.ConstructorArguments)
                {
                    if (!customAttributeTypedArgument.ArgumentType.Name.Equals("TestTrait[]"))
                    {
                        continue;
                    }

                    try
                    {
                        var values = (IList<CustomAttributeTypedArgument>)customAttributeTypedArgument.Value;

                        if (values == null)
                        {
                            continue;
                        }

                        values.ForEach(value =>
                        {
                            if (value.Value is null)
                            {
                                return;
                            }

                            if (value.Value.ToString()!.Equals("999"))
                            {
                                expectedFailTag = true;
                            }
                        });
                    } catch (Exception)
                    {
                        // Unable to find tag
                    }
                }
            }

            if (expectedFailTag)
            {
                Logging.WriteLine("TEST FAILED - but Expected To Fail via Test Case Fail Tag. So PASSING the test.");
                await Logging.DisposeBaseLogAsync();
                return;
            }
        }

        await Logging.DisposeBaseLogAsync();
        if (testResult is UnitTestOutcome.Failed or UnitTestOutcome.Error or UnitTestOutcome.Timeout or UnitTestOutcome.Aborted)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(errors.ToString()))
        {
            errors.Append($"Test '{testName}' ended with outcome '{testResult}'. " +
                "No additional failure details were recorded in the framework log. See the test result and attached artifacts.");
        }

        throw new TestException(errors.ToString());
    }

    private MethodInfo FindRunningTestMethod(string testName, string className)
    {
        if (string.IsNullOrWhiteSpace(testName))
        {
            return null;
        }

        var type = GetType();
        if (!string.IsNullOrWhiteSpace(className) && type.FullName != className)
        {
            type = type.Assembly.GetType(className);
        }

        return type?.GetMethods().FirstOrDefault(m => m.Name == testName);
    }
}