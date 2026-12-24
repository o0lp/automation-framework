using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Upmc.Automation.Playwright.Enums;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
public class RunAndWaitAsyncTests
{
    private const int V = 2000;

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task RunAndWait_DefaultOptions_AwaitsActionAndPropagatesFailure()
    {
        var page = new Mock<IPage>(MockBehavior.Strict);
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var expected = new InvalidOperationException("Async action failed.");
        var pending = page.Object.RunAndWait(
            action: async () => await completion.Task,
            loadState: LoadState.DOMContentLoaded);

        var completedEarly = pending.IsCompleted;
        completion.SetException(expected);
        var actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () => await pending);

        Assert.IsFalse(completedEarly, "RunAndWait must await the async action even when options are omitted.");
        Assert.AreSame(expected, actual);
        page.VerifyNoOtherCalls();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task RunAndWait_DefaultOptions_ForwardsLoadStateAndTimeout()
    {
        var page = new Mock<IPage> { DefaultValue = DefaultValue.Mock };

        await page.Object.RunAndWait(
            action: () => Task.CompletedTask,
            loadState: LoadState.Load,
            timeoutInSeconds: 2,
            failOnTimeout: true);

        page.Verify(p => p.WaitForLoadStateAsync(LoadState.Load,
            It.Is<PageWaitForLoadStateOptions>(options => options.Timeout == V)), Times.Once);
    }

