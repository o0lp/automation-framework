namespace Upmc.Automation.Selenium.Base;

/// <summary>
/// test assembly base class
/// </summary>
public class TestAssemblyBase : SeleniumBase
{
    /// <summary>
    /// cleans up the assembly
    /// </summary>
    public void CleanupAssembly()
    {
        try
        {
            AutomationBaseCleanup();
        } catch (Exception ex)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"{ex}");
            throw;
        }
    }

    /// <summary>
    /// initializes a WebDriver instance
    /// </summary>
    /// <returns></returns>
    public EventFiringWebDriver InitializeWebDriverInstance(SeleniumSettings seleniumSettings)
    {
        try
        {
            AssemblyInitialized = seleniumSettings.SELENIUM_ASSEMBLY_INITIALIZED;
            AutomationTestType = SeleniumSettings.SELENIUM_TEST_TYPE;
            AssemblyStartTime = SeleniumSettings.SELENIUM_TEST_RESULTS_DIRECTORY_INFO!.CreationTime;
            TestResultsDirectoryInfo = SeleniumSettings.SELENIUM_TEST_RESULTS_DIRECTORY_INFO;
            UseReportingEngine = SeleniumSettings.SELENIUM_USE_REPORTING_ENGINE;

            if (AutomationTestType is not (AutomationTestTypes.MOBILE or AutomationTestTypes.WEB))
            {
                return null;
            }

            DriverFactory = new WebDriverFactory(TestStartTime);
            return DriverFactory.CreateEventFiringWebDriverInstance();
        } catch (Exception ex)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole($"The automation framework has incurred an unhandled exception: {ex.Message}!");
            throw;
        }
    }

    /// <summary>
    /// instance of TestAssemblyBase
    /// </summary>
    public static TestAssemblyBase Instance => LazyTestAssemblyBase.Value;
    private TestAssemblyBase() { }
    private static readonly Lazy<TestAssemblyBase> LazyTestAssemblyBase = new(() => new TestAssemblyBase());
}