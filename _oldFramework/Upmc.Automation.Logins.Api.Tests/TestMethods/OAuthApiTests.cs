using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;

namespace Upmc.Automation.Logins.Api.Tests.TestMethods;

[TestClass]
public sealed class OAuthApiTests : LoginsApiTestsBase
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
        _ = new AuthenticationSettings(context.Properties);
        var appSettings = FrameworkTestingSettings
            .GetAppSettings()
            .GetCredentialByName("GraphApiClientCredentials");
        AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_TENANT_ID = appSettings.TenantId;
        AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_SCOPE = appSettings.Scope;
        AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_CLIENT_ID = appSettings.ClientId;
        AuthenticationSettings.OAUTH_CLIENT_CREDENTIALS_CLIENT_ID_SECRET = appSettings.ClientSecret;
    }

    [TestMethod, Description("Can get an OAuth token using client credentials")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.LoginsApi, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public void CanAuthorizeOAuthAsync()
    {
        var result = OAuthToken.GetOAuthTokenClientCredentials().Result;
        result.access_token.Should().NotBeNullOrEmpty();
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}")
            .AppendLine(Line)
            .AppendLine($"access_token: {result.access_token}")
            .AppendLine($"token_type: {result.token_type}")
            .AppendLine($"expires_in: {result.expires_in}")
            .AppendLine($"ext_expires_in: {result.ext_expires_in}")
            .AppendLine($"refresh_token: {result.refresh_token}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Can get an OAuth token using client credentials")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.LoginsApi, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public void CanGetOAuthToken()
    {
        var result = OAuthToken.GetOAuthTokenClientCredentials().Result;
        result.access_token.Should().NotBeNullOrEmpty();
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}")
            .AppendLine(Line)
            .AppendLine($"access_token: {result.access_token}")
            .AppendLine($"token_type: {result.token_type}")
            .AppendLine($"expires_in: {result.expires_in}")
            .AppendLine($"ext_expires_in: {result.ext_expires_in}")
            .AppendLine($"refresh_token: {result.refresh_token}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Can get an OAuth token using a Dictionary asynchronously")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.LoginsApi, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public void CanGetTokenFromDictionary()
    {
        var result = OAuthToken.GetOAuthTokenClientCredentials().Result;
        result.access_token.Should().NotBeNull();
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}")
            .AppendLine(Line)
            .AppendLine($"access_token: {result.access_token}")
            .AppendLine($"token_type: {result.token_type}")
            .AppendLine($"expires_in: {result.expires_in}")
            .AppendLine($"ext_expires_in: {result.ext_expires_in}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Can get an OAuth token using a Dictionary asynchronously")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.LoginsApi, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public async Task CanGetTokenFromDictionaryAsync()
    {
        var result = await OAuthToken.GetOAuthTokenClientCredentials();
        result.access_token.Should().NotBeNull();
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}")
            .AppendLine(Line)
            .AppendLine($"access_token: {result.access_token}")
            .AppendLine($"token_type: {result.token_type}")
            .AppendLine($"expires_in: {result.expires_in}")
            .AppendLine($"ext_expires_in: {result.ext_expires_in}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Can get an OAuth token using a Dictionary")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.LoginsApi, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public async Task CanGetTokenFromListOfKeyValuePairsAsync()
    {
        var result = await OAuthToken.GetOAuthTokenClientCredentials();
        result.access_token.Should().NotBeNull();
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}")
            .AppendLine(Line)
            .AppendLine($"access_token: {result.access_token}")
            .AppendLine($"token_type: {result.token_type}")
            .AppendLine($"expires_in: {result.expires_in}")
            .AppendLine($"ext_expires_in: {result.ext_expires_in}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Can get an OAuth token string using a Dictionary")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.LoginsApi, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public async Task CanGetTokenStringFromDictionary()
    {
        var result = await OAuthToken.GetAccessTokenClientCredentials();
        result.Should().NotBeNullOrEmpty();
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}")
            .AppendLine(Line)
            .AppendLine($"access_token: {result}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Can get an OAuth token string using a Dictionary")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.LoginsApi, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public async Task CanGetTokenStringFromListOfKeyValuePairs()
    {
        var result = await OAuthToken.GetAccessTokenClientCredentials();
        result.Should().NotBeNullOrEmpty();
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}")
            .AppendLine(Line)
            .AppendLine($"access_token: {result}")
            .AppendLine(Line);
    }
}