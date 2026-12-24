using OpenQA.Selenium.Firefox;
using LogLevel = OpenQA.Selenium.LogLevel;

namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Note about WebDriverManager and the VersionResolveStrategy helper 
/// class. Since development of the gheckodriver is independent of the 
/// Firefox browser, there is no such thing as a 'matching' version, thus
/// we will need to use the "Latest" version strategy.
/// </summary>
internal class FirefoxDriverTypeInstance() : IWebDriverTypeInstance
{
    public WebDriverType Create()
    {
        try
        {
            var service = CreateDriverService();
            var options = SetOptions();
            var driver = new FirefoxDriver(service, options, ApplicationTimeouts.ExtraLong.TimeoutToTimeSpan());

            driver.Manage().Window.Maximize();
            return new WebDriverType(service.ProcessId)
            {
                WebDriver = new EventFiringWebDriver(driver)
            };
        } catch (WebDriverException wde)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"{wde}");
            throw;
        } catch (Exception ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"{ex}");
            throw;
        }
    }

    private readonly string _profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    private static FirefoxDriverService CreateDriverService()
    {
        var service = FirefoxDriverService.CreateDefaultService();

        service.LogLevel = FirefoxDriverLogLevel.Trace;
        service.HideCommandPromptWindow = true;
        //service.SuppressInitialDiagnosticInformation = true;
        return service;
    }

    private FirefoxOptions SetOptions()
    {
        var downloadPath = $@"{_profile}\Downloads\";
        var options = new FirefoxOptions
        {
            LogLevel = FirefoxDriverLogLevel.Trace,
            ImplicitWaitTimeout = SeleniumSettings.SELENIUM_IMPLICIT_TIMEOUT.TimeoutToTimeSpan(),
            PageLoadStrategy = SeleniumSettings.SELENIUM_PAGE_LOADING_STRATEGY,
            PageLoadTimeout = SeleniumSettings.SELENIUM_PAGE_LOAD_TIMEOUT.TimeoutToTimeSpan(),
            ScriptTimeout = SeleniumSettings.SELENIUM_SCRIPT_TIMEOUT.TimeoutToTimeSpan()
        };
        var profile = new FirefoxProfile();

        if (!SeleniumSettings.CLEAR_CACHE_BEFORE_TEST_RUN)
        {
            profile.SetPreference("browser.cache.disk.enable", true);
            profile.SetPreference("browser.cache.memory.enable", true);
            profile.SetPreference("browser.cache.offline.enable", true);
            profile.SetPreference("browser.download.dir", downloadPath);
            profile.SetPreference("browser.download.folderList", 2);
            profile.SetPreference("browser.helperApps.neverAsk.openFile", "");
            profile.SetPreference("browser.helperApps.neverAsk.saveToDisk", "");
            profile.SetPreference("browser.helperApps.alwaysAsk.force", false);
            profile.SetPreference("browser.download.manager.useWindow", false);
            profile.SetPreference("browser.download.manager.focusWhenStarting", false);
            profile.SetPreference("browser.download.manager.showAlertOnComplete", false);
            profile.SetPreference("browser.download.manager.closeWhenDone", true);
            profile.SetPreference("network.http.use-cache", true);
        }

        if (SeleniumSettings.SELENIUM_INCOGNITO_OR_INPRIVATE)
        {
            profile.SetPreference("browser.privatebrowsing.autostart", true);
            profile.SetPreference("browser.privatebrowsing.dont_prompt_on_enter", true);
        }

        options.Profile = profile;
        options.SetLoggingPreference(LogType.Browser, LogLevel.All);
        options.SetLoggingPreference(LogType.Driver, LogLevel.All);
        options.SetLoggingPreference(LogType.Performance, LogLevel.All);
        return options;
    }
}