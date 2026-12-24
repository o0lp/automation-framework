using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Selenium.Settings;

/// <summary>
/// Provides static properties for OAuth and APIM authorization settings.
/// </summary>
public class SeleniumSettings
{

    /// <summary>
    /// Gets or sets the Android SDK Manager instance used for managing Android SDK tools and packages.
    /// </summary>
    /// <value>
    /// An instance of <see cref="AndroidSdkManager"/> that provides functionality to manage the Android SDK.
    /// </value>
    public static AndroidSdkManager AndroidSdkManagerInstance { get; set; }

    /// <summary>
    /// Gets or sets the Selenium implicit timeout.
    /// </summary>
    public static ApplicationTimeouts SELENIUM_IMPLICIT_TIMEOUT { get; set; }

    /// <summary>
    /// Gets or sets the Selenium page load timeout.
    /// </summary>
    public static ApplicationTimeouts SELENIUM_PAGE_LOAD_TIMEOUT { get; set; }

    /// <summary>
    /// script timeout
    /// </summary>
    public static ApplicationTimeouts SELENIUM_SCRIPT_TIMEOUT { get; set; }

    /// <summary>
    /// automation test type
    /// </summary>
    public static AutomationTestTypes SELENIUM_TEST_TYPE { get; set; }

    /// <summary>
    /// Gets or sets the scope for the Android Virtual Device (AVD) home directory
    /// used by Appium during test execution.
    /// </summary>
    /// <remarks>
    /// This property is utilized to define the directory path where the AVD-related
    /// files are temporarily stored. It is essential for managing the lifecycle of
    /// Android emulators in automated testing scenarios.
    /// </remarks>
    public static AvdHomeScope AvdHomeScope { get; set; }

    /// <summary>
    /// Gets or sets the Selenium driver type (e.g., ChromeDriver, FirefoxDriver).
    /// </summary>
    public static DriverTypes SELENIUM_DRIVER_TYPE { get; set; }

    /// <summary>
    /// driver instance
    /// </summary>
    public EventFiringWebDriver Driver { get; set; }

    /// <summary>
    /// Gets or sets the Selenium device platform (e.g., Windows, Linux, Mac).
    /// </summary>
    public static Platforms APPIUM_DEVICE_PLATFORM { get; set; }

    /// <summary>
    /// Gets or sets the Selenium device platform (e.g., Windows, Linux, Mac).
    /// </summary>
    public static Platforms SELENIUM_DEVICE_PLATFORM { get; set; }