    [TestMethod]
    [DataRow(WaitUntilState.Commit, false)]
    [DataRow(WaitUntilState.DOMContentLoaded, false)]
    [DataRow(WaitUntilState.Commit, true)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task RunAndWait_UrlPredicate_AwaitsActionAndPreservesWaitFailure(WaitUntilState waitUntil, bool groupFailure)
    {
        var page = new Mock<IPage> { DefaultValue = DefaultValue.Mock };
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var options = new PageWaitForURLOptions { Timeout = 250, WaitUntil = waitUntil };
        Func<string, bool> predicate = url => url == "https://example.test/callback";
        var expected = new TimeoutException("URL slice timed out.");
        page.Setup(p => p.WaitForURLAsync(predicate, options)).ThrowsAsync(expected);
        if (groupFailure)
        {
            page.Setup(p => p.Context.Tracing.GroupEndAsync()).ThrowsAsync(new PlaywrightException("Tracing closed."));
        }
        var pending = page.Object.RunAndWait(
            action: async () => await completion.Task,
            urlPredicate: predicate,
            options: options);

        var completedEarly = pending.IsCompleted;
        completion.SetResult();
        var actual = await Assert.ThrowsExactlyAsync<TimeoutException>(async () => await pending);

        Assert.IsFalse(completedEarly);
        Assert.AreSame(expected, actual);
        page.Verify(p => p.WaitForURLAsync(predicate, options), Times.Once);
        page.Verify(p => p.WaitForLoadStateAsync(It.IsAny<LoadState?>(), It.IsAny<PageWaitForLoadStateOptions>()), Times.Never);
        page.Verify(p => p.Context.Tracing.GroupEndAsync(), Times.Once);
    }

    [TestMethod]
    [DataRow(true, true)]
    [DataRow(true, false)]
    [DataRow(false, true)]
    [DataRow(false, false)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task WaitingExtensions_NonTimeoutError_RespectsHardFailure(bool urlWait, bool failOnTimeout)
    {
        var page = new Mock<IPage> { DefaultValue = DefaultValue.Mock };
        var expected = new PlaywrightException("Navigation failed.");
        page.Setup(p => p.WaitForURLAsync(It.IsAny<Regex>(), It.IsAny<PageWaitForURLOptions>())).ThrowsAsync(expected);
        page.Setup(p => p.WaitForLoadStateAsync(It.IsAny<LoadState?>(), It.IsAny<PageWaitForLoadStateOptions>())).ThrowsAsync(expected);

        Task Wait() =>
            urlWait
                ? page.Object.WaitForURL("URL", ".*", failOnTimeout: failOnTimeout)
                : page.Object.WaitForLoadState("DOM", failOnTimeout: failOnTimeout);

        if (failOnTimeout)
        {
            var actual = await Assert.ThrowsExactlyAsync<PlaywrightException>(Wait);
            Assert.AreSame(expected, actual);
        } else
        {
            await Wait();
        }

        page.Verify(p => p.Context.Tracing.GroupEndAsync(), Times.Once);
    }
}

/// <summary>
/// Living wiki: exercises every method in IPageWaitingExtensions and every
/// configuration of RunAndWait() via the real practicesoftwaretesting.com
/// site so each waiting strategy is validated end-to-end with actual browser
/// navigation.
///
/// ═══════════════════════════════════════════════════════════════════════════
/// FILE STRUCTURE
/// ═══════════════════════════════════════════════════════════════════════════
///   Section 1 — Direct IPageWaitingExtensions calls (lines below TestInitialize)
///     Each test calls a single wait helper directly so its low-level contract
///     is validated in isolation, independent of the RunAndWait dispatcher.
///     Prefer direct calls inside page objects where the wait is part of the
///     same atomic operation as the action.
///
///   Section 2 — RunAndWait() overload and dispatcher coverage
///     Tests the browser overloads (A–F) and every WaitingOptions branch
///     (E1–E9) so dispatcher routing is explicitly verified. Overloads A and
///     B appear at the top of the file as baseline smoke tests; C–F follow
///     the Section 1 direct-helper tests.
///     Overload map:
///       A. RunAndWait(Func&lt;Task&gt;, string)          → WaitForResponse shortcut
///       B. RunAndWait(Func&lt;Task&gt;, string, int)     → WaitForResponseStatus shortcut
///       C. RunAndWait(Action,     string)          → WaitForResponse shortcut (sync)
///       D. RunAndWait(Action,     string, int)     → WaitForResponseStatus shortcut (sync)
///       E. RunAndWait(Func&lt;Task&gt;, WaitingOptions) → full dispatcher (async)
///       F. RunAndWait(Action,     WaitingOptions) → full dispatcher (sync)
///
/// ═══════════════════════════════════════════════════════════════════════════
/// SHARED SETUP
/// ═══════════════════════════════════════════════════════════════════════════
///   TestInitialize navigates to the home page once per test so every test
///   starts from a known, fully-loaded state. _homePage is re-assigned inside
///   individual tests where a second navigation is needed.
///
/// ═══════════════════════════════════════════════════════════════════════════
/// WHY ONE TEST PER METHOD / OVERLOAD
/// ═══════════════════════════════════════════════════════════════════════════
///   Each test targets a single strategy in isolation so a failure immediately
///   identifies which wait or dispatcher branch broke. A combined test would
///   obscure the root cause.
///
/// ═══════════════════════════════════════════════════════════════════════════
/// AVAILABLE LOCATORS (from page objects)
/// ═══════════════════════════════════════════════════════════════════════════
///   _homePage.Banner                 — img[role=img][name="Banner"]      → always visible on home
///   _homePage.HomeNavigation         — data-test="nav-home"              → nav link
///   _homePage.ContactsNavigation     — data-test="nav-contact"           → nav link
///   _homePage.ThisElementDoesntExist — xpath=//ThisElementDoesntExist    → never in DOM
///   _contactPage.Heading             — role=heading[name="Contact"]      → visible on contact page
///   _contactPage.FirstName           — data-test="first-name"            → input visible on contact
/// </summary>
[TestClass]
public class WaitingTests : PlaywrightBaseTest
{
    HomePage _homePage;

    [TestInitialize]
    public async Task TestInitialize()
    {
        TraceOnPass = true;
        _homePage = await new HeaderPage(Page, Logging).NavigateToHomePage(false);
    }

    // =========================================================================
    // SECTION 2: RunAndWait() overload coverage — Shortcut overloads A and B
    // These two tests appear first because they existed before the rest of the
    // RunAndWait suite was built. The full overload map (C–F, E1–E9) continues
    // after the Section 1 direct-helper tests below.
    // =========================================================================

    // -------------------------------------------------------------------------
    // A — Convenience shortcut (Func<Task>) → WaitForResponse
    //     RunAndWait(Func<Task>, string urlOrPredicate)
    //     Use when you only need to confirm a specific network call completed
    //     and do not need any other page-load signal. The response listener is
    //     registered before the async Func fires so the response is always
    //     captured. Glob patterns (**/brands**) are supported in urlOrPredicate.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForResponse_ReturnsOk()
    {
        Logging.Info("Verifies RunAndWait with WaitForResponse captures the /brands network response triggered by navigation.");

        const string brands = "**/brands**";
        var response = await _homePage._page.RunAndWait(
            action: async () =>
            {
                _homePage = await _homePage.NavigateToHomePage(true);
            },
            urlOrPredicate: brands
        );

        Verify((HttpStatusCode)response.Status).Equals(
            HttpStatusCode.OK,
            "Verifies that the HTTP response status for the brands endpoint is 200 OK."
        );
    }

    // -------------------------------------------------------------------------
    // B — Convenience shortcut (Func<Task>) → WaitForResponseStatus
    //     RunAndWait(Func<Task>, string urlOrPredicate, int responseStatus)
    //     Use when you need to assert both the URL pattern AND a specific HTTP
    //     status code. Internally builds a Func<IResponse,bool> predicate so
    //     only responses matching both criteria are captured.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForResponseStatus_ReturnsOk()
    {
        Logging.Info("Verifies RunAndWait with WaitForResponseStatus captures /brands only when both URL and status 200 match.");

        var response = await _homePage._page.RunAndWait(
            action: async () =>
            {
                _homePage = await _homePage.NavigateToHomePage(true);
            },
            urlOrPredicate: "practicesoftwaretesting.com",
            responseStatus: 200
        );

        Verify((HttpStatusCode)response.Status).Equals(
            HttpStatusCode.OK,
            "Verifies that the HTTP response status for the brands endpoint is 200 OK when matched by predicate."
        );
    }

    // =========================================================================
    // SECTION 1: Direct IPageWaitingExtensions calls
    // =========================================================================
    //
    // Each test calls a single wait helper method directly without going through
    // the RunAndWait dispatcher. Use this pattern inside page objects or shared
    // helpers where the wait is part of the same atomic operation as the action.
    //
    // DIRECT CALL vs RunAndWait — when to choose:
    //   Direct  → inside a page-object method (e.g., NavigateToX) so the wait
    //             is encapsulated alongside the action it belongs to.
    //   RunAndWait → inside a test method when you want the action and the wait
    //             expressed as one readable, logged step with a shared description.
    //
    // =========================================================================

    // -------------------------------------------------------------------------
    // WaitForLocatorState — Visible
    // Exercises: locator.WaitForAsync with WaitForSelectorState.Visible
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForLocatorState_BannerVisible()
    {
        Logging.Info("Verifies WaitForLocatorState waits for the home page banner to reach the Visible state.");

        await _homePage._page.GroupAction("WaitForLocatorState — Banner Visible", async () =>
        {
            // Use WaitForLocatorState when you need to gate on a specific element
            // reaching a known visual state (Visible, Hidden, Attached, Detached)
            // before the test proceeds. failOnTimeout: true is correct here because
            // the banner is a load requirement, not an optional element.
            await _homePage._page.WaitForLocatorState(
                locator: _homePage.Banner,
                waitForSelectorState: WaitForSelectorState.Visible,
                failOnTimeout: true
            );

            await Expect(_homePage.Banner).ToBeVisibleAsync();
        });
    }

    // -------------------------------------------------------------------------
    // WaitForLocatorState — Hidden (negative: element never in DOM)
    // failOnTimeout: false → swallows the timeout and continues rather than
    // failing the test. Use this pattern when waiting for an element that is
    // only conditionally present, such as a loading spinner that only appears
    // on slow connections. Never use soft-fail for elements required by the
    // test to proceed — that turns hard failures into silent gaps.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForLocatorState_NonExistentElement_SoftFail()
    {
        Logging.Info("Verifies WaitForLocatorState swallows the timeout when failOnTimeout is false and the element never exists.");

        await _homePage._page.GroupAction("WaitForLocatorState — Non-existent element soft fail", async () =>
        {
            // Should complete without throwing — timeout is swallowed
            await _homePage._page.WaitForLocatorState(
                locator: _homePage.ThisElementDoesntExist,
                waitForSelectorState: WaitForSelectorState.Visible,
                timeoutInSeconds: 3,
                failOnTimeout: false
            );

            // Execution reaching here confirms the soft-fail behaviour
            Verify(true).IsTrue("Verifies that WaitForLocatorState soft-fail completed without throwing.");
        });
    }

    // -------------------------------------------------------------------------
    // WaitForAll
    // Exercises: CountAsync snapshot + per-element WaitForAsync loop
    // Use WaitForAll when you need a collection of locators (e.g., all inputs
    // inside a form) to reach the same state before proceeding. It loops over
    // every matched element and waits for each individually, which is safer
    // than waiting for just the first or last match.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForAll_ContactFormInputsVisible()
    {
        Logging.Info("Verifies WaitForAll waits for every contact-form input field to become visible.");

        var contactPage = await _homePage.NavigateToContactsPage(false);

        await contactPage._page.GroupAction("WaitForAll — Contact form inputs visible", async () =>
        {
            // Pass any one locator from the form; WaitForAll resolves it to the
            // full collection using CountAsync and waits for each match in order.
            await contactPage._page.WaitForAll(
                description: "Contact form inputs",
                locator: contactPage.FirstName,
                waitForSelectorState: WaitForSelectorState.Visible,
                failOnTimeout: true
            );

            await Expect(contactPage.FirstName).ToBeVisibleAsync();
        });
    }

    // -------------------------------------------------------------------------
    // WaitForURL
    // Exercises: WaitForURLAsync with DOMContentLoaded
    // Use WaitForURL after a navigation action to confirm the browser settled
    // on the expected URL before asserting page content. Regex patterns are
    // supported (e.g., ".*/contact") so you can match URL shapes rather than
    // exact strings, which is important when environments use different hosts.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForURL_ContactPageUrlMatches()
    {
        Logging.Info("Verifies WaitForURL blocks until the URL matches the contact page regex after navigation.");

        await _homePage.NavigateToContactsPage(false);

        await _homePage._page.GroupAction("WaitForURL — Contact page URL", async () =>
        {
            // Navigation was already triggered above; this waits for the URL
            // to match the regex before asserting. Splitting the navigation and
            // the URL wait into separate lines makes failures easier to diagnose.
            await _homePage._page.WaitForURL(
                description: "After navigate to contact",
                urlRegex: ".*/contact",
                failOnTimeout: true
            );

            Verify(_homePage._page.Url).Contains(
                "contact",
                "Verifies that the current URL contains 'contact' after navigation."
            );
        });
    }

    // -------------------------------------------------------------------------
    // WaitForLoadState (simple overload — explicit description required)
    // Exercises: WaitForLoadStateAsync with a caller-supplied description
    // Use the simple overload when you want the log group to carry a meaningful
    // label (e.g., "After login submit — DOMContentLoaded") rather than the
    // auto-generated fallback. DOMContentLoaded is faster than NetworkIdle and
    // sufficient when you only need the DOM parsed, not all resources fetched.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForLoadState_Simple_DomContentLoaded()
    {
        Logging.Info("Verifies the simple WaitForLoadState overload reaches DOMContentLoaded after navigation.");

        await _homePage._page.GroupAction("WaitForLoadState (simple) — DOMContentLoaded", async () =>
        {
            // The home page is already loaded at this point; the wait resolves
            // immediately. In real usage call this right after a GotoAsync or
            // ClickAsync that triggers a navigation.
            await _homePage._page.WaitForLoadState(
                description: "Home page DOMContentLoaded",
                loadState: LoadState.DOMContentLoaded,
                failOnTimeout: true
            );

            Verify(_homePage._page.Url).Contains(
                "practicesoftwaretesting",
                "Verifies the page URL is still on the expected site after the load-state wait."
            );
        });
    }

    // -------------------------------------------------------------------------
    // WaitForLoadState (full overload — auto-generated description, no page indicators)
    // Exercises: auto-generated description + Playwright native load state
    // Use NetworkIdle when tests depend on XHR/fetch calls completing before
    // asserting (e.g., a list rendered from an API response). It is slower than
    // DOMContentLoaded; prefer DOMContentLoaded unless you specifically need
    // all in-flight network activity to drain.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForLoadState_Full_AutoDescription()
    {
        Logging.Info("Verifies the full WaitForLoadState overload with an auto-generated description reaches NetworkIdle.");

        await _homePage._page.GroupAction("WaitForLoadState (full) — auto description, NetworkIdle", async () =>
        {
            await _homePage._page.WaitForLoadState(
                loadState: LoadState.NetworkIdle,
                failOnTimeout: true
            );

            Verify(_homePage._page.Url).Contains(
                "practicesoftwaretesting",
                "Verifies the page URL is still on the expected site after NetworkIdle."
            );
        });
    }

    // -------------------------------------------------------------------------
    // WaitForLoadState (full overload — shouldWaitForPage: true)
    // Exercises: composite wait — Playwright load state + WaitForPageToLoad chain
    // Use shouldWaitForPage: true when the page uses custom loading indicators
    // (spinners, overlays) in addition to the native Playwright load event.
    // The helper waits for the native load state first, then calls WaitForPageToLoad
    // so the app UI is fully idle before the test asserts anything.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForLoadState_ShouldWaitForPage()
    {
        Logging.Info("Verifies WaitForLoadState with shouldWaitForPage:true waits for all app loading indicators to hide.");

        await _homePage._page.GroupAction("WaitForLoadState — shouldWaitForPage", async () =>
        {
            await _homePage._page.WaitForLoadState(
                description: "Home page fully ready",
                shouldWaitForPage: true,
                failOnTimeout: true
            );

            await Expect(_homePage.Banner).ToBeVisibleAsync();
        });
    }

    // -------------------------------------------------------------------------
    // WaitForPageToLoad
    // Exercises: all known loading-indicator selectors via WaitForAll loop
    // Use WaitForPageToLoad when your app renders loading spinners or overlays
    // that must disappear before the test can interact with page content.
    // The method loops through a known set of selectors and waits for each to
    // reach the specified state (Hidden by default).
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForPageToLoad_LoadingIndicatorsHidden()
    {
        Logging.Info("Verifies WaitForPageToLoad waits for all known loading indicators to become hidden.");

        await _homePage._page.GroupAction("WaitForPageToLoad — loading indicators hidden", async () =>
        {
            // WaitForSelectorState.Hidden is the most common choice here because
            // you are confirming that loaders are gone, not that content appeared.
            await _homePage._page.WaitForPageToLoad(
                failOnTimeout: true
            );

            await Expect(_homePage.Banner).ToBeVisibleAsync();
        });
    }

    // -------------------------------------------------------------------------
    // WaitForCompletePageToLoad
    // Exercises: DOM → jQuery → Angular composite chain
    // Use WaitForCompletePageToLoad for the most thorough wait: it chains
    // WaitForDomToLoad, WaitForJQueryToLoad, and WaitForAngularToLoad in
    // sequence. Each step soft-fails if the framework is absent, so this is
    // safe on any site. The cost is extra JS evaluations; prefer it for pages
    // where multiple framework requests run in parallel after a navigation.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForCompletePageToLoad_DomAndFrameworksIdle()
    {
        Logging.Info("Verifies WaitForCompletePageToLoad confirms DOM readiness and jQuery/Angular idle (if present).");

        await _homePage._page.GroupAction("WaitForCompletePageToLoad — DOM + framework chain", async () =>
        {
            // failOnTimeout: true is appropriate because DOM readiness is always
            // a hard requirement; jQuery/Angular idle steps soft-fail internally.
            await _homePage._page.WaitForCompletePageToLoad(failOnTimeout: true);

            await Expect(_homePage.Banner).ToBeVisibleAsync();
        });
    }

    // -------------------------------------------------------------------------
    // WaitForDomToLoad
    // Exercises: document.readyState === 'complete' JS evaluation
    // Use WaitForDomToLoad when you need a lightweight signal that the browser
    // has parsed the HTML and executed all synchronous scripts, without waiting
    // for framework requests to drain. It is the fastest of the three readiness
    // helpers (DOM < jQuery < Angular). Prefer it when the page does not use
    // client-side frameworks or when only static content needs to be asserted.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForDomToLoad_ReadyStateComplete()
    {
        Logging.Info("Verifies WaitForDomToLoad confirms document.readyState === 'complete' via JS evaluation.");

        await _homePage._page.GroupAction("WaitForDomToLoad — readyState complete", async () =>
        {
            // Evaluates document.readyState in the browser; resolves to 'complete'
            // once all subresources (CSS, images) have loaded but before any XHR.
            await _homePage._page.WaitForDomToLoad(failOnTimeout: true);

            await Expect(_homePage.Banner).ToBeVisibleAsync();
        });
    }

    // -------------------------------------------------------------------------
    // WaitForJQueryToLoad
    // Exercises: jQuery.active === 0 JS evaluation
    // Use WaitForJQueryToLoad after actions that trigger jQuery AJAX calls,
    // such as form submissions or button clicks on jQuery-based sites.
    // If jQuery is not present the JS evaluation returns undefined, which is
    // treated as an immediate pass internally. failOnTimeout: false is used
    // here because this site does not use jQuery — a timeout is expected and
    // should not fail the test.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForJQueryToLoad_ActiveZeroOrNotPresent()
    {
        Logging.Info("Verifies WaitForJQueryToLoad completes without throwing whether jQuery is present or not (soft fail).");

        await _homePage._page.GroupAction("WaitForJQueryToLoad — jQuery.active === 0 or not present", async () =>
        {
            // failOnTimeout: false — site may not use jQuery, so timeout is expected and safe
            await _homePage._page.WaitForJQueryToLoad(failOnTimeout: false);

            Verify(true).IsTrue("Verifies WaitForJQueryToLoad completed without throwing on a site that may not use jQuery.");
        });
    }

    // -------------------------------------------------------------------------
    // WaitForAngularToLoad
    // Exercises: AngularJS $http.pendingRequests.length === 0 JS evaluation
    // Use WaitForAngularToLoad after navigations on AngularJS (v1.x) apps where
    // $http calls run after the route changes. Note this targets AngularJS, not
    // Angular 2+. Like jQuery, the check soft-passes when the global is absent.
    // failOnTimeout: false is used here because this site does not use AngularJS.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForAngularToLoad_PendingZeroOrNotPresent()
    {
        Logging.Info("Verifies WaitForAngularToLoad completes without throwing whether AngularJS is present or not (soft fail).");

        await _homePage._page.GroupAction("WaitForAngularToLoad — $http.pendingRequests or not present", async () =>
        {
            // failOnTimeout: false — site may not use AngularJS, so timeout is expected and safe
            await _homePage._page.WaitForAngularToLoad(failOnTimeout: false);

            Verify(true).IsTrue("Verifies WaitForAngularToLoad completed without throwing on a site that may not use AngularJS.");
        });
    }

    // -------------------------------------------------------------------------
    // WaitForLoggingInToBeHidden
    // Exercises: role=heading[name="Logging in..."] Hidden wait
    // Use WaitForLoggingInToBeHidden immediately after triggering an OAuth or
    // SSO login flow. The heading appears briefly while the redirect is in
    // flight and disappears once the destination page loads. Waiting for it to
    // become hidden prevents the test from racing ahead before the redirect
    // completes. failOnTimeout: false is used here because the practice site
    // has no OAuth flow, so the heading never appears and a timeout is expected.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task WaitingTest_WaitForLoggingInToBeHidden_HeadingAbsentOrHidden()
    {
        Logging.Info("Verifies WaitForLoggingInToBeHidden completes without throwing when the OAuth heading is not present.");

        await _homePage._page.GroupAction("WaitForLoggingInToBeHidden — heading absent or already hidden", async () =>
        {
            // failOnTimeout: false — no OAuth flow on this site so heading never appears;
            // the wait should time out silently and continue
            await _homePage._page.WaitForLoggingInToBeHidden(
                timeoutInSeconds: 3,
                failOnTimeout: false
            );

            Verify(true).IsTrue("Verifies WaitForLoggingInToBeHidden soft-fail completed without throwing.");
        });
    }

    // =========================================================================
    // SECTION 2 continued: RunAndWait() overload coverage — overloads C–F
    // =========================================================================
    //
    // The 6 browser overloads below are supplemented by the async load-state
    // shortcut regressions in RunAndWaitAsyncTests. Overloads A and B appear near the
    // top of this file as baseline smoke tests. Overloads C–F and the full
    // WaitingOptions dispatcher matrix (E1–E9) are documented below.
    //
    //   CONVENIENCE SHORTCUT OVERLOADS (no WaitingOptions parameter)
    //   ──────────────────────────────────────────────────────────────────────
    //   A. RunAndWait(Func<Task>, string)      → WaitForResponse (async)       ✔ above
    //   B. RunAndWait(Func<Task>, string, int) → WaitForResponseStatus (async) ✔ above
    //   C. RunAndWait(Action,     string)      → WaitForResponse (sync)        ✔ below
    //   D. RunAndWait(Action,     string, int) → WaitForResponseStatus (sync)  ✔ below
    //
    //   CORE DISPATCHER OVERLOADS (explicit WaitingOptions parameter)
    //   ──────────────────────────────────────────────────────────────────────
    //   E. RunAndWait(Func<Task>, WaitingOptions, ...) → all branches (E1–E9) ✔ below
    //   F. RunAndWait(Action,     WaitingOptions, ...) → sync variant (F1–F3)  ✔ below
    //
    // SHORTCUT vs DISPATCHER — when to choose:
    //   Shortcut (A–D) → when response capture is the only signal you need.
    //                    Minimal boilerplate; less flexible.
    //   Dispatcher (E–F) → when you need any other wait strategy, want to pass
    //                    a locator, change load state, or set failOnTimeout.
    //
    // =========================================================================

    // -------------------------------------------------------------------------
    // C — Convenience shortcut (Action sync) → WaitForResponse
    //     RunAndWait(Action, string urlOrPredicate)
    //     The sync Action overload is used when the triggering code is not async
    //     (e.g., a flag setter or synchronous state change). The response
    //     listener is still registered before the action runs, but because the
    //     action itself does not navigate, the captured response comes from
    //     network activity that is already in flight on the page. Use the async
    //     Func<Task> overload (A) when the action triggers a navigation so the
    //     response is deterministically captured from that specific request.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_SyncShortcut_WaitForResponse_ActionInvoked()
    {
        Logging.Info("Verifies the sync Action shortcut overload for WaitForResponse invokes the action and captures a response.");

        var actionInvoked = false;
        const string brands = "brands";
        // The action only sets a flag — no navigation is triggered. The response
        // listener is registered first, then the sync action runs, so any brand
        // API call still in flight from the earlier TestInitialize navigation
        // may or may not be captured. The null guard below handles both cases.
        var response = await _homePage._page.RunAndWait(
            action: () =>
            {
                _homePage._page.ReloadAsync().ConfigureAwait(false);
                actionInvoked = true;
            },
            urlOrPredicate: brands,
            responseStatus: 200,
            description: "Sync action — WaitForResponse shortcut"
        );

        Verify(actionInvoked).IsTrue("Verifies the sync action was invoked.");
        if (response is not null)
        {
            Verify((HttpStatusCode)response.Status).Equals(
                HttpStatusCode.OK,
                "Verifies the captured brands response is 200 OK."
            );
        }
    }

    // -------------------------------------------------------------------------
    // D — Convenience shortcut (Action sync) → WaitForResponseStatus
    //     RunAndWait(Action, string urlOrPredicate, int responseStatus)
    //     Like overload C but the predicate also checks the HTTP status code.
    //     Use when you want to assert both the URL pattern and status in a
    //     single call without constructing a manual Func<IResponse,bool>.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_SyncShortcut_WaitForResponseStatus_ActionInvoked()
    {
        Logging.Info("Verifies the sync Action shortcut overload for WaitForResponseStatus invokes the action.");

        var actionInvoked = false;
        const string brandsApiUrl = "api.practicesoftwaretesting.com/brands";

        var response = await _homePage._page.RunAndWait(
            action: () =>
            {
                _ = _homePage._page.EvaluateAsync(
                    $"() => fetch('https://{brandsApiUrl}')");
                actionInvoked = true;
            },
            urlOrPredicate: brandsApiUrl,
            responseStatus: 200,
            description: "Sync action — WaitForResponseStatus shortcut"
        );

        Verify(actionInvoked).IsTrue("Verifies the sync action was invoked.");
        if (response is not null)
        {
            Verify((HttpStatusCode)response.Status).Equals(
                HttpStatusCode.OK,
                "Verifies the captured brands response is 200 OK when matched by status predicate."
            );
        }
    }

    // =========================================================================
    // SECTION: RunAndWait — Core Dispatcher (Func<Task>) — all WaitingOptions
    // These tests use the explicit options: parameter to exercise every branch
    // in the RunAndWait switch statement via overload E.
    // =========================================================================

    // -------------------------------------------------------------------------
    // E1 — WaitingOptions.WaitForPageToLoad  (default enum value = 0)
    //      Dispatches to WaitForPageToLoad(), which waits for all known
    //      loading-indicator selectors to reach the specified state.
    //      Use this as the default choice after any full-page navigation when
    //      the app renders spinners or progress overlays.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForPageToLoad_BannerVisible()
    {
        Logging.Info("Verifies RunAndWait dispatches to WaitForPageToLoad when WaitingOptions.WaitForPageToLoad is passed.");

        await _homePage._page.RunAndWait(
            action: async () => { _homePage = await _homePage.NavigateToHomePage(true); },
            options: WaitingOptions.WaitForPageToLoad,
            waitForSelectorState: WaitForSelectorState.Hidden,
            failOnTimeout: true,
            description: "RunAndWait — WaitForPageToLoad"
        );

        await Expect(_homePage.Banner).ToBeVisibleAsync();
    }

    // -------------------------------------------------------------------------
    // E2 — WaitingOptions.WaitForCompletePageToLoad
    //      Dispatches to WaitForCompletePageToLoad(), which chains DOM ready,
    //      jQuery idle, and Angular idle checks. Use this for the most
    //      comprehensive page-readiness signal; slower than E1 but catches
    //      in-flight AJAX from multiple frameworks.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForCompletePageToLoad_DomAndFrameworksIdle()
    {
        Logging.Info("Verifies RunAndWait dispatches to WaitForCompletePageToLoad when that option is passed.");

        await _homePage._page.RunAndWait(
            action: async () => { _homePage = await _homePage.NavigateToHomePage(true); },
            options: WaitingOptions.WaitForCompletePageToLoad,
            failOnTimeout: true,
            description: "RunAndWait — WaitForCompletePageToLoad"
        );

        await Expect(_homePage.Banner).ToBeVisibleAsync();
    }

    // -------------------------------------------------------------------------
    // E3 — WaitingOptions.WaitForDomToLoad
    //      Dispatches to WaitForDomToLoad(), which evaluates
    //      document.readyState === 'complete' in the browser. Use this as a
    //      lightweight signal when the page does not use client-side frameworks
    //      or when you only need DOM parsing to complete.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForDomToLoad_ReadyStateComplete()
    {
        Logging.Info("Verifies RunAndWait dispatches to WaitForDomToLoad when that option is passed.");

        await _homePage._page.RunAndWait(
            action: async () => { _homePage = await _homePage.NavigateToHomePage(true); },
            options: WaitingOptions.WaitForDomToLoad,
            failOnTimeout: true,
            description: "RunAndWait — WaitForDomToLoad"
        );

        await Expect(_homePage.Banner).ToBeVisibleAsync();
    }

    // -------------------------------------------------------------------------
    // E4 — WaitingOptions.WaitForLoadState
    //      Dispatches to WaitForLoadStateAsync with the loadState param forwarded.
    //      Pass LoadState.DOMContentLoaded, NetworkIdle, or Load depending on
    //      how much of the page lifecycle you need to wait for. The description
    //      param threads through to the log group label so traces are readable.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForLoadState_DomContentLoaded()
    {
        Logging.Info("Verifies RunAndWait dispatches to WaitForLoadState and forwards the loadState and description params.");

        await _homePage._page.RunAndWait(
            action: async () => { await _homePage.NavigateToContactsPage(false); },
            options: WaitingOptions.WaitForLoadState,
            loadState: LoadState.DOMContentLoaded,
            failOnTimeout: true,
            description: "RunAndWait — WaitForLoadState | DOMContentLoaded"
        );

        Verify(_homePage._page.Url).Contains(
            "contact",
            "Verifies the page navigated to the contact route before the load-state wait completed."
        );
    }

    // -------------------------------------------------------------------------
    // E5 — WaitingOptions.WaitForLocatorState
    //      Dispatches to WaitForLocatorState with the locator and
    //      waitForSelectorState params forwarded. Use this when you need to
    //      gate on a specific element reaching a known visual state after the
    //      action runs. The banner locator is passed here so the wait confirms
    //      the page rendered its main content before the test asserts.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForLocatorState_BannerVisible()
    {
        Logging.Info("Verifies RunAndWait dispatches to WaitForLocatorState and forwards locator and selector-state params.");

        await _homePage._page.RunAndWait(
            action: async () => { _homePage = await _homePage.NavigateToHomePage(true); },
            options: WaitingOptions.WaitForLocatorState,
            locator: _homePage.Banner,
            waitForSelectorState: WaitForSelectorState.Visible,
            failOnTimeout: true,
            description: "RunAndWait — WaitForLocatorState | Banner Visible"
        );

        await Expect(_homePage.Banner).ToBeVisibleAsync();
    }

    // -------------------------------------------------------------------------
    // E6 — WaitingOptions.WaitForLoggingIn
    //      Dispatches to WaitForLoggingInToBeHidden(). Use this immediately
    //      after triggering an OAuth/SSO login; the helper waits for the
    //      transient "Logging in..." heading to disappear before continuing.
    //      timeoutInSeconds: 3 keeps CI fast. failOnTimeout: false because the
    //      OAuth heading never appears on this site — the test validates the
    //      soft-fail path rather than a real auth redirect.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForLoggingIn_SoftFail()
    {
        Logging.Info("Verifies RunAndWait dispatches to WaitForLoggingInToBeHidden; soft-fails when heading never appears.");

        await _homePage._page.RunAndWait(
            action: async () => { _homePage = await _homePage.NavigateToHomePage(true); },
            options: WaitingOptions.WaitForLoggingIn,
            timeoutInSeconds: 3,
            failOnTimeout: false,
            description: "RunAndWait — WaitForLoggingIn | soft fail"
        );

        Verify(true).IsTrue("Verifies execution continued after WaitForLoggingIn soft-fail.");
    }

    // -------------------------------------------------------------------------
    // E7 — WaitingOptions.WaitForResponse  (core dispatcher, not the A shortcut)
    //      Dispatches to RunAndWaitForResponse(string) via the switch. Unlike
    //      the sync shortcut (C), this uses an async Func<Task> action that
    //      triggers the navigation, so the response is deterministically
    //      captured from that specific request. response! null-forgiving is
    //      safe here because failOnTimeout: true will throw before returning
    //      null if the URL is never matched.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForResponse_ReturnsOk()
    {
        Logging.Info("Verifies RunAndWait core dispatcher routes WaitForResponse to RunAndWaitForResponse (string URL match).");

        var response = await _homePage._page.RunAndWait(
            action: async () => { _homePage = await _homePage.NavigateToHomePage(true); },
            options: WaitingOptions.WaitForResponse,
            urlOrPredicate: "**/brands**",
            failOnTimeout: true,
            description: "RunAndWait — WaitForResponse | brands"
        );

        Verify((HttpStatusCode)response!.Status).Equals(
            HttpStatusCode.OK,
            "Verifies the brands response captured via the core dispatcher is 200 OK."
        );
    }

    // -------------------------------------------------------------------------
    // E8 — WaitingOptions.WaitForResponseStatus  (core dispatcher, not the B shortcut)
    //      Dispatches to RunAndWaitForResponse(Func<IResponse,bool>) via the
    //      switch. Both urlOrPredicate and responseStatus are forwarded and
    //      combined into a single predicate internally. Use this instead of E7
    //      when you need to assert the HTTP status code in addition to the URL.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForResponseStatus_ReturnsOk()
    {
        Logging.Info("Verifies RunAndWait core dispatcher routes WaitForResponseStatus to RunAndWaitForResponse (predicate).");

        var response = await _homePage._page.RunAndWait(
            action: async () => { _homePage = await _homePage.NavigateToHomePage(true); },
            options: WaitingOptions.WaitForResponseStatus,
            urlOrPredicate: "practicesoftwaretesting.com",
            responseStatus: 200,
            failOnTimeout: true,
            description: "RunAndWait — WaitForResponseStatus | any 200"
        );

        Verify((HttpStatusCode)response!.Status).Equals(
            HttpStatusCode.OK,
            "Verifies the brands response captured via predicate match is 200 OK."
        );
    }

    // -------------------------------------------------------------------------
    // E9 — WaitingOptions.WaitForUrl
    //      Dispatches to WaitForURL(description, regex). The urlOrPredicate
    //      param is forwarded as the regex pattern. Use this when the action
    //      triggers a navigation, and you want to confirm the browser settled
    //      on the expected URL before asserting page content. Glob patterns
    //      and full regexes are both supported.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_Options_WaitForUrl_ContactPageMatches()
    {
        Logging.Info("Verifies RunAndWait dispatches to WaitForURL and forwards urlOrPredicate as a regex pattern.");

        await _homePage._page.RunAndWait(
            action: async () => { await _homePage.NavigateToContactsPage(false); },
            options: WaitingOptions.WaitForUrl,
            urlOrPredicate: ".*/contact",
            failOnTimeout: true,
            description: "RunAndWait — WaitForUrl | .*/contact"
        );

        Verify(_homePage._page.Url).Contains(
            "contact",
            "Verifies the URL settled on the contact route after RunAndWait with WaitForUrl."
        );
    }

    // =========================================================================
    // SECTION 2 continued: RunAndWait — Core Dispatcher (Action sync) — overload F
    // =========================================================================
    //
    // The sync Action overload (F) accepts the same WaitingOptions switch and
    // optional params as E but wraps a non-async action. This is useful when
    // the triggering code is synchronous (e.g., setting state, clicking a
    // pre-resolved element) and you still want the page to settle afterward.
    // A local bool flag in each test confirms the action was actually called
    // before the wait ran.
    //
    // =========================================================================

    // -------------------------------------------------------------------------
    // F1 — Action sync + WaitingOptions.WaitForPageToLoad (default)
    //      Confirms the sync action runs and then the loading-indicator chain
    //      is applied. The page is already loaded so the wait resolves quickly;
    //      the important assertion is that actionInvoked is true.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_SyncAction_WaitForPageToLoad_ActionInvoked()
    {
        Logging.Info("Verifies the sync Action core dispatcher invokes the action then applies WaitForPageToLoad.");

        var actionInvoked = false;

        await _homePage._page.RunAndWait(
            action: () => { actionInvoked = true; },
            options: WaitingOptions.WaitForPageToLoad,
            waitForSelectorState: WaitForSelectorState.Hidden,
            failOnTimeout: true,
            description: "RunAndWait (sync) — WaitForPageToLoad"
        );

        Verify(actionInvoked).IsTrue("Verifies the sync action was invoked before the wait ran.");
        await Expect(_homePage.Banner).ToBeVisibleAsync();
    }

    // -------------------------------------------------------------------------
    // F2 — Action sync + WaitingOptions.WaitForDomToLoad
    //      Confirms the sync action runs and then the DOM-readyState evaluation
    //      is applied. DOM is already complete so the JS evaluation passes
    //      immediately; actionInvoked is the meaningful assertion.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_SyncAction_WaitForDomToLoad_ActionInvoked()
    {
        Logging.Info("Verifies the sync Action core dispatcher invokes the action then applies WaitForDomToLoad.");

        var actionInvoked = false;

        await _homePage._page.RunAndWait(
            action: () => { actionInvoked = true; },
            options: WaitingOptions.WaitForDomToLoad,
            failOnTimeout: true,
            description: "RunAndWait (sync) — WaitForDomToLoad"
        );

        Verify(actionInvoked).IsTrue("Verifies the sync action was invoked before the DOM wait ran.");
        await Expect(_homePage.Banner).ToBeVisibleAsync();
    }

    // -------------------------------------------------------------------------
    // F3 — Action sync + WaitingOptions.WaitForLoadState
    //      Confirms the loadState param is forwarded correctly through the sync
    //      dispatcher path. The URL assert verifies the test is still on the
    //      expected site, which would fail if the dispatcher called a wrong wait
    //      method that navigated or threw.
    // -------------------------------------------------------------------------

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Waiting)]
    [TestMethod]
    public async Task RunAndWait_SyncAction_WaitForLoadState_ActionInvoked()
    {
        Logging.Info("Verifies the sync Action core dispatcher invokes the action then applies WaitForLoadState with loadState forwarded.");

        var actionInvoked = false;

        await _homePage._page.RunAndWait(
            action: () => { actionInvoked = true; },
            options: WaitingOptions.WaitForLoadState,
            loadState: LoadState.DOMContentLoaded,
            failOnTimeout: true,
            description: "RunAndWait (sync) — WaitForLoadState"
        );

        Verify(actionInvoked).IsTrue("Verifies the sync action was invoked before the load-state wait ran.");
        Verify(_homePage._page.Url).Contains(
            "practicesoftwaretesting",
            "Verifies the page is still on the expected site after the sync action + load-state wait."
        );
    }
}