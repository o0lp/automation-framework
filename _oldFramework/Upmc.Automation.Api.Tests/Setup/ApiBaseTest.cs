using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.Setup;

[TestClass]
public class ApiBaseTest : ApiBase
{
    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext context)
    {
        // Default - runs all settings
        SetRunsettings(context);

        /*
        Below are all examples on how to run specific settings. 
        By default, all settings are applied.
        You can specify which settings to apply by using the ApiSettingsToApply enum and bitwise operations.

        // Run only specific settings
        SetRunsettings(context, settings: ApiSettingsToApply.Reporting | ApiSettingsToApply.Authentication);

        // Exclude Reporting
        SetRunsettings(context, settings: ApiSettingsToApply.All & ~ApiSettingsToApply.Reporting);

        // Run only one
        SetRunsettings(context, settings: ApiSettingsToApply.AzureDevOps);
        */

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

    [TestInitialize]
    public void SetApiBaseUris()
    {
        var uri = string.IsNullOrEmpty(FrameworkTestingSettings.JSON_PLACEHOLDER_URL) ? new Uri("http://localhost") : new Uri(FrameworkTestingSettings.JSON_PLACEHOLDER_URL);
        ApiBaseUri = uri;
        DefaultUri = uri;
    }
}