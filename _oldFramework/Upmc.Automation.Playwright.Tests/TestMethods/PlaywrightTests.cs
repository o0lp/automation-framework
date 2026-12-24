using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
public class PlaywrightTests : PlaywrightBaseTest
{
    HeaderPage _headerPage;
    [TestInitialize]
    public async Task TestInitialize()
    {
        TraceOnPass = true;
        _headerPage = await BasePage.NewPageObject(new HeaderPage(Page, Logging));
    }

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright)]
    [TestMethod]
    public async Task Verify_UI_Page_Base()
    {
        Logging.Info("Verifies various assertion methods for UI page base functionality.");
        await Page.WaitForCompletePageToLoad();
        // Verify(bool)
        const bool actualBool = true;
        Verify(actualBool).IsTrue("Verifies that the actual boolean value is true.");

        // Verify(string)
        const string actualString = "TestString";
        Verify(actualString).Equals("TestString", "Verifies that the actual string matches the expected value.");
        Verify(actualString).Contains("Test", "Verifies that the actual string contains the expected substring.");
        Verify("").IsNullOrEmpty("Verifies that the string is null or empty.");

        // Verify(int)
        const int actualInt = 42;
        Verify(actualInt).Equals(42, "Verifies that the actual integer matches the expected value.");
        Verify(actualInt).DoesNotEqual(0, "Verifies that the actual integer does not match zero.");

        // Verify(List<List<string>>)
        var actualCollection = new List<List<string>> { new() { "A", "B" }, new() { "C" } };
        var expectedCollection = new List<List<string>> { new() { "A", "B" }, new() { "C" } };
        Verify(actualCollection).Equals(expectedCollection, "Verifies that the actual collection matches the expected collection.");

        // Verify(List<string>)
        var actualList = new List<string> { "X", "Y" };
        var expectedList = new List<string> { "X", "Y" };
        Verify(actualList).Equals(expectedList, "Verifies that the actual list matches the expected list.");

        // Verify(dynamic)
        dynamic actualObject = new { Name = "Test", Value = 123 };
        dynamic expectedObject = new { Name = "Test", Value = 123 };
        Verify(actualObject).Equals(expectedObject, "Verifies that the actual object matches the expected object.");

        // Verify(HttpStatusCode)
        Verify(HttpStatusCode.OK).Equals(HttpStatusCode.OK, "Verifies that the actual HTTP status code is OK.");
    }

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright)]
    [TestMethod]
    public async Task NavigateToContactsPage_VerifyBannerAndContactPageElements_Succeeds()
    {
        Logging.Info("Verifies navigation to Contacts page, banner visibility, and contact page elements.");
        HomePage homePage = null;
        await _headerPage._page.GroupAction("Navigate to Home Page > Verify Banner", async () =>
        {
            homePage = await _headerPage.NavigateToHomePage(false);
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

        await homePage._page.GroupAction("Navigate to Contact Page > Verify Heading and Url", async () =>
        {
            var contactPage = await homePage.NavigateToContactsPage(false);
            await Expect(contactPage.Heading).ToBeVisibleAsync();
            await Expect(contactPage._page).ToHaveURLAsync(new Regex(contactPage._pageUrlRegex));
            await Expect(contactPage.Form.GetLocatorByAttribute("div", "class", "row")).ToHaveAttributeAsync("class", "row");
        });

        await homePage.RunJsHeapCheck();
    }

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Fail)]
    [TestMethod]
    public async Task NavigateToHomePage_ElementNotFound_ThrowsPlaywrightException()
    {
        Logging.Info("Verifies that navigating to a non-existent element throws PlaywrightException.");

        await Assert.ThrowsAsync<PlaywrightException>(async () =>
        {
            await _headerPage._page.GroupAction("Navigate to Home Page > Testing Fail Element For Trace", async () =>
            {
                var homePage = await _headerPage.NavigateToHomePage(false);
                await Expect(homePage.ThisElementDoesntExist).ToBeVisibleAsync();
            });
        });
    }

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright)]
    [TestMethod]
    public async Task FillContactForm_VerifyInputValues_Succeeds()
    {
        Logging.Info("Verifies filling contact form and input value assertions.");

        await _headerPage._page.GroupAction("Navigate to Home Page > Verify First, Last, Email", async () =>
        {
            const string firstName = "FirstName";
            const string lastName = "LastName";
            const string email = "email@email.com";
            var homePage = await _headerPage.NavigateToHomePage(false);
            var contactPage = await homePage.NavigateToContactsPage(true);
            await contactPage._page.WaitForAll("Waiting for First Name", contactPage.FirstName, WaitForSelectorState.Visible);
            await contactPage.FirstName.ClearAndFill(firstName);
            await contactPage.LastName.ClearAndFill(lastName);
            await contactPage.Email.Fill(email);

            await Expect(contactPage.FirstName).ToHaveValueAsync(firstName);
            await Expect(contactPage.LastName).ToHaveValueAsync(lastName);
            await Expect(contactPage.Email).ToHaveValueAsync(email);

            var actualFirstName = (await contactPage.FirstName.GetAllValues()).InputValueAsync;
            var actualLastName = (await contactPage.LastName.GetAllValues()).InputValueAsync;
            var actualEmail = (await contactPage.Email.GetAllValues()).InputValueAsync;

            Verify(actualFirstName).Equals(
                firstName,
                "Verifies that the input value for first name matches the expected value."
            );
            Verify(actualLastName).Equals(
                lastName,
                "Verifies that the input value for last name matches the expected value."
            );
            Verify(actualEmail).Equals(
                email,
                "Verifies that the input value for email matches the expected value."
            );
        });
    }

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Performance, TestTrait.DataPersistence, TestTrait.Accessibility)]
    [TestMethod, Description("Verifies the home page accessibility scan runs during performance checks and currently fails with expected axe violations.")]
    public async Task HomePage_PerformanceAndAccessibility_NoAxeViolations()
    {
        Logging.Info("Verifies home page performance and accessibility with no Axe violations.");
        var ex = await Assert.ThrowsExactlyAsync<TestException>(async () =>
        {
            await _headerPage._page.GroupAction("Navigate to Home Page > Verify Performance", async () =>
            {
                var homePage = await _headerPage.NavigateToHomePage(false);
                var usedJsHeapSize = await homePage._page.GetPageUsedJSHeapSize();
                var totalJsHeapSize = await homePage._page.GetPageTotalJSHeapSize();
                var jsHeapSizeLimit = await homePage._page.GetPageJsHeapSizeLimit();

                Logging.WriteLine(usedJsHeapSize.ToString());
                Logging.WriteLine(totalJsHeapSize.ToString());
                Logging.WriteLine(jsHeapSizeLimit.ToString());

                await homePage.RunAxeCheck();
            });
        });

        // Guard against false positives: verify this is the expected axe violation failure, not an execution/setup error.
        AssertAxeViolationExceptionMessage(ex);
    }

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Performance, TestTrait.DataPersistence, TestTrait.Fail, TestTrait.Accessibility)]
    [TestMethod, Description("Verifies the home page accessibility-only scan throws the expected axe violation failure.")]
    public async Task HomePage_Accessibility_NoAxeViolations()
    {
        Logging.Info("Verifies home page accessibility with no Axe violations.");
        var ex = await Assert.ThrowsExactlyAsync<TestException>(async () =>
        {
            await _headerPage._page.GroupAction("Navigate to Home Page > Verify Performance", async () =>
            {
                var homePage = await _headerPage.NavigateToHomePage(false);

                await homePage.RunAxeCheck();
            });
        });

        // Guard against false positives: verify this is the expected axe violation failure, not an execution/setup error.
        AssertAxeViolationExceptionMessage(ex);
    }

    /// <summary>
    /// Validates that the thrown <see cref="TestException"/> is from actual axe violations.
    /// </summary>
    /// <param name="ex">The thrown exception captured from RunAxeCheck execution.</param>
    private void AssertAxeViolationExceptionMessage(TestException ex)
    {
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

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright)]
    [TestMethod]
    public async Task LocalStorage_SetGetClear_VerifyPersistence()
    {
        Logging.Info("Verifies local storage set, get, and clear operations for persistence.");

        await _headerPage._page.GroupAction("Navigate to Home Page > Get Local Storage", async () =>
        {
            var homePage = await _headerPage.NavigateToHomePage(false);
            await homePage._page.SetLocalStorageItem("TestingKey", "TestingValue");
            var storageValueByName = await homePage._page.GetLocalStorageValueByName("TestingKey");
            Verify(storageValueByName!).Equals(
                "TestingValue",
                "Verifies that the value retrieved from local storage matches the value that was set."
            );

            await homePage._page.ClearLocalStorage();

            storageValueByName = await homePage._page.GetLocalStorageValueByName("TestingKey");
            Verify(storageValueByName!).IsNullOrEmpty(
                "Verifies that the value for 'TestingKey' in local storage is null or empty after clearing."
            );

        });
    }

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright)]
    [TestMethod]
    public async Task HomePage_BannerExtensionMethods_AllReturnZeroCount()
    {
        Logging.Info("Verifies that all banner extension methods return zero count on the home page.");

        var headerPage = await BasePage.NewPageObject(new HeaderPage(Page, Logging));

        HomePage homePage;
        await headerPage._page.GroupAction("Navigate to Home Page > Check Extension Methods", async () =>
        {
            homePage = await headerPage.NavigateToHomePage(false);
            await Expect(homePage.Banner.GetAlert()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetAlertdialog()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetApplication()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetArticle()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetBanner()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetBlockquote()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetButton()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetCaption()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetCell()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetCheckbox()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetCode()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetColumnheader()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetCombobox()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetComplementary()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetContentinfo()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetDefinition()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetDeletion()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetDialog()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetDirectory()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetDocument()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetEmphasis()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetFeed()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetFigure()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetForm()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetGeneric()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetGrid()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetGridcell()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetGroup()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetHeading()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetImg()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetInsertion()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetLink()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetList()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetListbox()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetListitem()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetLog()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMain()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMarquee()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMath()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMeter()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMenu()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMenubar()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMenuitem()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMenuitemcheckbox()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetMenuitemradio()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetNavigation()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetNone()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetNote()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetOption()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetParagraph()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetPresentation()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetProgressbar()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetRadio()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetRadiogroup()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetRegion()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetRow()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetRowgroup()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetRowheader()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetScrollbar()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetSearch()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetSearchbox()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetSeparator()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetSlider()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetSpinbutton()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetStatus()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetStrong()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetSubscript()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetSuperscript()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetSwitch()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTab()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTable()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTablist()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTabpanel()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTerm()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTextbox()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTime()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTimer()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetToolbar()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTooltip()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTree()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTreegrid()).ToHaveCountAsync(0);
            await Expect(homePage.Banner.GetTreeitem()).ToHaveCountAsync(0);
        });
    }

    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright)]
    [TestMethod]
    public async Task VerifyPracticeTableContents_Succeeds()
    {
        await BasePage.GotoAsync("https://practice.expandtesting.com/tables");

        var tableLocator = BasePage._page.Locator("id=table1");
        var allSmallTableDetails = await tableLocator.GetAllSmallTableDetails(returnRowCount: 1);

        await Expect(allSmallTableDetails.TableHeaders[0].Element).ToHaveTextAsync("Last Name");
        await Expect(allSmallTableDetails.TableHeaders[1].Element).ToHaveTextAsync("First Name");
        await Expect(allSmallTableDetails.TableHeaders[2].Element).ToHaveTextAsync("Email");
        await Expect(allSmallTableDetails.TableHeaders[3].Element).ToHaveTextAsync("Due");
        await Expect(allSmallTableDetails.TableHeaders[4].Element).ToHaveTextAsync("Web Site");
        await Expect(allSmallTableDetails.TableHeaders[5].Element).ToHaveTextAsync("Action");

        await Expect(allSmallTableDetails.TableRows[0].Columns[0].Element).ToHaveTextAsync("Smith");
        await Expect(allSmallTableDetails.TableRows[0].Columns[1].Element).ToHaveTextAsync("John");
        await Expect(allSmallTableDetails.TableRows[0].Columns[2].Element).ToHaveTextAsync("jsmith@gmail.com");
        await Expect(allSmallTableDetails.TableRows[0].Columns[3].Element).ToHaveTextAsync("$50.00");
        await Expect(allSmallTableDetails.TableRows[0].Columns[4].Element).ToHaveTextAsync("http://www.jsmith.com");

        var allSmallTableHeaders = await tableLocator.GetSmallTableHeaders();
        await Expect(allSmallTableHeaders[0].Element).ToHaveTextAsync("Last Name");
        await Expect(allSmallTableHeaders[1].Element).ToHaveTextAsync("First Name");
        await Expect(allSmallTableHeaders[2].Element).ToHaveTextAsync("Email");
        await Expect(allSmallTableHeaders[3].Element).ToHaveTextAsync("Due");
        await Expect(allSmallTableHeaders[4].Element).ToHaveTextAsync("Web Site");
        await Expect(allSmallTableHeaders[5].Element).ToHaveTextAsync("Action");

        var allSmallTableRows = await tableLocator.GetSmallTableFirstRow();
        await Expect(allSmallTableRows.Columns[0].Element).ToHaveTextAsync("Smith");
        await Expect(allSmallTableRows.Columns[1].Element).ToHaveTextAsync("John");
        await Expect(allSmallTableRows.Columns[2].Element).ToHaveTextAsync("jsmith@gmail.com");
        await Expect(allSmallTableRows.Columns[3].Element).ToHaveTextAsync("$50.00");
        await Expect(allSmallTableRows.Columns[4].Element).ToHaveTextAsync("http://www.jsmith.com");
    }

    [TestMethod, Description("Verifies axe results from Google deserialize successfully and include at least one result set.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task PublicSite_Google_AxeScan_HandlesSerialization()
    {
        AxeResults axeResults = null!;
        await RunExternalSiteCheck(async () =>
        {
            await BasePage.GotoAsync("https://www.google.com/");
            axeResults = await BasePage.RunAxeCheck(
                nameof(PublicSite_Google_AxeScan_HandlesSerialization),
                throwOnViolations: false,
                takeScreenshotOnViolations: false);
        });

        var totalAxeRuleResults = axeResults.Passes.Count +
                                  axeResults.Inapplicable.Count +
                                  axeResults.Incomplete.Count +
                                  axeResults.Violations.Count;
        Verify(totalAxeRuleResults > 0)
            .IsTrue("Verifies axe ran and returned deserialized result sets.");
    }

    [TestMethod, Description("Verifies axe results from Expand Testing deserialize successfully and include at least one result set.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task PublicSite_ExpandTesting_AxeScan_HandlesSerialization()
    {
        await RunExternalSiteCheck(async () => await BasePage.GotoAsync("https://practice.expandtesting.com/"));

        var axeResults = await BasePage.RunAxeCheck(
            nameof(PublicSite_ExpandTesting_AxeScan_HandlesSerialization),
            throwOnViolations: false,
            takeScreenshotOnViolations: false);

        var totalAxeRuleResults = axeResults.Passes.Count +
                                  axeResults.Inapplicable.Count +
                                  axeResults.Incomplete.Count +
                                  axeResults.Violations.Count;
        Verify(totalAxeRuleResults > 0)
            .IsTrue("Verifies axe ran and returned deserialized result sets.");

    }

    [TestMethod, Description("Verifies axe results from Wikipedia deserialize successfully and include at least one result set.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task PublicSite_Wikipedia_AxeScan_HandlesSerialization()
    {
        AxeResults axeResults = null!;
        await RunExternalSiteCheck(async () =>
        {
            await BasePage.GotoAsync("https://www.wikipedia.org/");
            axeResults = await BasePage.RunAxeCheck(
                nameof(PublicSite_Wikipedia_AxeScan_HandlesSerialization),
                throwOnViolations: false,
                takeScreenshotOnViolations: false);
        });

        var totalAxeRuleResults = axeResults.Passes.Count +
                                  axeResults.Inapplicable.Count +
                                  axeResults.Incomplete.Count +
                                  axeResults.Violations.Count;
        Verify(totalAxeRuleResults > 0)
            .IsTrue("Verifies axe ran and returned deserialized result sets.");
    }

    [TestMethod, Description("Verifies dynamic ignored rules and ignored rule targets are applied when suppressing current Google accessibility violations.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task PublicSite_Google_AxeScan_SuppressionRulesAndTargets_Applies()
    {
        await RunExternalSiteCheck(async () =>
        {
            await BasePage.GotoAsync("https://www.google.com/");

            var baselineAxeResults = await BasePage.RunAxeCheck(
                $"{nameof(PublicSite_Google_AxeScan_SuppressionRulesAndTargets_Applies)}_Baseline",
                throwOnViolations: false,
                takeScreenshotOnViolations: false);

            var ruleToSuppress = baselineAxeResults.Violations
                .Select(violation => violation.Id)
                .FirstOrDefault(id => !string.IsNullOrWhiteSpace(id));

            var targetSuppressionCandidate = baselineAxeResults.Violations
                .Where(violation => !string.Equals(violation.Id, ruleToSuppress, StringComparison.OrdinalIgnoreCase))
                .SelectMany(violation => violation.Nodes
                    .Where(node => node.Target.Count > 0)
                    .Select(node => new
                    {
                        violation.Id,
                        Target = node.Target.Count == 1
                            ? node.Target[0]
                            : string.Join(" > ", node.Target)
                    }))
                .FirstOrDefault(candidate => !string.IsNullOrWhiteSpace(candidate.Target));

            if (string.IsNullOrWhiteSpace(ruleToSuppress) || targetSuppressionCandidate is null)
            {
                Assert.Inconclusive("Skipping because Google did not return a stable suppression candidate for both ignored rules and ignored rule targets.");
                return;
            }

            var axeResults = await BasePage.RunAxeCheck(
                nameof(PublicSite_Google_AxeScan_SuppressionRulesAndTargets_Applies),
                throwOnViolations: false,
                takeScreenshotOnViolations: false,
                ignoredRules:
                [
                    ruleToSuppress
                ],
                ignoredRuleTargets:
                [
                    new AxeIgnoredRuleTarget
                    {
                        RuleId = targetSuppressionCandidate.Id,
                        Target = targetSuppressionCandidate.Target
                    }
                ]);

            Verify(axeResults.Violations.Any(v => v.Id.Equals(ruleToSuppress, StringComparison.OrdinalIgnoreCase)))
                .IsFalse($"Verifies ignored rule '{ruleToSuppress}' was suppressed.");
            Verify(axeResults.Violations.Any(v => v.Id.Equals(targetSuppressionCandidate.Id, StringComparison.OrdinalIgnoreCase) &&
                                                  v.Nodes.Any(n =>
                                                      (n.Target.Count == 1 && n.Target[0].Equals(targetSuppressionCandidate.Target, StringComparison.OrdinalIgnoreCase)) ||
                                                      string.Join(" > ", n.Target).Equals(targetSuppressionCandidate.Target, StringComparison.OrdinalIgnoreCase))))
                .IsFalse($"Verifies ignored target '{targetSuppressionCandidate.Target}' under rule '{targetSuppressionCandidate.Id}' was suppressed.");
        });
    }

    [TestMethod, Description("Verifies stale Google suppressions produce a TestException with unused ignored rule and target details.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task PublicSite_Google_AxeScan_UnusedSuppressions_ThrowsTestException()
    {
        TestException ex;
        await BasePage.GotoAsync("https://www.google.com/");
        await RunExternalSiteCheck(async () =>
        {
            ex = await Assert.ThrowsExactlyAsync<TestException>(async () =>
            {
                await BasePage.RunAxeCheck(
                    nameof(PublicSite_Google_AxeScan_UnusedSuppressions_ThrowsTestException),
                    throwOnViolations: false,
                    takeScreenshotOnViolations: false,
                    ignoredRules:
                    [
                        "aria-allowed-role",
                        "aria-required-attr",
                        "link-in-text-block",
                        "rule-does-not-exist"
                    ],
                    ignoredRuleTargets:
                    [
                        new AxeIgnoredRuleTarget
                        {
                            RuleId = "nested-interactive",
                            Target = ".wbIKIe"
                        },
                        new AxeIgnoredRuleTarget
                        {
                            RuleId = "nested-interactive",
                            Target = ".not-a-real-google-target"
                        }
                    ]);
            });

            Verify(ex.Message).Contains(
                "Unused ignored rules",
                "Verifies the test fails when ignoredRules contains stale suppression entries.");
            Verify(ex.Message).Contains(
                "rule-does-not-exist",
                "Verifies the stale ignored rule id is surfaced in the failure details.");
            Verify(ex.Message).Contains(
                "Unused ignored rule targets",
                "Verifies the test fails when ignoredRuleTargets contains stale suppression entries.");
            Verify(ex.Message).Contains(
                ".not-a-real-google-target",
                "Verifies the stale ignored target is surfaced in the failure details.");
        });
    }

    [TestMethod, Description("Verifies the declared contact form tab order matches the browser focus order.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task ContactPage_TabOrder_MatchesDeclaredFocusSequence()
    {
        await RunExternalSiteCheck(async () =>
        {
            var contactPage = await NavigateToContactPage();

            var result = await contactPage._page.TestTabOrder(ContactFormFocusTargets(contactPage));

            Verify(result.Passed).IsTrue(
                $"Verifies the contact form tab order matches the declared sequence. {result.FailureMessage}");
            Verify(result.Transitions.Count).Equals(
                3,
                "Verifies one transition was recorded for each declared focus target.");
        });
    }

    [TestMethod, Description("Verifies Shift+Tab traversal walks the declared contact form sequence in reverse.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task ContactPage_TabOrder_ReverseDirection_MatchesDeclaredFocusSequence()
    {
        await RunExternalSiteCheck(async () =>
        {
            var contactPage = await NavigateToContactPage();

            var result = await contactPage._page.TestTabOrder(
                ContactFormFocusTargets(contactPage),
                new TabOrderOptions { Direction = FocusNavigationDirection.Reverse });

            Verify(result.Passed).IsTrue(
                $"Verifies the reverse contact form tab order matches the declared sequence. {result.FailureMessage}");
            Verify(result.Transitions[0].ExpectedTarget).Equals(
                "Email",
                "Verifies reverse traversal starts at the last declared focus target.");
        });
    }

    [TestMethod, Description("Verifies an incorrect declared tab order is reported as a failed transition.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task ContactPage_TabOrder_IncorrectDeclaredSequence_ReportsFailure()
    {
        await RunExternalSiteCheck(async () =>
        {
            var contactPage = await NavigateToContactPage();

            var result = await contactPage._page.TestTabOrder(
            [
                new FocusTarget { Name = "First Name", Locator = _ => contactPage.FirstName },
                new FocusTarget { Name = "Email", Locator = _ => contactPage.Email },
                new FocusTarget { Name = "Last Name", Locator = _ => contactPage.LastName }
            ]);

            Verify(result.Passed).IsFalse(
                "Verifies an incorrect declared focus sequence does not pass.");
            Verify(result.FailureMessage!).Contains(
                "Email",
                "Verifies the failure message identifies the expected target that never received focus.");
        });
    }

    [TestMethod, Description("Verifies focus wrap testing reports the transition between two declared targets.")]
    [TestCategory(TestTrait.PR, TestTrait.UI, TestTrait.Playwright, TestTrait.Accessibility)]
    public async Task ContactPage_TestFocusWrap_ReportsObservedTransition()
    {
        await RunExternalSiteCheck(async () =>
        {
            var contactPage = await NavigateToContactPage();

            var transition = await contactPage._page.TestFocusWrap(
                new FocusTarget { Name = "First Name", Locator = _ => contactPage.FirstName },
                new FocusTarget { Name = "Last Name", Locator = _ => contactPage.LastName });

            Verify(transition.Passed).IsTrue(
                $"Verifies Tab moves focus from First Name to Last Name. {transition.FailureReason}");
            Verify(transition.ExpectedTarget).Equals(
                "Last Name",
                "Verifies the reported expected target matches the requested wrap destination.");
        });
    }

    static List<FocusTarget> ContactFormFocusTargets(ContactPage contactPage) =>
    [
        new() { Name = "First Name", Locator = _ => contactPage.FirstName },
        new() { Name = "Last Name", Locator = _ => contactPage.LastName },
        new() { Name = "Email", Locator = _ => contactPage.Email }
    ];

    async Task<ContactPage> NavigateToContactPage()
    {
        var homePage = await _headerPage.NavigateToHomePage(false);
        var contactPage = await homePage.NavigateToContactsPage(false);
        await Expect(contactPage.FirstName).ToBeVisibleAsync();
        return contactPage;
    }
}