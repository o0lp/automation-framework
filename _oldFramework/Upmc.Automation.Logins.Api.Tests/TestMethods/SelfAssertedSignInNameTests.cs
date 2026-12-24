using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;

namespace Upmc.Automation.Logins.Api.Tests.TestMethods;

[TestClass]
public class SelfAssertedSignInNameTests : LoginsApiTestsBase
{
    [ClassCleanup]
    public static void ResetRunsettings(TestContext context)
    {
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
        // IMPORTANT: FRAMEWORK TESTING SETUP - NOT FOR CONSUMER USE
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
        SetRunsettings(context);
    }

    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
        // IMPORTANT: FRAMEWORK TESTING SETUP - NOT FOR CONSUMER USE
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
        // 
        // This manual setup using FrameworkTestingSettings is ONLY required for framework internal testing.
        // 
        // CONSUMER USAGE (Your Teams):
        // -----------------------------
        // If you are consuming this framework as a NuGet package, you DO NOT need this code!
        // Simply add the OAuth settings to your .runsettings file, and AuthenticationSettings will
        // automatically load them. The framework handles the configuration for you.
        // 
        // Example consumer .runsettings:
        //   <OAUTH_ROPC_USER_NAME>user@example.com</OAUTH_ROPC_USER_NAME>
        //   <OAUTH_ROPC_USER_PASSWORD>YourPassword</OAUTH_ROPC_USER_PASSWORD>
        //   <OAUTH_ROPC_CLIENT_ID>12345678-1234-1234-1234-123456789012</OAUTH_ROPC_CLIENT_ID>
        //   ... etc.
        //
        // FRAMEWORK TESTING CONTEXT:
        // --------------------------
        // The automation framework repository does NOT have access to individual Azure DevOps variable
        // groups that consumer teams use (e.g., your team's specific credentials and app registrations).
        // Therefore, we must manually populate AuthenticationSettings from FrameworkTestingSettings
        // to test the OAuth authentication methods defined in this framework.
        //
        // Consumer teams have their credentials in Azure DevOps variable groups which populate their
        // .runsettings files automatically during pipeline execution. Since this is the framework repo,
        // we use FrameworkTestingSettings to retrieve test credentials and manually set them here.
        //
        // TL;DR: This is framework infrastructure code - ignore it when using the framework in your projects!

        // Retrieve framework test credentials from FrameworkTestingSettings
        var absenceMonitorAppSettings = FrameworkTestingSettings
           .GetAppSettings()
           .GetCredentialByName("AbsenceMonitorTstRopc");

        // Manually populate AuthenticationSettings for framework testing
        // (Consumers don't need this - their settings auto-load from .runsettings)
        AuthenticationSettings.OAUTH_B2C_USERNAME = absenceMonitorAppSettings.Username;
        AuthenticationSettings.OAUTH_B2C_PASSWORD = absenceMonitorAppSettings.Password;
        AuthenticationSettings.OAUTH_B2C_POLICY_NAME = absenceMonitorAppSettings.Policy;
        AuthenticationSettings.OAUTH_B2C_PROMPT = absenceMonitorAppSettings.Prompt;
        AuthenticationSettings.OAUTH_B2C_REDIRECT_URL = absenceMonitorAppSettings.RedirectUri;
        AuthenticationSettings.OAUTH_B2C_TENANT_ID = absenceMonitorAppSettings.TenantId;
        AuthenticationSettings.OAUTH_B2C_SCOPE = absenceMonitorAppSettings.Scope;
        AuthenticationSettings.OAUTH_B2C_CLIENT_ID = absenceMonitorAppSettings.ClientId;
        AuthenticationSettings.OAUTH_B2C_BASE_URL = absenceMonitorAppSettings.BaseUrl;
        //
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
    }

    // Cannot run in parallel due to authentication settings state in this class being shared across tests and not reset between tests.
    // Since the settings are shared, if these tests run in parallel, they may interfere with each other by overwriting the shared settings.
    // This is only the case for framework testing where we manually set the AuthenticationSettings in the ClassInitialize method. In consumer usage.
    // This is not an issue because each team manages their own settings and typically runs tests sequentially in their pipelines.

    [DoNotParallelize]
    [TestMethod, Description("Can get a 3 step token using client credentials")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.ApplicationAuthentication, LoginApiTrait.LoginsApi, LoginApiTrait.MemberSiteAuthentication, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public async Task CanAuthorizeSelfAssertedSignInNameRunsettings()
    {
        // This test relies on the values set in the .runsettings file for the Absence Monitor user. If those values are not set or are incorrect, this test will fail. Please ensure that the .runsettings file is properly configured before running this test.
        var token = await OAuthToken.GetIdTokenFromSelfAssertedConfirmedB2C(OAuthQueryParamsType.SelfAssertedSignInName);
        TokenValidation.IsTokenValid(token).Should().BeTrue();
    }

    [DoNotParallelize]
    [TestMethod, Description("Can get a 3 step token using client credentials")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.ApplicationAuthentication, LoginApiTrait.LoginsApi, LoginApiTrait.MemberSiteAuthentication, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public async Task CanAuthorizeSelfAssertedSignInNameB2C()
    {
        // This test relies on the values set in the .runsettings file for the Absence Monitor user. If those values are not set or are incorrect, this test will fail. Please ensure that the .runsettings file is properly configured before running this test.
        var b2c = new OAuthB2C
        {
            BaseUrl = AuthenticationSettings.OAUTH_B2C_BASE_URL,
            ClientId = AuthenticationSettings.OAUTH_B2C_CLIENT_ID,
            Password = AuthenticationSettings.OAUTH_B2C_PASSWORD,
            PolicyName = AuthenticationSettings.OAUTH_B2C_POLICY_NAME,
            Prompt = AuthenticationSettings.OAUTH_B2C_PROMPT,
            RedirectUri = AuthenticationSettings.OAUTH_B2C_REDIRECT_URL,
            TenantId = AuthenticationSettings.OAUTH_B2C_TENANT_ID,
            Scope = AuthenticationSettings.OAUTH_B2C_SCOPE,
            UserName = AuthenticationSettings.OAUTH_B2C_USERNAME
        };
        var token = await OAuthToken.GetIdTokenFromSelfAssertedConfirmedB2C(OAuthQueryParamsType.SelfAssertedSignInName, b2c);
        TokenValidation.IsTokenValid(token).Should().BeTrue();
    }
}