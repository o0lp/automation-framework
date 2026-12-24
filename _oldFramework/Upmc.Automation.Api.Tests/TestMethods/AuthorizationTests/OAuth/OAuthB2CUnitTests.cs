using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Authentication.UserSessions;

// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Tests.TestMethods.AuthorizationTests.OAuth;

[TestClass]
[TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.OAuth, TestTrait.PR, TestTrait.B2C)]
public class OAuthB2CUnitTests : ApiBaseTest
{
    [ClassCleanup]
    public static void ResetRunsettings(TestContext context)
    {
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
        // IMPORTANT: FRAMEWORK TESTING SETUP - NOT FOR CONSUMER USE
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
        SetRunsettings(context);
    }

    static OAuthB2C _b2cDev;
    static OAuthB2C _b2cDevAmbulatory;

    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        _ = new AuthenticationSettings(context.Properties);

        var appSettingsDev = FrameworkTestingSettings
            .GetAppSettings()
            .GetCredentialByName("UpmchpDevRopc");
        _b2cDev = new OAuthB2C
        {
            UserName = appSettingsDev.Username,
            Password = appSettingsDev.Password,
            ClientId = appSettingsDev.ClientId,
            PolicyName = appSettingsDev.Policy,
            Prompt = appSettingsDev.Prompt,
            Scope = appSettingsDev.Scope,
            TenantId = appSettingsDev.TenantId,
            RedirectUri = appSettingsDev.RedirectUri,
            BaseUrl = appSettingsDev.BaseUrl
        };

