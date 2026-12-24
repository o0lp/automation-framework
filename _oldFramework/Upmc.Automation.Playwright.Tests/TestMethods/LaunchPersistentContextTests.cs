using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Playwright.Settings;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Tests.TestMethods;

/// <summary>
/// Tests for persistent browser context functionality.
/// NOTE: This entire test class only runs when DomainSettings.IS_AGENT is false (local development only).
/// Persistent contexts are automatically disabled in CI/CD pipelines to avoid profile locking and parallel execution conflicts.
/// </summary>
[TestClass]
public class LaunchPersistentContextTests : PlaywrightBaseTest
{
    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    {
        // Enable persistent context for the entire test class to maintain login state across tests
        // This allows cookies, localStorage, and session data to persist between test methods
        // NOTE: PlaywrightBase checks IS_AGENT and will ignore this setting in CI/CD pipelines,
        // so these tests effectively only run locally (when IS_AGENT is false)
        PlaywrightSettings.LAUNCH_PERSISTENT_CONTEXT = true;
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        // Restore default behavior after all tests in this class complete
        // Other test classes will use the standard isolated context (clean state per test)
        PlaywrightSettings.LAUNCH_PERSISTENT_CONTEXT = false;
    }

    [TestInitialize]
    public async Task TestInitialize()
    {
        // Skip all tests in this class when running in CI/CD pipelines
        // Persistent contexts require local browser profiles and don't work in agent environments
        if (DomainSettings.IS_AGENT)
        {
            Assert.Inconclusive("Persistent context tests are skipped in CI/CD pipelines (IS_AGENT is true)");
        }

        // Enable tracing on passing tests (not just failures) for comprehensive debugging
        // Traces are saved as .zip files and can be viewed at https://trace.playwright.dev/
        TraceOnPass = true;

        // Navigate to Azure DevOps project page
        await BasePage.GotoAsync($"https://dev.azure.com/ITPayerApplications/IT%20Payer%20Applications", WaitUntilState.NetworkIdle);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Login)]
    public async Task Launch_Persistent_Context_Test()
    {
        // Verify the Azure DevOps project heading is visible
        // Because we're using persistent context, if this test runs after a login test,
        // the user session will still be active (no re-login required)
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "IT Payer Applications" })).ToBeVisibleAsync();
    }
}