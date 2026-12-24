using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Runtime.InteropServices;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Base;

/// <summary>
/// automation base class
/// </summary>
public abstract class SeleniumBase
{
    /// <summary>
    /// Sets Selenium-specific settings for the automation framework based on the provided test context.
    /// </summary>
    /// <param name="context"></param>
    public static SeleniumSettings SetRunsettings(TestContext context)
    {
        SetDomainSettings(context);
        return SetSeleniumSettings(context);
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
    /// Sets Selenium-specific settings for the automation framework based on the provided test context.
    /// </summary>
    /// <param name="context"></param>
    public static SeleniumSettings SetSeleniumSettings(TestContext context)
    {
        return SeleniumSettings.SetSeleniumSettings(context);
    }

    /// <summary>
    /// automation base cleanup
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    protected void AutomationBaseCleanup()
    {
        switch (AutomationTestType)
        {
            case AutomationTestTypes.API:
            case AutomationTestTypes.UNIT:
                // move along, nothing to do here!
                break;
            case AutomationTestTypes.MOBILE:
            case AutomationTestTypes.WEB:
            case AutomationTestTypes.WEB_NO_ASSEM_INIT:
                if (DriverFactory is null)
                {
                    WebDriver?.Quit();
                    WebDriver = null;
                } else
                {
                    DriverFactory?.Destroy(TestStartTime);
                }

                break;
            default:
                throw new ArgumentOutOfRangeException($"{AutomationTestType} is invalid in the current context!");
        }

        AutomationBaseInitialized = null;
    }

    /// <summary>
    /// creates the page view
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    protected T CreatePageView<T>() => (T)Activator.CreateInstance(typeof(T), this); //ContainerFactory.RegisterType<T>(this);

    /// <summary>
    /// initialize automation base
    /// </summary>
	protected void InitializeSeleniumBase(SeleniumSettings seleniumSettings)
    {
        try
        {
            AutomationTestType = SeleniumSettings.SELENIUM_TEST_TYPE;
            UseReportingEngine = SeleniumSettings.SELENIUM_USE_REPORTING_ENGINE;
            ExposeTestSettings(seleniumSettings);
            WriteBaseSettingsToLog();

            if (UseReportingEngine)
            {
                ReportEngine ??= new ReportingEngine(this);
            }

            switch (AutomationTestType)
            {
                case AutomationTestTypes.API or AutomationTestTypes.UNIT:
                    break;
                case AutomationTestTypes.MOBILE:

                case AutomationTestTypes.WEB:
                case AutomationTestTypes.WEB_NO_ASSEM_INIT:
                    DriverFactory = AssemblyInitialized
                        ? DriverFactory
                        : new WebDriverFactory(TestStartTime);
                    WebDriver = AssemblyInitialized
                        ? BaseWebDriver
                        : DriverFactory.CreateEventFiringWebDriverInstance();

                    if (AutomationTestType is AutomationTestTypes.MOBILE)
                    {
                        SetAppiumMobileDriver(WebDriver);
                    } else
                    {
                        SetBrowserWindow(WebDriver);
                    }

                    break;
            }

            AutomationBaseInitialized = true;
            SeleniumBaseInstance = this;
        } catch (StackOverflowException ex)
        {
            this.WriteEvent(LogEventType.Exception, $"{ex}", false);
            throw;
        } catch (Exception ex)
        {
            this.WriteEvent(LogEventType.Exception, $"{ex}", false);
            throw;
        }
    }

    /// <summary>
    /// initialization message
    /// </summary>
    protected const string InitMessage = "Initializing test \"{0}\"";

    /// <summary>
    /// automation base instance
    /// </summary>
    protected SeleniumBase SeleniumBaseInstance { get; set; }

    /// <summary>
    /// soft assertions
    /// </summary>
    protected SoftAssertions SoftAssertions { get; private set; }

    /// <summary>
    /// test assembly base instance
    /// </summary>
    protected static TestAssemblyBase TestAssemblyBaseInstance { get; set; }

    /// <summary>
    /// Gets or sets the Appium mobile driver instance used for interacting with mobile applications.
    /// </summary>
    /// <remarks>
    /// This property is dynamically set based on the platform (e.g., Android or iOS) 
    /// using the <see cref="SetAppiumMobileDriver(EventFiringWebDriver)"/> method.
    /// </remarks>
    public AppiumDriver AppiumMobileDriver { get; set; }

    /// <summary>
    /// extended timeout
    /// </summary>
    public ApplicationTimeouts ExtendedTimeout => ApplicationTimeouts.Extended;

    /// <summary>
    /// extra long timeout
    /// </summary>
    public ApplicationTimeouts ExtraLongTimeout => ApplicationTimeouts.ExtraLong;

    /// <summary>
    /// fast timeout
    /// </summary>
    public ApplicationTimeouts FastTimeout => ApplicationTimeouts.Fast;

    /// <summary>
    /// implicit timeout
    /// </summary>
    public ApplicationTimeouts ImplicitTimeout => SeleniumSettings.SELENIUM_IMPLICIT_TIMEOUT;

    /// <summary>
    /// intermediate timeout
    /// </summary>
    public ApplicationTimeouts IntermediateTimeout => ApplicationTimeouts.Intermediate;

    /// <summary>
    /// long timeout
    /// </summary>
    public ApplicationTimeouts LongTimeout => ApplicationTimeouts.Long;

    /// <summary>
    /// medium fast timeout
    /// </summary>
    public ApplicationTimeouts MediumFastTimeout => ApplicationTimeouts.MediumFast;

    /// <summary>
    /// medium long timeout
    /// </summary>
    public ApplicationTimeouts MediumLongTimeout => ApplicationTimeouts.MediumLong;

    /// <summary>
    /// medium short timeout
    /// </summary>
    public ApplicationTimeouts MediumShortTimeout => ApplicationTimeouts.MediumShort;

    /// <summary>
    /// medium quick timeout
    /// </summary>
    public ApplicationTimeouts MediumQuickTimeout => ApplicationTimeouts.MediumQuick;

    /// <summary>
    /// medium timeout
    /// </summary>
    public ApplicationTimeouts MediumTimeout => ApplicationTimeouts.Medium;

    /// <summary>
    /// page load timeout
    /// </summary>
    public ApplicationTimeouts PageLoadTimeout => SeleniumSettings.SELENIUM_PAGE_LOAD_TIMEOUT;

    /// <summary>
    /// quick timeout
    /// </summary>
    public ApplicationTimeouts QuickTimeout => ApplicationTimeouts.Quick;

    /// <summary>
    /// really extended timeout
    /// </summary>
    public ApplicationTimeouts ReallyExtendedTimeout => ApplicationTimeouts.ReallyExtended;

    /// <summary>
    /// really long timeout
    /// </summary>
    public ApplicationTimeouts ReallyLongTimeout => ApplicationTimeouts.ReallyLong;

    /// <summary>
    /// short timeout
    /// </summary>
    public ApplicationTimeouts ShortTimeout => ApplicationTimeouts.Short;

    /// <summary>
    /// super extended timeout
    /// </summary>
    public ApplicationTimeouts SuperExtendedTimeout => ApplicationTimeouts.SuperExtended;

    /// <summary>
    /// super fast timeout
    /// </summary>
    public ApplicationTimeouts SuperFastTimeout => ApplicationTimeouts.SuperFast;

    /// <summary>
    /// super short timeout
    /// </summary>
    public ApplicationTimeouts SuperShortTimeout => ApplicationTimeouts.SuperShort;

    /// <summary>
    /// super long timeout
    /// </summary>
    public ApplicationTimeouts SuperLongTimeout => ApplicationTimeouts.SuperLong;

    /// <summary>
    /// ultra fast timeout
    /// </summary>
    public ApplicationTimeouts UltraFastTimeout => ApplicationTimeouts.UltraFast;

    /// <summary>
    /// very long timeout
    /// </summary>
    public ApplicationTimeouts VeryLongTimeout => ApplicationTimeouts.VeryLong;

    /// <summary>
    /// automation test type
    /// </summary>
    public AutomationTestTypes AutomationTestType { get; set; }

    /// <summary>
    /// android mobile driver
    /// </summary>
    public AndroidDriver AndroidMobileDriver; // { get; set; }

    /// <summary>
    /// assembly start time
    /// </summary>
    public DateTime AssemblyStartTime { get; set; }

    /// <summary>
    /// test start time
    /// </summary>
    public DateTime TestStartTime { get; set; }

    /// <summary>
    /// test results directory info
    /// </summary>
    public DirectoryInfo TestResultsDirectoryInfo { get; set; }

    /// <summary>
    /// driver type
    /// </summary>
    public DriverTypes DriverType { get; private set; } = SeleniumSettings.SELENIUM_DRIVER_TYPE;

    /// <summary>
    /// web driver
    /// </summary>
    public EventFiringWebDriver WebDriver;

    /// <summary>
    /// web driver
    /// </summary>
    public EventFiringWebDriver BaseWebDriver;

    /// <summary>
    /// ios mobile driver
    /// </summary>
    public IOSDriver IosMobileDriver; // { get; set; }

    /// <summary>
    /// mobile driver
    /// </summary>
    public IMobileDriver MobileDriver; // { get; set; } 

    /// <summary>
    /// device platform
    /// </summary>
    public Platforms DevicePlatform { get; set; }

    /// <summary>
    /// reporting engine
    /// </summary>
    public ReportingEngine ReportEngine { get; set; }

    /// <summary>
    /// test environment
    /// </summary>
    public RunTimeEnvironment TestEnvironment { get; set; }

    /// <summary>
    /// test context
    /// </summary>
    public TestContext TestContext { get; set; }

    /// <summary>
    /// application base uri
    /// </summary>
    public Uri ApplicationBaseUri { get; set; }

    /// <summary>
    /// driver factory
    /// </summary>
    public WebDriverFactory DriverFactory { get; set; }

    /// <summary>
    /// assembly initialized
    /// </summary>
    public bool AssemblyInitialized { get; set; }

    /// <summary>
    /// successfully initialized
    /// </summary>
    public bool? AutomationBaseInitialized { get; set; }

    /// <summary>
    /// capture screenshots
    /// </summary>
    public bool CaptureScreenShots { get; set; } = SeleniumSettings.SELENIUM_CAPTURE_SCREENSHOTS;

    /// <summary>
    /// headless
    /// </summary>
    public bool Headless { get; set; } = SeleniumSettings.SELENIUM_HEADLESS;

    /// <summary>
    /// on prem agent
    /// </summary>
    public bool OnPremAgent { get; set; }

    /// <summary>
    /// can take screenshots
    /// </summary>
    public bool UseITakeScreenShots { get; set; }

    /// <summary>
    /// use reporting engine
    /// </summary>
    public bool UseReportingEngine { get; set; } = SeleniumSettings.SELENIUM_USE_REPORTING_ENGINE;

    /// <summary>
    /// application base url
    /// </summary>
    public string ApplicationBaseUrl { get; set; }

    /// <summary>
    /// browser type
    /// </summary>
    public string BrowserType { get; set; } = SeleniumSettings.SELENIUM_BROWSER_TYPE;

    /// <summary>
    /// current test
    /// </summary>
    public string CurrentTest { get; set; }

    /// <summary>
    /// fully qualified test class name
    /// </summary>
    public string FullyQualifiedTestClassName { get; set; }

    /// <summary>
    /// download directory
    /// </summary>
    public string DownloadDirectory { get; set; }

    /// <summary>
    /// machine name
    /// </summary>
    public string MachineName { get; set; }

    /// <summary>
    /// scenario
    /// </summary>
    public string Scenario { get; set; }

    /// <summary>
    /// screenshot format file extension
    /// </summary>
    public string ScreenShotFormatFileExtension { get; set; } = SeleniumSettings.SELENIUM_SCREENSHOT_FORMAT_FILE_EXTENSION;

    /// <summary>
    /// test name
    /// </summary>
    public string TestName { get; set; }

    /// <summary>
    /// test results directory
    /// </summary>
    public string TestResultsDirectory { get; set; }

    /// <summary>
    /// browser window
    /// </summary>
    internal BrowserWindow BrowserWindow { get; set; }

    private void ExposeTestSettings(SeleniumSettings seleniumSettings)
    {
        if (string.IsNullOrEmpty(DomainSettings.URL))
        {
            var warning = new StringBuilder()
                .Append("[WARNING] DomainSettings.URL is null or empty. ")
                .Append("Please double-check that the 'URL' parameter is populated in your .runsettings file.");

            Console.WriteLine(warning);
        }

        var uri = string.IsNullOrEmpty(DomainSettings.URL) ? new Uri("http://localhost") : new Uri(DomainSettings.URL);

        BaseWebDriver = seleniumSettings.Driver;
        ApplicationBaseUri = uri;
        ApplicationBaseUrl = DomainSettings.URL;
        AutomationTestType = SeleniumSettings.SELENIUM_TEST_TYPE;
        AssemblyInitialized = seleniumSettings.SELENIUM_ASSEMBLY_INITIALIZED;
        BrowserType = SeleniumSettings.SELENIUM_BROWSER_TYPE;
        CaptureScreenShots = SeleniumSettings.SELENIUM_CAPTURE_SCREENSHOTS;
        CurrentTest = SeleniumSettings.CURRENT_TEST;
        DevicePlatform = SeleniumSettings.SELENIUM_DEVICE_PLATFORM;
        DownloadDirectory = SeleniumSettings.SELENIUM_DOWNLOAD_DIRECTORY;
        DriverType = SeleniumSettings.SELENIUM_DRIVER_TYPE;
        FullyQualifiedTestClassName = SeleniumSettings.FULLY_QUALIFIED_TEST_CLASS_NAME;
        Headless = SeleniumSettings.SELENIUM_HEADLESS;
        MachineName = SeleniumSettings.MACHINE_NAME;
        OnPremAgent = MachineName.StartsWith("hpappeng", StringComparison.OrdinalIgnoreCase) || MachineName.StartsWith("swa", StringComparison.OrdinalIgnoreCase);
        TestResultsDirectoryInfo = SeleniumSettings.SELENIUM_TEST_RESULTS_DIRECTORY_INFO;
        TestResultsDirectory = TestResultsDirectoryInfo.FullName;
        Scenario = SeleniumSettings.CURRENT_TEST;
        ScreenShotFormatFileExtension = SeleniumSettings.SELENIUM_SCREENSHOT_FORMAT_FILE_EXTENSION;
        SoftAssertions = new SoftAssertions(this, Scenario, CaptureScreenShots);
        TestEnvironment = SeleniumSettings.SeleniumRunTimeTestEnvironment;
        TestStartTime = SeleniumSettings.SELENIUM_TEST_START_TIME;
        UseITakeScreenShots = SeleniumSettings.SELENIUM_USE_ITAKE_SCREENSHOTS;
        UseReportingEngine = SeleniumSettings.SELENIUM_USE_REPORTING_ENGINE;
    }

    private void SetAppiumMobileDriver(EventFiringWebDriver driver)
    {
        var wrappedDriver = driver.WrappedDriver;

        AppiumMobileDriver = DevicePlatform is Platforms.Android
            ? (AndroidDriver)wrappedDriver
            : (IOSDriver)wrappedDriver;
    }

    private void SetBrowserWindow(EventFiringWebDriver driver)
    {
        try
        {
            var window = driver.Manage().Window;
            var windowHandle = driver.WindowHandles.FirstOrDefault();

            if (windowHandle is not null)
            {
                driver.SwitchTo().Window(windowHandle);
            } else
            {
                driver.OpenBlankPage();
            }

            BrowserWindow = new BrowserWindow(window.Position, window.Size);
            ReportLogLevel.INFORMATION.WriteToConsole($"Browser Size: Width {BrowserWindow.WindowSize.Width} Height {BrowserWindow.WindowSize.Height}");
        } catch (Exception ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole(ex.Message);
            throw;
        }
    }

    private void WriteBaseSettingsToLog()
    {
        const bool takeScreenShotsIsFalse = false;
        const string line = "─────────────────────────────────────────────────";
        const LogEventType logEventType = LogEventType.Information;

        this.WriteEvent(logEventType, line, takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"Automation Runner: {Environment.UserDomainName}/{Environment.UserName}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"AutomationTestType: {AutomationTestType.Description()}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"DevicePlatform: {DevicePlatform}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"FullyQualifiedTestClassName: {FullyQualifiedTestClassName}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"MachineName: {MachineName}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"OS: {RuntimeInformation.OSDescription}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"TestEnvironment: {TestEnvironment}", takeScreenShotsIsFalse);

        if (!CurrentTest.IsNullOrEmpty())
        {
            this.WriteEvent(logEventType, $"TestName: {CurrentTest}", takeScreenShotsIsFalse);
        }

        this.WriteEvent(logEventType, $"TestStartTime: {TestStartTime}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"TestResultsDirectory: {TestResultsDirectory}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"Scenario: {Scenario}", takeScreenShotsIsFalse);

        if (AutomationTestType is AutomationTestTypes.MOBILE or AutomationTestTypes.WEB or AutomationTestTypes.WEB_NO_ASSEM_INIT)
        {
            this.WriteEvent(logEventType, $"ApplicationBaseUri: {ApplicationBaseUri}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"ApplicationBaseUrl: {ApplicationBaseUrl}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"DriverType: {DriverType}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"CaptureScreenShots: {CaptureScreenShots}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"Default Implicit Timeout (ms): {ImplicitTimeout}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"Default Page Load Timeout (ms): {PageLoadTimeout}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"DownloadDirectory: {DownloadDirectory}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"Headless: {Headless}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"ScreenShotFormatFileExtension: {ScreenShotFormatFileExtension}", takeScreenShotsIsFalse);
            this.WriteEvent(logEventType, $"UseReportingEngine: {UseReportingEngine}", takeScreenShotsIsFalse);
        }

        this.WriteEvent(logEventType, line, takeScreenShotsIsFalse);
    }
}