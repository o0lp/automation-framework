#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Api.Authentication.OAuth;
using Upmc.Automation.Api.Settings;
using Upmc.Automation.Playwright.Settings;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
public class NullErrorHandlingTests : PlaywrightBaseTest
{
    HeaderPage _headerPage = null!;
    [TestInitialize]
    public async Task TestInitialize()
    {
        TraceOnPass = true;
        _headerPage = await BasePage.NewPageObject(new HeaderPage(Page, Logging));

        // Intentionally initializing all settings with an empty dictionary to simulate a null/missing
        // runsettings configuration. This class exists solely to verify that the framework produces
        // clear, descriptive error messages when expected settings are absent, rather than surfacing
        // a generic NullReferenceException or an unrelated runtime crash.
        var empty = new Dictionary<string, object?>();

        // Each call below mimics what [AssemblyInitialize] does in a real consumer project,
        // but with no values populated — ensuring every downstream settings property defaults to null.
        DomainSettings.SetDomainSettings(empty);
        ApiSettings.SetSharedSettings(empty, settings: ApiSettingsToApply.All);
        PlaywrightSettings.SetPlaywrightSettings(empty);
        FrameworkTestingSettings.SetFrameworkTestingSettings(empty);
    }

    [TestCleanup]
    public void TestCleanupSettings()
    {
        DomainSettings.SetDomainSettings(TestContext.Properties);
        ApiSettings.SetSharedSettings(TestContext.Properties, settings: ApiSettingsToApply.All);
        PlaywrightSettings.SetPlaywrightSettings(TestContext.Properties);
        FrameworkTestingSettings.SetFrameworkTestingSettings(TestContext.Properties);
    }

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.UI, TestTrait.Playwright, TestTrait.Null, TestTrait.PR, TestTrait.Unit, TestTrait.Error)]
    public async Task NavigateHomeAndVerifyBanner_WithNullRunsettings_Succeeds()
    {
        await _headerPage._page.GroupAction("Navigate to Home Page > Verify Banner", async () =>
        {
            var homePage = await _headerPage.NavigateToHomePage(false);
            await Expect(homePage.Banner).ToBeVisibleAsync();
            const string brands = "**/brands**";

            var response = await homePage._page.RunAndWait(
                action: async () =>
                {
                    homePage = await homePage.NavigateToHomePage(true);
                },
                brands
            );

            Verify((HttpStatusCode)response.Status).Equals(
                HttpStatusCode.OK,
                "Verifies that the HTTP response status for the brands endpoint is 200 OK."
            );
            response.CheckIResponse(brands, homePage._page.Url);
            await Expect(homePage.Banner).ToBeVisibleAsync();
        });
    }

    [DoNotParallelize]
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.UI, TestTrait.Playwright, TestTrait.Null, TestTrait.PR, TestTrait.Unit, TestTrait.Error, TestTrait.Login)]
    public async Task GetPostAuthLoginDetails_WithNullRunsettings_ThrowsTestException()
    {
        // Construct the target URL with post-auth fragment (hash routing after login)
        var url = $"{FrameworkTestingSettings.PIPELINE_POC_URL}post-auth#";

        // With null runsettings, GetPostAuthRouteLoginDetailsROPC should throw a TestException
        // describing which OAuth query parameters are null and which runsettings need to be set.
        var exception = await Assert.ThrowsExactlyAsync<TestException>(async () =>
        {
            var (loginUrl, _) = await OAuthToken.GetPostAuthRouteLoginDetailsB2C(url, "20", FrameworkTestingSettings.HP_LOGIN_URL);
            await Page.Goto(loginUrl);
            await Page.WaitForURLAsync("**/secure");
            await Expect(Page.GetBySel("secure-header")).ToBeVisibleAsync();
        });

        Verify(exception.Message).Contains("The following OAuth query parameter(s) have null values:", "Verify null OAuth params are reported");
        Verify(exception.Message).Contains("Please double-check your .runsettings file and ensure the following parameters are properly set:", "Verify runsettings guidance is included");
    }
}