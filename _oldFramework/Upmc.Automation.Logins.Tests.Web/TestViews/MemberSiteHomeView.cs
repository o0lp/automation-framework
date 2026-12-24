using Upmc.Automation.Selenium.WebControls.Orchid;

namespace Upmc.Automation.Logins.Web.Tests.TestViews;

// ReSharper disable MemberCanBeMadeStatic.Local
internal class MemberSiteHomeView : MemberSiteBaseView
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MemberSiteHomeView"/> class.
    /// </summary>
    /// <param name="seleniumBase">
    /// An instance of <see cref="SeleniumBase"/> used to initialize the base functionality for the view.
    /// </param>
    public MemberSiteHomeView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        CheckForOnBoardingPage();
    }

    /// <summary>
    /// Logs the user off from the MemberSite web application.
    /// </summary>
    /// <remarks>
    /// This method performs the following actions:
    /// 1. Checks for the onboarding page.
    /// 2. Opens the profile popup.
    /// 3. Executes the logout actions, including clicking the logout button and waiting for it to become stale.
    /// </remarks>
    /// <returns>
    /// An instance of <see cref="LoggedOutView"/> representing the state of the application after the user has logged out.
    /// </returns>
    public LoggedOutView LogOffFromWebsite()
    {
        CheckForOnBoardingPage();
        OpenProfilePopup();
        SeleniumBaseInstance.DoPageTransition(LogoutActions, false, IntermediateTimeout, MediumQuickTimeout);
        return CreatePage<LoggedOutView>();
        static void LogoutActions()
        {
            LogoutButtonBy.WaitUntilVisible(SeleniumBaseInstance);
            SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicking the logout link located by \"{LogoutButtonBy.Criteria}\".");
            GetWebControl<OrchidButton>(LogoutButtonBy).JScriptClick();
            LogoutButtonBy.WaitUntilStale(SeleniumBaseInstance);
        }
    }

    /// <summary>
    /// Verifies the visibility of the menu on the Member Site Home page.
    /// </summary>
    /// <param name="sa">An instance of <see cref="SoftAssertions"/> used to assert the visibility of the menu.</param>
    /// <returns>The current instance of <see cref="MemberSiteHomeView"/> for method chaining.</returns>
    public MemberSiteHomeView VerifyMembersHomePage(SoftAssertions sa)
    {
        var actual = MenuHomeButtonBy.DoesElementExist(SeleniumBaseInstance);

        sa.ShouldBeTrue(actual, "The menu on the Home page was expected to be visible!");
        return this;
    }

    private static By LogoutButtonBy => By.CssSelector("div.panel-footer > ods-button");
    private static By NavHeaderNameLinkBy => By.CssSelector("a.name[aria-label='Visit your profile, Healthplan Member.']");
    private static By OnBoardingWelcomeBy => By.CssSelector("#main-content-region > onboarding-welcome");
    private static By ProfileLinkBy => By.CssSelector("nav > a[aria-label='Visit your profile, Healthplan Member.']");
    private static By RetrieveProfileBy => By.CssSelector("#main-content-region > member-site-finish-sign-in > div");
    private static By SkipAndGotHomeLinkBy => By.CssSelector("div > p > ods-link");
    private Hyperlink SkipAndGotoHomeScreenOdsLink => GetWebControlWhenVisible<Hyperlink>(SkipAndGotHomeLinkBy);
    private Hyperlink NavHeaderNameLink => GetWebControl<Hyperlink>(NavHeaderNameLinkBy);

    private void CheckForOnBoardingPage()
    {
        try
        {
            var locators = new List<By>
            {
                OnBoardingWelcomeBy,
                ProfileLinkBy,
                RetrieveProfileBy
            };
            var waitFor = new Func<IWebDriver, bool>(_ =>
            {
                var locator = locators.FirstOrDefault(locator => locator.ElementExists(SeleniumBaseInstance, QuickTimeout, UltraFastTimeout));

                switch (true)
                {
                    case { } when locator is null:
                        return false;
                    default:
                        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"The element located by \"{locator.Criteria}\" exists in the DOM");
                        switch (true)
                        {
                            case { } when locator == OnBoardingWelcomeBy:
                                SkipOnboarding();
                                break;
                            case { } when locator == ProfileLinkBy:
                                return true;
                            case { } when locator == RetrieveProfileBy:
                                locator.WaitUntilStale(SeleniumBaseInstance, MediumLongTimeout, MediumQuickTimeout);
                                break;
                        }

                        return false;
                }
            });

            SeleniumBaseInstance.WaitFor(waitFor, VeryLongTimeout, QuickTimeout);
        } catch (WebDriverTimeoutException ex)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"An error occurred while navigating to the Home page: {ex.Message}");
            throw;
        } catch (Exception ex)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"An error occurred while navigating to the Home page: {ex.Message}");
            throw;
        }
    }

    private void OpenProfilePopup()
    {
        SeleniumBaseInstance.DoPageTransition(ClickActions, false, IntermediateTimeout, MediumQuickTimeout);
        LogoutButtonBy.WaitUntilExists(SeleniumBaseInstance, IntermediateTimeout, MediumQuickTimeout);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Opened the Profile popup on the Member  website.");
        return;
        void ClickActions()
        {
            NavHeaderNameLinkBy.WaitUntilVisible(SeleniumBaseInstance, IntermediateTimeout, MediumQuickTimeout);
            NavHeaderNameLink.JScriptClick();
            NavHeaderNameLinkBy.WaitUntilNoLongerExists(SeleniumBaseInstance, MediumFastTimeout, QuickTimeout);
        }
    }

    private void SkipOnboarding()
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Skipping onboarding.");
        SeleniumBaseInstance.DoPageTransition(ClickActions, false, MediumShortTimeout, QuickTimeout);
        return;
        void ClickActions()
        {
            var location = SkipAndGotoHomeScreenOdsLink.Location;
            var height = SkipAndGotoHomeScreenOdsLink.Size.Height / 2;
            var innerText = SkipAndGotoHomeScreenOdsLink.InnerText;

            WebDriver.ScrollPage(location.X, location.Y + height);
            SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicking the \"{innerText}\" ods-link");
            SkipAndGotoHomeScreenOdsLink.JScriptClick();
        }
    }
}