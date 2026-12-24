// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Selenium.Tests.Setup;

/// <summary>
/// Provides a base class for Selenium-based automated tests, offering common setup and utility functionality for
/// test classes that interact with web browsers.
/// </summary>
/// <remarks>Inherit from this class to implement test cases that use Selenium WebDriver for browser
/// automation. This class is intended to be used with the MSTest framework and should be decorated with appropriate
/// test attributes in derived classes.</remarks>
[TestClass]
public class SeleniumBaseTest : SeleniumBase
{
    /// <summary>
    /// Cleans up resources and test results after all tests in the assembly have run.
    /// </summary>
    [AssemblyCleanup]
    public static void AssemblyCleanup()
    {
        try
        {
            TestAssemblyBaseInstance.DeleteOldTestResults();
            TestAssemblyBaseInstance.CleanupAssembly();
        } catch (Exception e)
        {
            TestAssemblyBaseInstance.WriteEvent(LogEventType.Exception, $"{e}");
            throw;
        }
    }

    /// <summary>
    /// Initializes test settings and the test assembly before any tests in the assembly run.
    /// </summary>
    /// <param name="context">The test context for the assembly.</param>
    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext context)
    {
        try
        {
            SeleniumSettingsInstance = SetRunsettings(context);

            // ═══════════════════════════════════════════════════════════════════════════════════════════════
            // IMPORTANT: FRAMEWORK TESTING SETUP - NOT FOR CONSUMER USE
            // ═══════════════════════════════════════════════════════════════════════════════════════════════
            // 
            // This manual setup using FrameworkTestingSettings is ONLY required for framework internal testing.
            // This is to mimic the settings that consumer teams will have in their .runsettings files,
            // Which are populated from your teams variable groups / templates.
            //
            FrameworkTestingSettings.SetFrameworkTestingSettings(context.Properties);
            // This allows us to use the same settings access patterns in our internal tests as our consumers,
            // and ensures that any changes to settings keys or expected values are validated against real test runs.
            // ═══════════════════════════════════════════════════════════════════════════════════════════════

            SeleniumSettings.SELENIUM_TEST_TYPE = AutomationTestTypes.WEB;
            TestAssemblyBaseInstance = TestAssemblyBase.Instance;
            SeleniumSettingsInstance.Driver = TestAssemblyBaseInstance.InitializeWebDriverInstance(SeleniumSettingsInstance);
            TestAssemblyBaseInstance.AssemblyInitialized = true;
        } catch (Exception ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"{ex}");
            throw;
        }
    }

    /// <summary>
    /// Cleans up after each test, asserting no errors or exceptions occurred and compiling reports if enabled.
    /// </summary>
    [TestCleanup]
    public void TestCleanup()
    {
        try
        {
            PostTestCleanup();
            Sa.AssertNoErrorsOrExceptions();
        } catch (Exception ex)
        {
            this.WriteEvent(LogEventType.Exception, $"{ex}");
            throw;
        } finally
        {
            var ts = DateTime.Now.Subtract(TestStartTime).Duration();

            this.WriteEvent(LogEventType.Information, $@"Test case execution completed in {ts:hh\:mm\:ss\.fff} (hh:mm:ss.fff)", false);

            if (UseReportingEngine)
            {
                ReportEngine?.CompileSummaryReport();
            }
        }
    }

    /// <summary>
    /// Initializes test settings and assertions before each test.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        TestAssemblyBaseInstance = TestAssemblyBase.Instance;

        // If AssemblyInitialize already opened a healthy browser, reuse it and skip driver creation entirely.
        // WindowHandles will throw if the session is dead, so catching any exception means the driver is unusable.
        if (SeleniumSettingsInstance.Driver is not null)
        {
            try
            {
                _ = SeleniumSettingsInstance.Driver.WindowHandles;
                Console.WriteLine("[TestInitialize] Reusing healthy WebDriver session from AssemblyInitialize.");
            } catch (Exception probeEx)
            {
                Console.WriteLine($"[TestInitialize] Existing driver session is unhealthy ({probeEx.GetType().Name}: {probeEx.Message}); will reinitialize.");
                SeleniumSettingsInstance.Driver = null;
            }
        }

        const int maxRetries = 3;
        Exception lastException = null;
        // Only enter the retry loop if no healthy driver is already available.
        // Transient failures (e.g., port conflicts or driver startup timeouts) are retried after a 3-second delay.
        if (SeleniumSettingsInstance.Driver is null)
        {
            for (var attempt = 1; attempt <= maxRetries; attempt++)
            {
                // If a stale browser instance is still open from a previous failed attempt, quit it before retrying.
                if (SeleniumSettingsInstance.Driver is not null)
                {
                    Console.WriteLine($"[TestInitialize] Closing stale browser before attempt {attempt}.");
                    try
                    {
                        SeleniumSettingsInstance.Driver.Quit();
                    } catch (Exception quitEx)
                    {
                        Console.WriteLine($"[TestInitialize] Non-fatal error while quitting stale driver: {quitEx.GetType().Name}: {quitEx.Message}");
                    }

                    SeleniumSettingsInstance.Driver = null;
                }

                try
                {
                    SeleniumSettingsInstance.Driver = TestAssemblyBaseInstance.InitializeWebDriverInstance(SeleniumSettingsInstance);
                    TestAssemblyBaseInstance.AssemblyInitialized = true;
                    Console.WriteLine($"[SeleniumBaseTest] WebDriver initialized on attempt {attempt}.");
                    break;
                } catch (Exception ex)
                {
                    lastException = ex;
                    Console.WriteLine($"[TestInitialize] Browser session attempt {attempt}/{maxRetries} failed: {ex.GetType().Name}: {ex.Message}");
                    if (attempt < maxRetries)
                    {
                        Console.WriteLine("  Retrying in 3 seconds...");
                        ApplicationTimeouts.MediumFast.WaitForCustomTaskAsync().GetAwaiter().GetResult();
                    }
                }
            }
        }

        // Mirror driver onto TestAssemblyBaseInstance.WebDriver if not already set by InitializeWebDriverInstance.
        if (TestAssemblyBaseInstance.WebDriver is null && SeleniumSettingsInstance.Driver is not null)
        {
            TestAssemblyBaseInstance.WebDriver = SeleniumSettingsInstance.Driver;
        }

        if (SeleniumSettingsInstance.Driver is null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[SeleniumBaseTest] WebDriver is null after all retry attempts.");
            if (lastException is not null)
            {
                sb.AppendLine($"  Last exception: {lastException.GetType().FullName}: {lastException.Message}");
            }

            sb.AppendLine("Verify that settings.runsettings contains the required Selenium parameters.");
            sb.AppendLine("Common causes:");
            sb.AppendLine("  1. settings.runsettings is not selected in Test > Configure Run Settings.");
            sb.AppendLine("  2. SELENIUM_BROWSER_TYPE or SELENIUM_DRIVER_TYPE is missing or misspelled.");
            sb.AppendLine("  3. The WebDriver executable (e.g., chromedriver) is not on PATH or is the wrong version.");
            if (lastException is not null)
            {
                sb.AppendLine($"  4. InitializeWebDriverInstance threw: {lastException}");
            }

            Console.WriteLine(sb.ToString());
            throw new InvalidOperationException(sb.ToString(), lastException);
        }

        try
        {
            InitializeSeleniumBase(SeleniumSettingsInstance);
            Sa = SoftAssertions;
            InitializeTest();
        } catch (Exception ex)
        {
            this.WriteEvent(LogEventType.Exception, $"{ex}");
            AutomationBaseCleanup();
            throw;
        }
    }

    /// <summary>
    /// Gets the Selenium locator for available page links.
    /// </summary>
    public static By AvailablePagesLinksBy => By.CssSelector("ul > li > a");

    /// <summary>
    /// Gets the Selenium locator for filtered available page links.
    /// </summary>
    public static By AvailablePagesFilteredLinksBy => By.CssSelector(
        "ul > li > a:not([href$='html5Page.html'],[href$='iframeWithAlert.html'],[href$='pageWithOnLoad.html'],[href$='slowLoadingAlert.html'])");

    /// <summary>
    /// Gets or sets the soft assertions instance for the test run.
    /// </summary>
    public static SoftAssertions Sa { get; set; }

    /// <summary>
    /// Gets or sets the test credentials for authentication.
    /// </summary>
    public Credentials TestCredentials { get; set; }

    /// <summary>
    /// Gets or sets the test settings instance for the test run.
    /// </summary>
    internal static SeleniumSettings SeleniumSettingsInstance;

    /// <summary>
    /// Gets the framework tests view for the current test.
    /// </summary>
    public FrameworkTestsView FrameworkTestsView => CreatePageView<FrameworkTestsView>();

    /// <summary>
    /// Gets or sets the window handle to close after the test.
    /// </summary>
    public string HandleToClose;

    /// <summary>
    /// Initializes the test with the specified settings, handling authentication and browser zoom as needed.
    /// </summary>
    private void InitializeTest()
    {
        var properties = TestContext.Properties;

        TestPropertyValues
            .ForEach(field =>
            {
                var contextValue = properties.TryGetValue(field, out var tValue) ? tValue!.ToString() : null;

                switch (field)
                {
                    case nameof(TestProperties.AuthenticationRequired) when contextValue.StringToBoolean():
                        TestCredentials = new Credentials("admin", "admin");
                        break;
                    case nameof(TestProperties.ChangeZoomLevel):
                        if (!contextValue.IsNullOrEmpty())
                        {
                            SeleniumBaseInstance.ChangeBrowserZoom(contextValue!);
                        }

                        break;
                }
            });
    }

    /// <summary>
    /// Performs post-test cleanup, including alert handling, browser state reset, and log printing.
    /// </summary>
    private void PostTestCleanup()
    {
        if (SeleniumBaseInstance.AlertIsVisible())
        {
            SeleniumBaseInstance.CloseBrowserAlert();
        }

        WebDriver?.ResetInputState();

        TestPropertyValues
            .ForEach(field =>
            {
                var contextValue = TestContext.Properties.TryGetValue(field, out var tValue)
                    ? tValue!.ToString()
                    : null;

                switch (field)
                {
                    case TestProperties.AuthenticationRequired when contextValue.StringToBoolean():
                        TestCredentials = null;
                        return;
                    case TestProperties.ChangeZoomLevel:
                        if (!contextValue.IsNullOrEmpty())
                        {
                            SeleniumBaseInstance.ChangeBrowserZoom();
                        }

                        break;
                    case TestProperties.PrintBrowserLogs when contextValue.StringToBoolean():
                        var logTypes = new[] { BrowserLogTypes.Browser, BrowserLogTypes.Performance };
                        SeleniumBaseInstance.PrintDriverLogsToConsole(WebDriver.Manage().Logs,
                            logTypes);
                        return;
                }
            });

        if (WebDriver is not null)
        {
            ResetBrowser();
        }
    }

    /// <summary>
    /// Resets the browser state after a test, closing extra windows and maximizing the main window.
    /// </summary>
    private void ResetBrowser()
    {
        var handles = WebDriver.WindowHandles;

        if (handles.Count is 1)
        {
            return;
        }

        var primary = handles.First();

        handles
            .Skip(1)
            .ForEach(handle =>
            {
                // Re-check live handles before closing — if the window already closed
                // itself during the test it will no longer appear in WindowHandles,
                // and calling Close() on a stale handle blocks for 20 seconds in Edge.
                if (!WebDriver.WindowHandles.Contains(handle))
                {
                    return;
                }

                try
                {
                    WebDriver.SwitchTo().Window(handle).Close();
                } catch (WebDriverException)
                {
                    // Closed between the check and the Close() call — safe to ignore.
                }
            });

        WebDriver.SwitchTo().Window(primary);
        WebDriver.Manage().Window.Maximize();
    }

    /// <summary>
    /// Gets the list of test property values used for test configuration.
    /// </summary>
    private static List<string> TestPropertyValues =>
    [
        TestProperties.AuthenticationRequired,
        TestProperties.ChangeZoomLevel,
        TestProperties.PrintBrowserLogs
    ];
}