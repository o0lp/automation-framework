using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Tests.TestMethods;

/// <summary>
/// Living wiki: exercises the browser-side LaunchDarkly feature flag override helpers
/// (<c>SetFeatureFlagOverrideKey</c> and <c>GetLocalStorageValueByName</c>) against a
/// real Playwright browser so the full localStorage round-trip is validated end-to-end.
///
/// ═══════════════════════════════════════════════════════════════════════════
/// PURPOSE
/// ═══════════════════════════════════════════════════════════════════════════
///   These tests verify that flag overrides can be written to and read from
///   the browser's localStorage, giving automated tests control over
///   LaunchDarkly flag state without modifying flag configuration in the
///   LaunchDarkly dashboard.
///
/// ═══════════════════════════════════════════════════════════════════════════
/// HOW BROWSER-SIDE OVERRIDES WORK
/// ═══════════════════════════════════════════════════════════════════════════
///   1. A dictionary of flag keys → override values is serialized to JSON and
///      written to localStorage under a custom key (e.g. "MY-CUSTOM-APP-FF-OVERRIDE-KEY").
///   2. The application's LaunchDarkly SDK initialization reads that key and
///      applies the overrides before any flag evaluation occurs.
///   3. Overrides persist for the lifetime of the browser context; call
///      ClearLocalStorage() in teardown to prevent state leakage between tests.
///
/// ═══════════════════════════════════════════════════════════════════════════
/// SHARED SETUP
/// ═══════════════════════════════════════════════════════════════════════════
///   TestInitialize navigates to the home page once per test so every test
///   starts from a known, fully-loaded state and localStorage is accessible.
///
/// ═══════════════════════════════════════════════════════════════════════════
/// WHY ONE TEST PER SCENARIO
/// ═══════════════════════════════════════════════════════════════════════════
///   Each test targets a single override scenario in isolation so a failure
///   immediately identifies which flag type or key combination broke. A
///   combined test would obscure the root cause.
/// </summary>
[TestClass]
public class FeatureFlagTests : PlaywrightBaseTest
{
    HomePage _homePage;

    [TestInitialize]
    public async Task TestInitialize()
    {
        TraceOnPass = true;
        _homePage = await new HeaderPage(Page, Logging).NavigateToHomePage(false);
    }

    // -------------------------------------------------------------------------
    // Verifies that a mixed-type flag override dictionary (bool, bool, string)
    // is correctly serialized to localStorage and can be read back as the same
    // dictionary. This is the baseline smoke test for the localStorage
    // round-trip used by all browser-side LaunchDarkly override scenarios.
    //
    // SetFeatureFlagOverrideKey  — serializes the dictionary to JSON and writes
    //                              it under the supplied localStorage key.
    // GetLocalStorageValueByName — reads the value back and deserializes it.
    //
    // The navigation inside the test (NavigateToHomePage) ensures the page is
    // fully loaded before localStorage is written, matching real app startup
    // order where the SDK reads overrides on page init.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.FeatureFlags, TestTrait.LaunchDarkly)]
    [TestMethod]
    public async Task SetFeatureFlagOverrideKey_MixedValueDictionary_RoundTripsCorrectlyInLocalStorage()
    {
        await _homePage._page.RunAndWait(
            action: async () =>
            {
                _homePage = await _homePage.NavigateToHomePage(true);
            },
            urlOrPredicate: "**/brands**"
        );

        var flags = new Dictionary<string, object>
        {
            ["MyApp_new-ui"] = true,
            ["MyApp_advanced-filtering"] = false,
            ["MyApp_audit-logging"] = "verbose"
        };

        await _homePage._page.SetFeatureFlagOverrideKey("MY-CUSTOM-APP-FF-OVERRIDE-KEY", flags);

        var localStorageFlags = await _homePage._page.GetLocalStorageValueByName("MY-CUSTOM-APP-FF-OVERRIDE-KEY");

        Verify(flags).Equals(localStorageFlags, "Verify Local Storage");
    }
}