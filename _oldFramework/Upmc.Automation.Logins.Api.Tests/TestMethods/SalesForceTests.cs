using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;

// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Logins.Api.Tests.TestMethods;

[TestClass]
[TestCategory<TestTrait>(TestTrait.SalesForce)]
[DoNotParallelize]
public class SalesForceTests : LoginsApiTestsBase
{
    [TestMethod, Description("Can get token using SalesForce and client credentials using default runsettings values")]
    [TestCategory<LoginApiTrait>(LoginApiTrait.ApplicationAuthentication, LoginApiTrait.LoginsApi, LoginApiTrait.EmployerPlaceACAAuthentication, LoginApiTrait.OAuth, LoginApiTrait.Smoke)]
    public async Task API_CanGetTokenUsingSalesForceAuthenticationRunsettings()
    {
        // Get token using default runsettings values for SalesForce authentication
        var token = await SalesForceToken.GetIdToken();
        Verify(TokenValidation.IsTokenValid(token)).IsTrue("Verify Employer Place Aca Id Token Is Valid");

        // Wait for the token to be fully processed and available for use in subsequent API calls.
        await ApplicationTimeouts.MediumLong.WaitAsync();

        // Get token using custom b2c values for SalesForce authentication
        var b2cAca = new OAuthB2C
        {
            UserName = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_USERNAME,
            Password = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_PASSWORD,
            ClientId = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_CLIENT_ID,
            PolicyName = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_POLICY_NAME,
            Prompt = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_PROMPT,
            Scope = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_SCOPE,
            TenantId = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_TENANT_ID,
            RedirectUri = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_REDIRECT_URL,
            BaseUrl = EmployerPlaceSettings.EMPLOYER_PLACE_OAUTH_B2C_BASE_URL
        };
        var tokenAca = await SalesForceToken.GetIdToken(b2cAca);
        Verify(TokenValidation.IsTokenValid(tokenAca)).IsTrue("Verify Employer Place Aca Id Token Is Valid");

        // Wait for the token to be fully processed and available for use in subsequent API calls.
        await ApplicationTimeouts.MediumLong.WaitAsync();

        // Get token using custom b2c values for SalesForce authentication
        var b2cMuw = new OAuthB2C
        {
            UserName = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_USERNAME,
            Password = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_PASSWORD,
            ClientId = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_CLIENT_ID,
            PolicyName = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_POLICY_NAME,
            Prompt = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_PROMPT,
            Scope = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_SCOPE,
            TenantId = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_TENANT_ID,
            RedirectUri = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_REDIRECT_URL,
            BaseUrl = EmployerPlaceMuwSettings.EMPLOYER_PLACE_MUW_OAUTH_B2C_BASE_URL
        };
        var tokenMuw = await SalesForceToken.GetIdToken(b2cMuw, employerPlaceType: EmployerPlaceType.Muw);
        Verify(TokenValidation.IsTokenValid(tokenMuw)).IsTrue("Verify Employer Place Muw Id Token Is Valid");
    }

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    {
        SalesForceSettings.SALES_FORCE_TOTP_THROW_ON_ERROR = false;
    }
}