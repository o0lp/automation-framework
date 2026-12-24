using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Settings;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestCategory<TestTrait>(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.SalesForce)]
[TestClass]
[DoNotParallelize]
public class SalesForcePlaywrightTests : PlaywrightBaseTest
{
    private static string _authenticatedState;
    private static bool _authenticationFailed;
    protected override bool UseSharedStorageState => true;
    protected override string SharedStorageState => _authenticatedState;

    [TestInitialize]
    public async Task InitializeSalesForceSession()
    {
        TraceOnPass = true;

        if (_authenticatedState == null)
        {
            await AuthenticateAndSaveState();
            return;
        }

        await RunExternalSiteCheck(async () => await Page.Goto(FrameworkTestingSettings.EMPLOYER_PLACE_URL));

        // A visible username field indicates the saved session expired; do not retry an MFA challenge.
        if (await Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Username" }).IsVisibleAsync())
        {
            _authenticatedState = null;
            await Page.Context.ClearCookiesAsync();
            await AuthenticateAndSaveState();
            return;
        }

        await WaitForAuthenticatedPage();
    }

    private async Task WaitForAuthenticatedPage()
    {
        await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "New Sales" }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = 60000 });
    }

    private async Task AuthenticateAndSaveState()
    {
        if (_authenticationFailed)
        {
            throw new TestException("Salesforce authentication failed earlier in this test class. No additional MFA attempt was made.");
        }

        // Mark the attempt before logging in so failed setup cannot trigger repeated MFA attempts in later tests.
        _authenticationFailed = true;
        await RunExternalSiteCheck(async () => await LoginSalesForce(
            url: FrameworkTestingSettings.EMPLOYER_PLACE_URL,
            employerPlaceType: EmployerPlaceType.Aca,
            useApiLogin: true));
        await WaitForAuthenticatedPage();
        _authenticatedState = await Page.Context.StorageStateAsync();
        _authenticationFailed = false;
    }

    [ClassCleanup]
    public static void ClearAuthenticatedState()
    {
        _authenticatedState = null;
        _authenticationFailed = false;
    }

    [TestMethod, Description("Verifies the New Sales link is available in an authenticated Employer Place session.")]
    public async Task UI_EmployerPlace_AuthenticatedSession_ShowsNewSales()
    {
        await WaitForAuthenticatedPage();
    }

    [TestMethod, Description("Verifies an authenticated Employer Place session remains valid after reloading the page.")]
    public async Task UI_EmployerPlace_AuthenticatedSession_SurvivesReload()
    {
        await Page.ReloadAsync();
        await WaitForAuthenticatedPage();
    }

    [TestMethod, Description("Verifies accessibility scanning runs against the Salesforce scenario and fails for expected axe violations.")]
    [TestCategory<TestTrait>(TestTrait.Accessibility)]
    public async Task UI_Axe_Scenario_ExpectedViolations()
    {
        // Initialization has restored the authenticated state and waited for the page to be ready.
        var ex = await Assert.ThrowsExactlyAsync<TestException>(async () =>
        {
            await BasePage.RunAxeCheck(nameof(UI_Axe_Scenario_ExpectedViolations));
        });

        // Guard against false positives: verify this is the expected axe violation failure, not an execution/setup error.
        Verify(ex.Message).Contains(
            "Axe accessibility scan found",
            "Verifies the accessibility test failed because axe found violations, not because scan setup/execution failed.");
        Verify(ex.Message).Contains(
            "violation rule(s)",
            "Verifies the exception indicates violation rule counts are present.");
        Verify(ex.Message).Contains(
            "[AXE][VIOLATION]",
            "Verifies detailed violation output is included in the exception message.");
    }

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    {
        SalesForceSettings.SALES_FORCE_TOTP_THROW_ON_ERROR = false;
    }
}