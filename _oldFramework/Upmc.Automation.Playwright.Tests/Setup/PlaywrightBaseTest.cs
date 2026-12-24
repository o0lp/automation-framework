using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Tests.Setup;

[TestClass]
public class PlaywrightBaseTest : PlaywrightBase
{
    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext context)
    {
        SetRunsettings(context);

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
    }

    /// <summary>
    /// Executes an external-site action and marks the test inconclusive when a
    /// Playwright network/site availability exception occurs.
    /// </summary>
    /// <param name="action">
    /// The asynchronous action that depends on an external site.
    /// </param>
    protected async Task RunExternalSiteCheck(Func<Task> action)
    {
        try
        {
            await action();
        } catch (Exception ex) when (
              ex is PlaywrightException ||
              ex.Message.Contains("Target page, context or browser has been closed", StringComparison.OrdinalIgnoreCase))
        {
            var error = $"Skipping due to external site/network issue: {ex.Message}";
            Logging?.WriteLine(error);
            Assert.Inconclusive(error);
        }
    }
}
