using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Logins.Web.Tests.Setup;

/// <summary>
/// Provides a base class for Selenium-based automated tests, offering common setup and utility functionality for
/// test classes that interact with web browsers.
/// </summary>
/// <remarks>Inherit from this class to implement test cases that use Selenium WebDriver for browser
/// automation. This class is intended to be used with the MSTest framework and should be decorated with appropriate
/// test attributes in derived classes.</remarks>
[TestClass]
public class SeleniumTestsBase : SeleniumBase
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
            ResetBrowser();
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
        try
        {
            TestAssemblyBaseInstance = TestAssemblyBase.Instance;
            InitializeSeleniumBase(SeleniumSettingsInstance);
            Sa = SoftAssertions;
            InitializeTestData(TestContext);
            WriteScenarioDataToLog();
        } catch (Exception ex)
        {
            this.WriteEvent(LogEventType.Exception, $"{ex}");
            AutomationBaseCleanup();
            throw;
        }
    }

    internal void InitializeTestData(TestContext context)
    {
        var contextValue = context.Properties.TryGetValue(MemberSiteTestAttributes.Workflow.Description(), out var pValue) ? pValue?.ToString() : null;

        CurrentTest = context.TestName;
        FullyQualifiedTestClassName = context.FullyQualifiedTestClassName;
        SeleniumBaseInstance.ApplicationBaseUrl = LoginUrl.MemberSite.Description().FormatWith(TestEnvironment.Description());
        SeleniumBaseInstance.ApplicationBaseUri = new Uri(SeleniumBaseInstance.ApplicationBaseUrl);
        Workflow = contextValue.IsNullOrEmpty()
            ? LoginWorkflow.None
            : EnumHelpers.EnumToList<LoginWorkflow>().First(x => x.Description().HasValue(contextValue!));
        TestUser = MemberSiteTestUser.SetMemberByLoginWorkflow(this, Workflow);

    }

    internal static SeleniumSettings SeleniumSettingsInstance;
    internal static SoftAssertions Sa { get; set; }

    internal LoginWorkflow Workflow { get; private set; }
    internal MemberSiteTestUser TestUser { get; set; }
    internal WebStartupView WebStartup => CreatePageView<WebStartupView>();

    internal const string Line = "────────────────────────────────────────────────────────────────────────────────";

    private void ResetBrowser()
    {
        WebDriver.SwitchTo().NewWindow(WindowType.Window);

        var current = WebDriver.CurrentWindowHandle;

        WebDriver.WindowHandles.Except([current]).ForEach(handle => WebDriver.SwitchTo().Window(handle).Close());
        WebDriver.SwitchTo().Window(current);
        WebDriver.Manage().Window.Maximize();
    }

    private void WriteScenarioDataToLog()
    {
        const LogEventType logEventType = LogEventType.Information;
        const bool takeScreenShotsIsFalse = false;

        this.WriteEvent(logEventType, Line, takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"TestName: {FullyQualifiedTestClassName}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"Workflows: {Workflow.Description()}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"MemberId: {TestUser.MemberId}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"UserName: {TestUser.UserName}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, $"Full Name: {TestUser.FirstName} {TestUser.LastName}", takeScreenShotsIsFalse);
        this.WriteEvent(logEventType, Line, takeScreenShotsIsFalse);
    }
}