        var appSettingsDevAmbulatory = FrameworkTestingSettings
            .GetAppSettings()
            .GetCredentialByName("UpmchpDevAmbulatoryRopc");
        _b2cDevAmbulatory = new OAuthB2C
        {
            UserName = appSettingsDevAmbulatory.Username,
            Password = appSettingsDevAmbulatory.Password,
            ClientId = appSettingsDevAmbulatory.ClientId,
            PolicyName = appSettingsDevAmbulatory.Policy,
            Prompt = appSettingsDevAmbulatory.Prompt,
            Scope = appSettingsDevAmbulatory.Scope,
            TenantId = appSettingsDevAmbulatory.TenantId,
            RedirectUri = appSettingsDevAmbulatory.RedirectUri,
            BaseUrl = appSettingsDevAmbulatory.BaseUrl
        };
    }
    // Cannot run in parallel due to authentication settings state in this class being shared across tests and not reset between tests.
    // Since the settings are shared, if these tests run in parallel, they may interfere with each other by overwriting the shared settings.
    // This is only the case for framework testing where we manually set the AuthenticationSettings in the ClassInitialize method. In consumer usage.
    // This is not an issue because each team manages their own settings and typically runs tests sequentially in their pipelines.

    [DoNotParallelize]
    [TestMethod]
    public async Task GetAccessAndRefreshTokenB2C()
    {
        var (accessToken, refreshToken) = await OAuthToken.GetAccessAndRefreshTokenB2C();
        Verify(accessToken).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(refreshToken).IsNotNullOrEmpty("Verify Refresh Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Access Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetAccessTokenAmbulatory()
    {
        var accessToken = await OAuthToken.GetAccessTokenB2C(new OAuthB2C
        {
            UserName = _b2cDevAmbulatory.UserName,
            Password = _b2cDevAmbulatory.Password,
            BaseUrl = _b2cDevAmbulatory.BaseUrl,
            ClientId = _b2cDevAmbulatory.ClientId,
            PolicyName = _b2cDevAmbulatory.PolicyName,
            Scope = _b2cDevAmbulatory.Scope,
            TenantId = _b2cDevAmbulatory.TenantId
        });

        Verify(accessToken).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Access Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetAccessTokenB2C()
    {
        var accessToken = await OAuthToken.GetAccessTokenB2C();
        Verify(accessToken).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Access Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetAccessTokenWithFallback_UsesB2C_WhenB2CProvided()
    {
        var accessToken = await OAuthToken.GetAccessTokenWithFallback(b2c: new OAuthB2C
        {
            UserName = _b2cDev.UserName,
            Password = _b2cDev.Password,
            BaseUrl = _b2cDev.BaseUrl,
            ClientId = _b2cDev.ClientId,
            PolicyName = _b2cDev.PolicyName,
            Scope = _b2cDev.Scope,
            TenantId = _b2cDev.TenantId
        });
        Verify(accessToken).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Access Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetAllTokensB2C()
    {
        var tokenDetails = await OAuthToken.GetAllTokensB2C();
        Verify(tokenDetails.access_token).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(tokenDetails.refresh_token).IsNotNullOrEmpty("Verify Refresh Token Is Not Null");
        Verify(tokenDetails.id_token).IsNotNullOrEmpty("Verify Id Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(tokenDetails.access_token)).IsTrue("Verify Access Token Is Valid");
        Verify(TokenValidation.IsTokenValid(tokenDetails.id_token)).IsTrue("Verify Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetBearerAccessTokenB2C()
    {
        var bearerToken = await OAuthToken.GetBearerAccessTokenB2C();
        Verify(bearerToken).IsNotNullOrEmpty("Verify Bearer Access Token Is Not Null");
        Verify(bearerToken.StartsWith("Bearer ")).IsTrue("Verify Bearer Access Token Has Bearer Prefix");
        Verify(TokenValidation.IsTokenValid(bearerToken.Substring("Bearer ".Length))).IsTrue("Verify Bearer Access Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetBearerIdTokenB2C()
    {
        var bearerToken = await OAuthToken.GetBearerIdTokenB2C();
        Verify(bearerToken).IsNotNullOrEmpty("Verify Bearer Id Token Is Not Null");
        Verify(bearerToken.StartsWith("Bearer ")).IsTrue("Verify Bearer Id Token Has Bearer Prefix");
        Verify(TokenValidation.IsTokenValid(bearerToken.Substring("Bearer ".Length))).IsTrue("Verify Bearer Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetIdToken()
    {
        var idToken = await OAuthToken.GetIdTokenB2C();
        Verify(idToken).IsNotNullOrEmpty("Verify Id Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(idToken)).IsTrue("Verify Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetPostAuthRouteUrl()
    {
        var (loginUrl, sessionDetails) = await OAuthToken.GetPostAuthRouteLoginDetailsB2C(FrameworkTestingSettings.HP_WEB_URL, "20", FrameworkTestingSettings.HP_SVC_URL);

        Console.WriteLine(loginUrl);
        Verify(loginUrl).IsNotNullOrEmpty("Verify Azure Login Url Is Not Null");
        Verify(sessionDetails.UserSessionId).IsNotNullOrEmpty("Verify UserSessionId Is Not Null");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetRefreshToken()
    {
        var refreshToken = await OAuthToken.GetRefreshTokenB2C();
        Verify(refreshToken).IsNotNullOrEmpty("Verify Refresh Token Is Not Null");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetUserSessionsApplicationId20()
    {
        var accessToken = await OAuthToken.GetAccessTokenB2C();
        var bearerToken = $"Bearer {accessToken}";
        var (userSessionId, _) = await UserSessions.GetUserSessionDetails(bearerToken, "20", FrameworkTestingSettings.HP_SVC_URL);
        Verify(userSessionId).IsNotNullOrEmpty("Verify SessionId Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task GetUserSessionsApplicationId21()
    {
        var accessToken = await OAuthToken.GetAccessTokenB2C();
        var bearerToken = $"Bearer {accessToken}";
        var (userSessionId, _) = await UserSessions.GetUserSessionDetails(bearerToken, "21", FrameworkTestingSettings.HP_ADMIN_SVC_URL);
        Verify(userSessionId).IsNotNullOrEmpty("Verify SessionId Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    public async Task UpmchpB2CFlowAccessToken()
    {
        var accessToken = await OAuthToken.GetAccessTokenB2C(new OAuthB2C
        {
            UserName = _b2cDev.UserName,
            Password = _b2cDev.Password,
            BaseUrl = _b2cDev.BaseUrl,
            ClientId = _b2cDev.ClientId,
            PolicyName = _b2cDev.PolicyName,
            Scope = _b2cDev.Scope,
            TenantId = _b2cDev.TenantId
        });

        Verify(accessToken).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Access Token Is Valid");
    }
}
