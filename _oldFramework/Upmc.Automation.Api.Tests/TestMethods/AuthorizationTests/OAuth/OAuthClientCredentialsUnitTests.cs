using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.AuthorizationTests.OAuth;

[TestClass]
public class OAuthClientCredentialsUnitTests : ApiBaseTest
{
    private static OAuthClientCredentials _clientCredentials;

    [ClassInitialize]
    public static void TestClassInitialize(TestContext context)
    {
        _ = new AuthenticationSettings(context.Properties);
        var appSettings = FrameworkTestingSettings
            .GetAppSettings()
            .GetCredentialByName("FormProcessingClientCredentials");
        _clientCredentials = new OAuthClientCredentials
        {
            ClientId = appSettings.ClientId,
            ClientIdSecret = appSettings.ClientSecret,
            Scope = appSettings.Scope,
            TenantId = appSettings.TenantId
        };
    }

    // Cannot run in parallel due to authentication settings state in this class being shared across tests and not reset between tests.
    // Since the settings are shared, if these tests run in parallel, they may interfere with each other by overwriting the shared settings.
    // This is only the case for framework testing where we manually set the AuthenticationSettings in the ClassInitialize method. In consumer usage.
    // This is not an issue because each team manages their own settings and typically runs tests sequentially in their pipelines.

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.OAuth, TestTrait.PR)]
    [TestCategory("ClientCredentials")]
    public async Task UpmchpDevClientCredentialsFlowAccessToken_Overwrite()
    {
        var accessToken = await OAuthToken.GetAccessTokenClientCredentials(new OAuthClientCredentials
        {
            ClientId = _clientCredentials.ClientId,
            ClientIdSecret = _clientCredentials.ClientIdSecret,
            Scope = _clientCredentials.Scope,
            TenantId = _clientCredentials.TenantId
        });
        Verify(accessToken).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Access Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.OAuth, TestTrait.PR)]
    [TestCategory("ClientCredentials")]
    public async Task UpmchpDevClientCredentialsFlowAccessToken_Variables()
    {
        AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_TENANT_ID = _clientCredentials.TenantId;
        AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_SCOPE = _clientCredentials.Scope;
        AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_CLIENT_ID = _clientCredentials.ClientId;
        AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET = _clientCredentials.ClientIdSecret;
        var accessToken = await OAuthToken.GetAccessTokenClientCredentials();
        Verify(accessToken).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Access Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.OAuth, TestTrait.PR)]
    [TestCategory("ClientCredentials")]
    public async Task GetBearerTokenClientCredentials()
    {
        var bearerToken = await OAuthToken.GetBearerTokenClientCredentials(new OAuthClientCredentials
        {
            ClientId = _clientCredentials.ClientId,
            ClientIdSecret = _clientCredentials.ClientIdSecret,
            Scope = _clientCredentials.Scope,
            TenantId = _clientCredentials.TenantId
        });
        Verify(bearerToken).IsNotNullOrEmpty("Verify Bearer Token Is Not Null");
        Verify(bearerToken.StartsWith("Bearer ")).IsTrue("Verify Bearer Token Has Bearer Prefix");
        Verify(TokenValidation.IsTokenValid(bearerToken.Substring("Bearer ".Length))).IsTrue("Verify Bearer Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.OAuth, TestTrait.PR)]
    [TestCategory("ClientCredentials")]
    public async Task GetAccessTokenWithFallback_UsesClientCredentials_WhenRopcIsNull()
    {
        var accessToken = await OAuthToken.GetAccessTokenWithFallback(b2c: null, clientCredentials: new OAuthClientCredentials
        {
            ClientId = _clientCredentials.ClientId,
            ClientIdSecret = _clientCredentials.ClientIdSecret,
            Scope = _clientCredentials.Scope,
            TenantId = _clientCredentials.TenantId
        });
        Verify(accessToken).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(accessToken)).IsTrue("Verify Access Token Is Valid");
    }
}
