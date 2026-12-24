using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Authentication.Authorization;
using Upmc.Automation.Api.Authentication.Authorization.DelegatedAccessTokens.V1.Models;

// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Tests.TestMethods.AuthorizationTests.DelegatedAccessTokens;

[TestClass]
public class DelegatedAccessTokensUnitTests : ApiBaseTest
{
    [ClassCleanup]
    public static void ResetRunsettings(TestContext context)
    {
        // ══════════════════════════════════════════════════════════════════════════════════════════════════
        // IMPORTANT: FRAMEWORK TESTING SETUP - NOT FOR CONSUMER USE
        // ══════════════════════════════════════════════════════════════════════════════════════════════════
        SetRunsettings(context);
    }

    static string _idTokenAdminPortal;

    private const string _medicalMemberIdWithTpa = "003286501010000010000010001";
    private const string _medicaidChipMemberIdWithTpa = "0168411780000010000010001";

    [ClassInitialize]
    public static async Task TestClassInitialize(TestContext context)
    {
        _ = new AuthenticationSettings(context.Properties);
        _idTokenAdminPortal = await OAuthToken.GetIdTokenB2C(new OAuthB2C
        {
            BaseUrl = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_BASE_URL,
            ClientId = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_CLIENT_ID,
            UserName = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_USERNAME,
            Password = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_PASSWORD,
            PolicyName = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_POLICY_NAME,
            Prompt = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_PROMPT,
            RedirectUri = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_REDIRECT_URL,
            Scope = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_SCOPE,
            TenantId = AdminPortalSettings.ADMIN_PORTAL_OAUTH_B2C_TENANT_ID
        });
    }

    // Cannot run in parallel due to authentication settings state in this class being shared across tests and not reset between tests.
    // Since the settings are shared, if these tests run in parallel, they may interfere with each other by overwriting the shared settings.
    // This is only the case for framework testing where we manually set the AuthenticationSettings in the ClassInitialize method. In consumer usage.
    // This is not an issue because each team manages their own settings and typically runs tests sequentially in their pipelines.

    // -------------------------------------------------------------------------
    // Member Services Rep
    // -------------------------------------------------------------------------

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.DelegatedAccessToken, TestTrait.PR)]
    [TestCategory("DelegatedAccessTokens")]
    public async Task GetDelegatedAccessToken_ReturnsJwt()
    {
        var request = new GenerateDelegatedAccessTokenRequest
        {
            MedicalMemberIdWithTpa = _medicalMemberIdWithTpa,
        };

        var jwt = await AuthorizationToken.GetDelegatedAccessToken(request, _idTokenAdminPortal);

        Verify(jwt).IsNotNullOrEmpty("Verify Delegated Access Token JWT Is Not Null");
        Verify(TokenValidation.IsTokenValid(jwt)).IsTrue("Verify Delegated Access Token JWT Is Valid");
    }

    // -------------------------------------------------------------------------
    // Employer
    // -------------------------------------------------------------------------

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.DelegatedAccessToken, TestTrait.PR)]
    [TestCategory("DelegatedAccessTokens")]
    public async Task GetDelegatedAccessTokenForEmployer_ReturnsJwt()
    {
        var request = new GenerateDelegatedAccessTokenForEmployerRequest
        {
            GroupNumber = "GROUP_NUMBER",
            SubGroupNumber = "SUB_GROUP_NUMBER"
        };

        var jwt = await AuthorizationToken.GetDelegatedAccessTokenForEmployer(request, _idTokenAdminPortal);

        Verify(jwt).IsNotNullOrEmpty("Verify Employer Delegated Access Token JWT Is Not Null");
        Verify(TokenValidation.IsTokenValid(jwt)).IsTrue("Verify Employer Delegated Access Token JWT Is Valid");
    }

    // -------------------------------------------------------------------------
    // Associated Member
    // -------------------------------------------------------------------------

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.DelegatedAccessToken, TestTrait.PR, TestTrait.Fail)]
    [TestCategory("DelegatedAccessTokens")]
    public async Task GetDelegatedAccessTokenForAssociatedMember_ReturnsJwt()
    {
        var request = new GenerateDATForAssociatedMemberRequest
        {
            MedicalMemberIdWithTpa = _medicalMemberIdWithTpa
        };

        var jwt = await AuthorizationToken.GetDelegatedAccessTokenForAssociatedMember(request, _idTokenAdminPortal, throwOnFailure: false);

        Verify(jwt).IsNotNullOrEmpty("Verify Associated Member Delegated Access Token JWT Is Not Null");
        Verify(TokenValidation.IsTokenValid(jwt)).IsTrue("Verify Associated Member Delegated Access Token JWT Is Valid");
    }

    // -------------------------------------------------------------------------
    // Associated Medicaid CHIP Member
    // -------------------------------------------------------------------------

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.DelegatedAccessToken, TestTrait.PR, TestTrait.Fail)]
    [TestCategory("DelegatedAccessTokens")]
    public async Task GetDelegatedAccessTokenForAssociatedMedicaidChipMember_ReturnsJwt()
    {
        var request = new GenerateDATForAssociatedMedicaidChipMemberRequest
        {
            // MEDICAID_CHIP_MEDICAL_MEMBER_ID_WITH_TPA
            MedicalMemberIdWithTpa = _medicaidChipMemberIdWithTpa
        };

        var jwt = await AuthorizationToken.GetDelegatedAccessTokenForAssociatedMedicaidChipMember(request, _idTokenAdminPortal, throwOnFailure: false);

        Verify(jwt).IsNotNullOrEmpty("Verify Medicaid CHIP Delegated Access Token JWT Is Not Null");
        Verify(TokenValidation.IsTokenValid(jwt)).IsTrue("Verify Medicaid CHIP Delegated Access Token JWT Is Valid");
    }

    // -------------------------------------------------------------------------
    // Header override
    // -------------------------------------------------------------------------

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.DelegatedAccessToken, TestTrait.PR)]
    [TestCategory("DelegatedAccessTokens")]
    public async Task GetDelegatedAccessToken_WithHeaderOverrides_ReturnsJwt()
    {
        var request = new GenerateDelegatedAccessTokenRequest
        {
            MedicalMemberIdWithTpa = _medicalMemberIdWithTpa
        };

        var jwt = await AuthorizationToken.GetDelegatedAccessToken(
            request,
            _idTokenAdminPortal,
            ocpApimSubscriptionKey: AuthenticationSettings.AUTHORIZATION_SVC_OCP_APIM_SUBSCRIPTION_KEY,
            apiKey: AuthenticationSettings.AUTHORIZATION_SVC_API_KEY);

        Verify(jwt).IsNotNullOrEmpty("Verify Delegated Access Token JWT With Header Overrides Is Not Null");
        Verify(TokenValidation.IsTokenValid(jwt)).IsTrue("Verify Delegated Access Token JWT With Header Overrides Is Valid");
    }
}
