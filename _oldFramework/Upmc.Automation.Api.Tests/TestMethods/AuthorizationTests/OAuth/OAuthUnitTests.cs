using System.IdentityModel.Tokens.Jwt;
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Tests.TestMethods.AuthorizationTests.OAuth;

[TestClass]
[TestCategory<TestTrait>(TestTrait.Api, TestTrait.Authorization, TestTrait.OAuth, TestTrait.PR)]
public class OAuthUnitTests : ApiBaseTest
{
    [ClassCleanup]
    public static void ResetRunsettings(TestContext context)
    {
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
        // IMPORTANT: FRAMEWORK TESTING SETUP - NOT FOR CONSUMER USE
        // ═══════════════════════════════════════════════════════════════════════════════════════════════
        SetRunsettings(context);
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Admin Portal OAuth Token")]
    [TestCategory<TestTrait>(TestTrait.B2C)]
    public async Task GetAdminPortalOAuthToken()
    {
        var adminPortalOAuthToken = await OAuthToken.GetAdminPortalOAuthToken();
        Verify(adminPortalOAuthToken.access_token).IsNotNullOrEmpty("Verify Access Token Is Not Null");
        Verify(adminPortalOAuthToken.id_token).IsNotNullOrEmpty("Verify Id Token Is Not Null");
        Verify(adminPortalOAuthToken.token_type).Equals("Bearer", "Verify Token Type Is Bearer");
        Verify(TokenValidation.IsTokenValid(adminPortalOAuthToken.access_token)).IsTrue("Verify Access Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Admin Portal Id Token")]
    [TestCategory<TestTrait>(TestTrait.B2C)]
    public async Task GetAdminPortalIdToken()
    {
        var idToken = await OAuthToken.GetAdminPortalIdToken();
        Verify(TokenValidation.IsTokenValid(idToken)).IsTrue("Verify Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Work Partners Absence Monitor Id Token")]
    [TestCategory<TestTrait>(TestTrait.B2C)]
    public async Task GetWorkPartnersAbsenceMonitorIdToken()
    {
        var wpAbsenceMonitorIdToken = await OAuthToken.GetWorkPartnersAbsenceMonitorIdToken();
        Verify(wpAbsenceMonitorIdToken).IsNotNullOrEmpty("Verify Id Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(wpAbsenceMonitorIdToken)).IsTrue("Verify Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Work Partners Consumer Portal Id Token")]
    [TestCategory<TestTrait>(TestTrait.B2C)]
    public async Task GetWorkPartnersConsumerPortalIdToken()
    {
        var wpConsumerPortalIdToken = await OAuthToken.GetWorkPartnersConsumerPortalIdToken();
        Verify(wpConsumerPortalIdToken).IsNotNullOrEmpty("Verify Id Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(wpConsumerPortalIdToken)).IsTrue("Verify Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Member Site Id Token")]
    [TestCategory<TestTrait>(TestTrait.B2C)]
    public async Task GetMemberSiteIdToken()
    {
        var memberSiteIdToken = await OAuthToken.GetMemberSiteIdToken();
        Verify(memberSiteIdToken).IsNotNullOrEmpty("Verify Id Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(memberSiteIdToken)).IsTrue("Verify Id Token Is Valid");
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Medical Member, Dental/Vision Delegated Access Token")]
    [TestCategory<TestTrait>(TestTrait.B2C)]
    public async Task GetDelegatedAccessToken()
    {
        const string memberId = "01538758401";
        const string dvMemberId = "10054180801";
        var jwtToken = await OAuthToken.GetDelegatedAccessToken(
            memberId: memberId,
            dvMemberId: dvMemberId);
        Verify(jwtToken).IsNotNullOrEmpty("Verify Delegated Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(jwtToken!)).IsTrue("Verify Delegated Access Token Is Valid");

        var token = new JwtSecurityTokenHandler().ReadJwtToken(jwtToken);
        var medicalMemberIdWithTpa = token.Claims
            .FirstOrDefault(claim => claim.Type == "medical_member_id_with_tpa")?.Value;

        var dvMemberIdWithTpa = token.Claims
            .FirstOrDefault(claim => claim.Type == "dv_member_id_with_tpa")?.Value;

        Verify(medicalMemberIdWithTpa).Equals(
            $"{memberId}0000010000010001",
            "Verify Medical Member ID With TPA");

        Verify(dvMemberIdWithTpa).Equals(
            $"{dvMemberId}0000010000010002",
            "Verify Dental/Vision Member ID With TPA");
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Medical Member Delegated Access Token")]
    [TestCategory<TestTrait>(TestTrait.B2C)]
    public async Task GetMedicalMemberDelegatedAccessToken()
    {
        var jwtToken = await OAuthToken.GetMedicalMemberDelegatedAccessToken();
        Verify(jwtToken).IsNotNullOrEmpty("Verify Delegated Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(jwtToken!)).IsTrue("Verify Delegated Access Token Is Valid");

        var token = new JwtSecurityTokenHandler().ReadJwtToken(jwtToken);
        var medicalMemberIdWithTpa = token.Claims
            .FirstOrDefault(claim => claim.Type == "medical_member_id_with_tpa")?.Value;

        Verify(medicalMemberIdWithTpa).Equals(
            "000000001010000010000010001",
            "Verify Medical Member ID With TPA");
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Dental/Vision Member Delegated Access Token")]
    [TestCategory<TestTrait>(TestTrait.B2C)]
    public async Task GetDentalVisionMemberDelegatedAccessToken()
    {
        var jwtToken = await OAuthToken.GetDentalVisionMemberDelegatedAccessToken();
        Verify(jwtToken).IsNotNullOrEmpty("Verify Delegated Access Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(jwtToken!)).IsTrue("Verify Delegated Access Token Is Valid");

        var token = new JwtSecurityTokenHandler().ReadJwtToken(jwtToken);
        var medicalMemberIdWithTpa = token.Claims
            .FirstOrDefault(claim => claim.Type == "medical_member_id_with_tpa")?.Value;

        Verify(medicalMemberIdWithTpa).IsNotNullOrEmpty("Verify Medical Member ID With TPA");

        var dvMemberIdWithTpa = token.Claims
            .FirstOrDefault(claim => claim.Type == "dv_member_id_with_tpa")?.Value;

        Verify(dvMemberIdWithTpa).IsNotNullOrEmpty("Verify Dental/Vision Member ID With TPA");
    }

    [DoNotParallelize]
    [TestMethod, Description("Verify Employer Place Aca Token")]
    [TestCategory<TestTrait>(TestTrait.SalesForce, TestTrait.B2C)]
    public async Task API_GetEmployerPlaceIdToken()
    {
        var employerPlaceAcaIdToken = await OAuthToken.GetEmployerPlaceAcaIdToken();
        Verify(employerPlaceAcaIdToken).IsNotNullOrEmpty("Verify Employer Place Aca Id Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(employerPlaceAcaIdToken)).IsTrue("Verify Employer Place Aca Id Token Is Valid");

        // Wait for the token to be fully processed and available for use in subsequent API calls.
        await ApplicationTimeouts.MediumLong.WaitAsync();

        var employerPlaceMuwIdToken = await OAuthToken.GetEmployerPlaceMuwIdToken();
        Verify(employerPlaceMuwIdToken).IsNotNullOrEmpty("Verify Employer Place Muw Id Token Is Not Null");
        Verify(TokenValidation.IsTokenValid(employerPlaceMuwIdToken)).IsTrue("Verify Employer Place Muw Id Token Is Valid");
    }

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    {
        SalesForceSettings.SALES_FORCE_TOTP_THROW_ON_ERROR = false;
    }
}
