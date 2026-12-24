using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestCategory<TestTrait>(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Login)]
[TestClass]
public class LoginPlaywrightTests : PlaywrightBaseTest
{
    [TestInitialize]
    public void TestInitialize()
    {
        // Enable tracing on passing tests (not just failures) for comprehensive debugging
        // Traces can be viewed at https://trace.playwright.dev/ to replay test execution
        TraceOnPass = true;
    }

    [TestMethod, Description("Verifies that a user can successfully log in using the post-auth route.")]
    public async Task Post_Auth_Route_Login_Should_Succeed()
    {
        var url = $"{FrameworkTestingSettings.PIPELINE_POC_URL}post-auth#";
        await RunExternalSiteCheck(async () => await LoginPostAuthRoute(url, "20", FrameworkTestingSettings.HP_LOGIN_URL));
        // Wait for successful authentication redirect to the secure area
        // The ** wildcard matches any path prefix before /secure
        await Page.WaitForURLAsync("**/secure");

        // Verify the user is authenticated by checking for a secure-only element
        // This test validates that the post-auth routing worked and no re-login is needed
        await Expect(Page.GetBySel("secure-header")).ToBeVisibleAsync();
    }

    [TestCategory("POLAdmin")]
    [TestMethod, Description("Verifies Microsoft sign-in reaches the Provider OnLine dashboard and opens Administration on the configured CTQA agent.")]
    public async Task POL_Admin_Login_Should_Succeed()
    {
        await BasePage.GotoAsync(FrameworkTestingSettings.ADMIN_PORTAL_APP_URL);
        if (await VerifyLocalMicrosoftLoginFailureAsync(FrameworkTestingSettings.ADMIN_PORTAL_APP_URL))
        {
            return;
        }

        await LoginMicrosoftAndNavigate(
            appUrl: FrameworkTestingSettings.ADMIN_PORTAL_APP_URL,
            username: FrameworkTestingSettings.CTQA_USER_NAME,
            password: FrameworkTestingSettings.CTQA_PASSWORD);

        await Expect(BasePage._page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Provider OnLine", Exact = true }))
            .ToBeVisibleAsync();
        var administration = BasePage._page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Administration", Exact = true });
        await Expect(administration).ToBeVisibleAsync();
        await Expect(administration).ToHaveAttributeAsync("href", "/provider-online-admin");

        await administration.ClickAsync();
        var adminUrl = new Uri(new Uri(FrameworkTestingSettings.ADMIN_PORTAL_APP_URL), "/provider-online-admin");
        await Expect(BasePage._page).ToHaveURLAsync(new Regex($"^{Regex.Escape(adminUrl.ToString())}([/?#].*)?$"));
        await Expect(BasePage._page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "OAA Application Requests", Exact = true }))
            .ToBeVisibleAsync();
    }

    [TestMethod, Description("Verifies Microsoft login behavior by environment: succeeds on agent machines and throws the expected additional-verification TestException on non-agent machines.")]
    public async Task Microsoft_Login_Should_Succeed()
    {
        var appUrl = FrameworkTestingSettings.ADMIN_PORTAL_APP_URL;

        await RunExternalSiteCheck(async () => await BasePage.GotoAsync(appUrl));

        if (await VerifyLocalMicrosoftLoginFailureAsync(appUrl))
        {
            return;
        }

        await LoginMicrosoftAndNavigate(
            appUrl: FrameworkTestingSettings.ADMIN_PORTAL_APP_URL,
            username: FrameworkTestingSettings.CTQA_USER_NAME,
            password: FrameworkTestingSettings.CTQA_PASSWORD);

        await Expect(BasePage._page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Contact Center Dashboard" })).ToBeVisibleAsync();
    }

    private async Task<bool> VerifyLocalMicrosoftLoginFailureAsync(string appUrl)
    {
        if (!DomainSettings.IS_AGENT)
        {
            var ex = await Assert.ThrowsExactlyAsync<TestException>(async () =>
            {
                await LoginMicrosoftAndNavigate(
                    appUrl: appUrl,
                    username: FrameworkTestingSettings.CTQA_USER_NAME,
                    password: FrameworkTestingSettings.CTQA_PASSWORD);
            });

            var hasVerificationChallengeMessage = ex.Message.Contains(
                "Unexpected additional sign-in verification screen appeared",
                StringComparison.OrdinalIgnoreCase);
            var hasNavigationFailureMessage = ex.Message.Contains(
                "Sign in did not navigate to",
                StringComparison.OrdinalIgnoreCase) || ex.Message.Contains(
                "Sign in did not leave the Microsoft login endpoint",
                StringComparison.OrdinalIgnoreCase);

            Verify(hasVerificationChallengeMessage || hasNavigationFailureMessage).IsTrue(
                "Verifies local-machine runs fail with an expected Microsoft login failure signature.");

            if (hasVerificationChallengeMessage)
            {
                Verify(ex.Message).Contains(
                    "Unexpected additional Microsoft sign-in verification screen was displayed.",
                    "Verifies failure details identify the Microsoft verification prompt.");
                Verify(ex.Message).Contains(
                    "Please double-check the on-prem agent firewall rules.",
                    "Verifies the expected guidance is included for local-machine troubleshooting.");
            }

            if (hasNavigationFailureMessage)
            {
                Verify(ex.Message).Contains(
                    "Screenshot:",
                    "Verifies navigation failure includes screenshot details for troubleshooting.");
            }

            return true;
        }

        return false;
    }
}