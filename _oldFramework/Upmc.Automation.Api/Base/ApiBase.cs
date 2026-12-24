using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Domain.Base;

namespace Upmc.Automation.Api.Base;

/// <summary>
/// Provides a base class for API-related test classes, handling common test initialization,
/// cleanup, and shared configuration for API tests.
/// </summary>
[TestClass]
public class ApiBase : BaseTest
{
    /// <summary>
    /// api base uri
    /// </summary>
    public Uri ApiBaseUri { get; set; }

    /// <summary>
    /// default uri
    /// </summary>
    public Uri DefaultUri { get; set; }

    /// <summary>
    /// Cleans up the test environment after test execution.
    /// Evaluates the test outcome, processes log entries, and throws exceptions for failures.
    /// </summary>
    [TestCleanup]
    public void ApiBaseTestCleanup()
    {
        if (DomainSettings.ENABLE_OBSERVED_CALLS_RECORDER)
        {
            ObservedCallsRecorder.FlushRawArtifact();
            ObservedCallsRecorder.ClearCurrentTestCaseId();
        } else
        {
            Console.WriteLine("Observed calls recorder is disabled. ENABLE_OBSERVED_CALLS_RECORDER is false. Ensure ENABLE_OBSERVED_CALLS_RECORDER is set to true in the runsettings to enable observed calls recording.");
        }
        RunTestCleanup();
    }

    /// <summary>
    /// Initializes the test environment before test execution.
    /// Sets up security protocols and disables SSL certificate validation.
    /// </summary>
    [TestInitialize]
    public void ApiBaseTestInitialize()
    {
        Logging = new BaseLog([]);
        _ = new TestLogs(new BaseLog(Logging.GetLogEntries()));
        if (DomainSettings.ENABLE_OBSERVED_CALLS_RECORDER)
        {
            ObservedCallsRecorder.SetCurrentTestCaseId(TestContext.TestName);
        } else
        {
            Console.WriteLine("Observed calls recorder is disabled. ENABLE_OBSERVED_CALLS_RECORDER is false. Ensure ENABLE_OBSERVED_CALLS_RECORDER is set to true in the runsettings to enable observed calls recording.");
        }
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
    /// <param name="settings">Specifies which settings to apply (default is all settings).</param>
    public static void SetRunsettings(TestContext context, ApiSettingsToApply settings = ApiSettingsToApply.All)
    {
        SetDomainSettings(context);
        ApiSettings.SetSharedSettings(context.Properties, settings: settings);
    }
}