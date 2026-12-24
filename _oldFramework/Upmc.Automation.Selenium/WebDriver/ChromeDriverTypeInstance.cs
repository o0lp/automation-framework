#nullable enable
using LogLevel = OpenQA.Selenium.LogLevel;

namespace Upmc.Automation.Selenium.WebDriver;

internal class ChromeDriverTypeInstance : IWebDriverTypeInstance
{
    public WebDriverType Create()
    {
        ChromeDriverService? service = null;

        try
        {
            service = CreateChromeDriverService();

            var commandTimeout = ApplicationTimeouts.Extended.TimeoutToTimeSpan();
            var options = SetChromeOptions();
            var driver = new ChromeDriver(service, options, commandTimeout);

            return new WebDriverType(service.ProcessId) { WebDriver = new EventFiringWebDriver(driver) };
        } catch (WebDriverException wde)
        {
            Console.WriteLine($"ChromeDriver creation failed! {wde.Message}");
            service?.Dispose();
            throw;
        } catch (Exception ex)
        {
            Console.WriteLine($"ChromeDriver creation failed! {ex.Message}");
            service?.Dispose();
            throw;
        }
    }

    private static string? AgentWorkFolder => Environment.GetEnvironmentVariable("AGENT_WORKFLOLDER");
    private static string Profile => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    private static string ProfilePath => $@"{Profile}\AppData\Local\Microsoft\Edge\User Data\Default";

    private static ChromeDriverService CreateChromeDriverService()
    {
        var service = ChromeDriverService.CreateDefaultService();

        service.EnableVerboseLogging = true;
        service.HideCommandPromptWindow = true;
        service.AndroidDebugBridgePort = 0;
        return service;
    }

    private ChromeOptions SetChromeOptions()
    {
        var downloadPath = $@"{Profile}\Downloads\";
        var options = new ChromeOptions()
        {
            ImplicitWaitTimeout = SeleniumSettings.SELENIUM_IMPLICIT_TIMEOUT.TimeoutToTimeSpan(),
            PageLoadStrategy = SeleniumSettings.SELENIUM_PAGE_LOADING_STRATEGY,
            PageLoadTimeout = SeleniumSettings.SELENIUM_PAGE_LOAD_TIMEOUT.TimeoutToTimeSpan(),
            ScriptTimeout = SeleniumSettings.SELENIUM_SCRIPT_TIMEOUT.TimeoutToTimeSpan(),
            UnhandledPromptBehavior = UnhandledPromptBehavior.Ignore
        };

        options.AddArgument("--disable-notifications");
        options.AddArgument("--log-path=.\\log.txt");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--start-maximized");

        if (SeleniumSettings.SELENIUM_SET_WINDOW_SIZE)
        {
            options.AddArgument($"--window-size={SeleniumSettings.SELENIUM_WINDOW_SIZE}");  // For pipeline agents
        }

        options.AddArgument("--suppress-message-center-popups");
        options.AddArgument("--verbose");
        options.AddExcludedArgument("enable-automation");
        options.AddUserProfilePreference("autofill.profile_enabled", false);
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("disable-popup-blocking", false);
        options.AddUserProfilePreference("download.default_directory", downloadPath);
        options.AddUserProfilePreference("download.prompt_for_download", true);
        options.AddUserProfilePreference("download.directory_upgrade", true);
        options.AddUserProfilePreference("download.prompt_for_download", true);
        options.AddUserProfilePreference("download.directory_upgrade", true);
        options.AddUserProfilePreference("homepage", "about:blank");
        options.AddUserProfilePreference("profile.default_content_setting_values.automatic_downloads", 0);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.SetLoggingPreference(LogType.Browser, LogLevel.All);
        options.SetLoggingPreference(LogType.Driver, LogLevel.All);
        options.SetLoggingPreference(LogType.Performance, LogLevel.All);

        if (SeleniumSettings.CLEAR_CACHE_BEFORE_TEST_RUN)
        {
            options.AddArguments($"--user-data-dir={ProfilePath}");
        }

        if (SeleniumSettings.SELENIUM_HEADLESS)
        {
            options.AddArgument("--headless");
        }

        if (SeleniumSettings.SELENIUM_INCOGNITO_OR_INPRIVATE)
        {
            options.AddArgument("--incognito");
        }

        return options;
    }

    private static List<string> SetProcessNamesList()
    {
        List<string> processNames = AgentWorkFolder.IsNullOrEmpty()
            ? ["chromedriver.exe"]
            : ["chrome.exe", "chromedriver.exe"];
        return processNames;
    }
}