    /// <summary>
    /// runtime test environment
    /// </summary>
    public static RunTimeEnvironment SeleniumRunTimeTestEnvironment { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the cache should be cleared before each test run.
    /// </summary>
    /// <remarks>Set this property to <see langword="true"/> to ensure a clean test environment by
    /// removing cached data prior to executing tests. This can help prevent test failures caused by stale or
    /// inconsistent cache state.</remarks>
    public static bool CLEAR_CACHE_BEFORE_TEST_RUN { get; set; }

    /// <summary>
    /// assembly initialized
    /// </summary>
    public bool SELENIUM_ASSEMBLY_INITIALIZED { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether Selenium should capture screenshots.
    /// </summary>
    public static bool SELENIUM_CAPTURE_SCREENSHOTS { get; set; }

    /// <summary>
    /// Gets or sets the Selenium browser type (e.g., Chrome, Firefox).
    /// </summary>
    public static string SELENIUM_BROWSER_TYPE { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether Selenium should clear the browser cache.
    /// </summary>
    public static bool SELENIUM_CLEAR_CACHE { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether Selenium should run in headless mode.
    /// </summary>
    public static bool SELENIUM_HEADLESS { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether Selenium should use incognito or in-private mode.
    /// </summary>
    public static bool SELENIUM_INCOGNITO_OR_INPRIVATE { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether Selenium should maximize the browser window.
    /// </summary>
    //public static RunSettingsAttributes SELENIUM_MAXIMIZE { get; set; }
    public static bool SELENIUM_MAXIMIZE { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether Selenium should use the reporting engine.
    /// </summary>
    public static bool SELENIUM_USE_REPORTING_ENGINE { get; set; }

    /// <summary>
    /// Gets or sets the name of the main activity to be launched in the application under test.
    /// </summary>
    public static string APP_ACTIVITY { get; set; }

    /// <summary>
    /// Represents the configuration key for specifying the skin to use for an Appium Android Virtual Device (AVD) or
    /// emulator.
    /// </summary>
    /// <remarks>Use this key when configuring Appium sessions to define the visual appearance of the Android
    /// emulator. The value should correspond to a valid emulator skin name supported by the Android SDK.</remarks>
    public static string APPIUM_AVD_OR_EMULATOR_SKIN { get; set; }

    /// <summary>
    /// Gets or sets the package ID of the Android Virtual Device (AVD) used by Appium.
    /// </summary>
    /// <remarks>
    /// This property is utilized during the creation of an Android Virtual Device (AVD) 
    /// to specify the package ID required for the AVD setup.
    /// </remarks>
    public static string APPIUM_AVD_PACKAGE_ID { get; set; }

    /// <summary>
    /// Appium Emulator or Simulator name 
    /// </summary>
    public static string APPIUM_EMULATOR_OR_SIMULATOR_NAME { get; set; }

    /// <summary>
    /// Gets or sets the model of the mobile device to be used with Appium.
    /// </summary>
    /// <remarks>
    /// This property specifies the device model for creating or managing Android Virtual Devices (AVDs)
    /// when running tests using Appium. It is utilized in conjunction with other Appium-related settings.
    /// </remarks>
    public static string APPIUM_MOBILE_DEVICE_MODEL { get; set; }

    /// <summary>
    /// Gets or sets the file path to the APK or App bundle used for mobile application testing.
    /// </summary>
    public static string APK_OR_BUNDLE_PATH { get; set; }

    /// <summary>
    /// assembly name
    /// </summary>
    public static string ASSEMBLY_NAME { get; set; }

    /// <summary>
    /// open pdf externally
    /// </summary>
    public static bool SELENIUM_OPEN_PDF_EXTERNALLY { get; set; }

    /// <summary>
    /// use ITakeScreenShots
    /// </summary>
    public static bool SELENIUM_USE_ITAKE_SCREENSHOTS { get; set; }

    /// <summary>
    /// gets or sets a value indicating whether Selenium should set the browser window size.
    /// </summary>
    public static bool SELENIUM_SET_WINDOW_SIZE { get; set; }

    /// <summary>
    /// test start time
    /// </summary>
    public static DateTime SELENIUM_TEST_START_TIME { get; set; }

    /// <summary>
    /// test results directory info
    /// </summary>
    public static DirectoryInfo SELENIUM_TEST_RESULTS_DIRECTORY_INFO { get; set; }

    /// <summary>
    /// page loading strategy
    /// </summary>
    public static PageLoadStrategy SELENIUM_PAGE_LOADING_STRATEGY { get; set; }

    /// <summary>
    /// current test name
    /// </summary>
    public static string CURRENT_TEST { get; set; }

    /// <summary>
    /// fully qualified test class name
    /// </summary>
    public static string FULLY_QUALIFIED_TEST_CLASS_NAME { get; set; }

    /// <summary>
    /// machine name
    /// </summary>
    public static string MACHINE_NAME { get; set; }

    /// <summary>
    /// Gets or sets the file extension for Selenium screenshots (e.g., .png, .jpg).
    /// </summary>
    public static string SELENIUM_SCREENSHOT_FORMAT_FILE_EXTENSION { get; set; }

    /// <summary>
    /// download directory
    /// </summary>
    public static string SELENIUM_DOWNLOAD_DIRECTORY { get; set; }

    /// <summary>
    /// Gets or sets the default window size for Selenium browser instances.
    /// </summary>
    /// <remarks>The value should be specified in the format "width,height" (for example,
    /// "1920,1080"). This property is typically used to configure the initial size of browser windows launched by
    /// Selenium-based tests.</remarks>
    public static string SELENIUM_WINDOW_SIZE { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to skip global driver cleanup for Selenium browser instances.
    /// </summary>
    public static bool SELENIUM_SKIP_GLOBAL_DRIVER_CLEANUP { get; set; }

    /// <summary>
    /// Initializes static Selenium settings from the provided properties dictionary.
    /// </summary>
    /// <param name="context">The test context containing Selenium configuration values.</param>
    public SeleniumSettings(TestContext context)
    {
        var resultsFolderDirectoryInfo = GetResultsFolderDirectoryInfo(context.TestResultsDirectory!);
        ASSEMBLY_NAME = Assembly.GetExecutingAssembly().GetName().Name;
        MACHINE_NAME = Environment.MachineName;
        SELENIUM_PAGE_LOADING_STRATEGY = PageLoadStrategy.Normal;
        SELENIUM_TEST_RESULTS_DIRECTORY_INFO = resultsFolderDirectoryInfo;
        SELENIUM_TEST_START_TIME = resultsFolderDirectoryInfo.CreationTime;
        _ = new SeleniumSettings(context.Properties);
    }

    /// <summary>
    /// Initializes static Selenium settings from the provided properties dictionary.
    /// </summary>
    /// <param name="properties"></param>
    public SeleniumSettings(IDictionary<string, object> properties)
    {
        ASSEMBLY_NAME = Assembly.GetExecutingAssembly().GetName().Name;
        MACHINE_NAME = Environment.MachineName;
        SELENIUM_PAGE_LOADING_STRATEGY = PageLoadStrategy.Normal;

        var attributes = new List<string>
        {
            nameof(APPIUM_DEVICE_PLATFORM),
            nameof(SELENIUM_BROWSER_TYPE),
            nameof(SELENIUM_CAPTURE_SCREENSHOTS),
            nameof(SELENIUM_CLEAR_CACHE),
            nameof(SELENIUM_DEVICE_PLATFORM),
            nameof(SELENIUM_DOWNLOAD_DIRECTORY),
            nameof(SELENIUM_DRIVER_TYPE),
            nameof(SELENIUM_HEADLESS),
            nameof(SELENIUM_IMPLICIT_TIMEOUT),
            nameof(SELENIUM_INCOGNITO_OR_INPRIVATE),
            nameof(SELENIUM_MAXIMIZE),
            nameof(SELENIUM_PAGE_LOAD_TIMEOUT),
            nameof(SeleniumRunTimeTestEnvironment),
            nameof(SELENIUM_SCREENSHOT_FORMAT_FILE_EXTENSION),
            nameof(SELENIUM_SCRIPT_TIMEOUT),
            nameof(SELENIUM_SET_WINDOW_SIZE),
            nameof(SELENIUM_USE_REPORTING_ENGINE),
            nameof(SELENIUM_WINDOW_SIZE),
            nameof(SELENIUM_SKIP_GLOBAL_DRIVER_CLEANUP)
            };
        attributes
            .ForEach(attribute =>
            {
                var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue?.ToString() : null;

                switch (attribute)
                {
                    case nameof(APPIUM_DEVICE_PLATFORM):
                        APPIUM_DEVICE_PLATFORM = contextValue.IsNullOrEmpty()
                            ? Platforms.Windows
                            : Enum.TryParse<Platforms>(contextValue, true, out var appiumPlatformEnum) ? appiumPlatformEnum : Platforms.Android;
                        return;
                    case nameof(SELENIUM_BROWSER_TYPE):
                        SELENIUM_BROWSER_TYPE = contextValue;
                        return;
                    case nameof(SELENIUM_CAPTURE_SCREENSHOTS):
                        SELENIUM_CAPTURE_SCREENSHOTS = contextValue.IsNullOrEmpty() || contextValue.StringToBoolean();
                        return;
                    case nameof(SELENIUM_CLEAR_CACHE):
                        SELENIUM_CLEAR_CACHE = contextValue.IsNullOrEmpty() || contextValue.StringToBoolean();
                        return;
                    case nameof(SELENIUM_DEVICE_PLATFORM):
                        SELENIUM_DEVICE_PLATFORM = contextValue.IsNullOrEmpty()
                            ? Platforms.Windows
                            : Enum.TryParse<Platforms>(contextValue, true, out var devicePlatformEnum) ? devicePlatformEnum : Platforms.Windows;
                        return;
                    case nameof(SELENIUM_DOWNLOAD_DIRECTORY):
                        SELENIUM_DOWNLOAD_DIRECTORY = contextValue.IsNullOrEmpty()
                            ? $@"{UserProfile}\Downloads\"
                            : contextValue;
                        return;
                    case nameof(SELENIUM_DRIVER_TYPE):
                        SELENIUM_DRIVER_TYPE = contextValue.IsNullOrEmpty()
                            ? DriverTypes.Edge
                            : Enum.TryParse<DriverTypes>(contextValue, true, out var driverTypeEnum) ? driverTypeEnum : DriverTypes.Edge;
                        return;
                    case nameof(SELENIUM_HEADLESS):
                        SELENIUM_HEADLESS = contextValue.IsNullOrEmpty() || contextValue.StringToBoolean();
                        return;
                    case nameof(SELENIUM_IMPLICIT_TIMEOUT):
                        SELENIUM_IMPLICIT_TIMEOUT = contextValue.IsNullOrEmpty()
                            ? ApplicationTimeouts.Implicit
                            : Enum.TryParse<ApplicationTimeouts>(contextValue, true, out var implicitTimeoutEnum) ? implicitTimeoutEnum : ApplicationTimeouts.Implicit;
                        return;
                    case nameof(SELENIUM_INCOGNITO_OR_INPRIVATE):
                        SELENIUM_INCOGNITO_OR_INPRIVATE = contextValue.IsNullOrEmpty() || contextValue.StringToBoolean();
                        return;
                    case nameof(SELENIUM_MAXIMIZE):
                        SELENIUM_MAXIMIZE = contextValue.IsNullOrEmpty() || contextValue.StringToBoolean();
                        return;
                    case nameof(SELENIUM_PAGE_LOAD_TIMEOUT):
                        SELENIUM_PAGE_LOAD_TIMEOUT = contextValue.IsNullOrEmpty()
                            ? ApplicationTimeouts.PageLoad
                            : Enum.TryParse<ApplicationTimeouts>(contextValue, true, out var pageLoadTimeoutEnum) ? pageLoadTimeoutEnum : ApplicationTimeouts.PageLoad;
                        return;
                    case nameof(SeleniumRunTimeTestEnvironment):
                        SeleniumRunTimeTestEnvironment = contextValue.IsNullOrEmpty()
                            ? RunTimeEnvironment.Test
                            : Enum.TryParse<RunTimeEnvironment>(contextValue, true, out var rte) ? rte : RunTimeEnvironment.Test;
                        return;
                    case nameof(SELENIUM_SCREENSHOT_FORMAT_FILE_EXTENSION):
                        SELENIUM_SCREENSHOT_FORMAT_FILE_EXTENSION = contextValue.IsNullOrEmpty()
                            ? ".png"
                            : contextValue;
                        return;
                    case nameof(SELENIUM_SCRIPT_TIMEOUT):
                        SELENIUM_SCRIPT_TIMEOUT = contextValue.IsNullOrEmpty()
                            ? ApplicationTimeouts.MediumQuick
                            : Enum.TryParse<ApplicationTimeouts>(contextValue, true, out var scriptTimeoutEnum) ? scriptTimeoutEnum : ApplicationTimeouts.MediumQuick;
                        return;
                    case nameof(SELENIUM_SET_WINDOW_SIZE):
                        SELENIUM_SET_WINDOW_SIZE = contextValue.StringToBoolean();
                        return;
                    case nameof(SELENIUM_USE_REPORTING_ENGINE):
                        SELENIUM_USE_REPORTING_ENGINE = contextValue.StringToBoolean();
                        return;
                    case nameof(SELENIUM_WINDOW_SIZE):
                        SELENIUM_WINDOW_SIZE = contextValue.IsNullOrEmpty() ? "1920,1080" : contextValue;
                        return;
                    case nameof(SELENIUM_SKIP_GLOBAL_DRIVER_CLEANUP):
                        SELENIUM_SKIP_GLOBAL_DRIVER_CLEANUP = contextValue.IsNullOrEmpty() || contextValue.StringToBoolean();
                        return;
                }
            });
    }

    /// <summary>
    /// sets static Selenium settings by initializing a new instance of the SeleniumSettings class with the provided properties dictionary.
    /// </summary>
    /// <param name="context"></param>
    public static SeleniumSettings SetSeleniumSettings(TestContext context)
    {
        return new SeleniumSettings(context)
        {
            SELENIUM_ASSEMBLY_INITIALIZED = true,
        };
    }

    /// <summary>
    /// Sets static Selenium settings by initializing a new instance of the SeleniumSettings class with the provided properties dictionary.
    /// </summary>
    /// <param name="properties"></param>
    /// <returns></returns>
    public static SeleniumSettings SetSeleniumSettings(IDictionary<string, object> properties)
    {
        return new SeleniumSettings(properties)
        {
            SELENIUM_ASSEMBLY_INITIALIZED = true,
        };
    }

    private static DirectoryInfo GetResultsFolderDirectoryInfo(string path)
    {
        while (path.EndsWith("\\in", StringComparison.OrdinalIgnoreCase))
        {
            var parent = Directory.GetParent(path);
            path = parent!.FullName;
        }
        return new DirectoryInfo(path);
    }

    private static string UserProfile => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, Environment.SpecialFolderOption.DoNotVerify);
}