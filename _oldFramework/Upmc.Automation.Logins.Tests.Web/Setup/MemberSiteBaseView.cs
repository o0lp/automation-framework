#nullable enable
namespace Upmc.Automation.Logins.Web.Tests.Setup;

internal class MemberSiteBaseView(SeleniumBase seleniumBase) : PageObjectsBase(seleniumBase)
{
    public T GetSignOutText<T>(out TextVerificationSettings signOutTextValues)
    {
        signOutTextValues = TextVerificationSettings.GetHeaderDescriptionText(nameof(LoggedOutView));
        return CreatePage<T>();
    }

    public T VerifySignOutText<T>(SoftAssertions sa, TextVerificationSettings signOutTextValues)
    {
        var actual = SignOutDescription.Text;
        sa.ShouldContain(actual, signOutTextValues.SignOutMessage, $"actual {actual} contains {signOutTextValues.SignOutMessage}");
        return CreatePage<T>();
    }

    public static void WaitForPageToLoad(
        ApplicationTitles appTitle = ApplicationTitles.ConsumerPortal,
        ApplicationTimeouts timeoutMs = ApplicationTimeouts.PageLoad)
    {
        SeleniumBaseInstance.WaitForPageIdleState(timeoutMs);
        SeleniumBaseInstance.WaitFor(d => d.Title.HasValue(appTitle.Description()), timeoutMs);
        WebDriver.SwitchTo().ActiveElement();
    }

    public static void WaitForRequiredElement(
        By by,
        string view = "",
        ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
        ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
    {
        var logEvent = view.IsNullOrEmpty()
            ? "The current view has finished loading!"
            : $"The {view} has finished loading!";

        by.WaitForVisibilityOfAllElements(SeleniumBaseInstance, timeout, pollingInterval);
        SeleniumBaseInstance.WriteEvent(LogEventType.ScreenShot, logEvent);
    }

    #region LocatorsAndElements

    public static string? ClassName { get; set; }
    public static By GetHeaderLocator(PageHeaders header) => By.XPath($"//h1[contains(text(), '{header.Description()}')]");
    public static By ContinueButtonBy => By.XPath("//*[@value='Continue']");
    public static By MenuHomeButtonBy => By.CssSelector("member-site-root > header > nav > button.active");
    public static By HomeTabBy => By.XPath("//one-app-launcher-header/button");
    public static By LeadTypeDropdownBy => By.CssSelector("#p3");
    public static By LoginLinkBy => By.CssSelector("a.login-anchor");
    public static By LogoImageBy => By.CssSelector("img[alt='logo']");
    public static By PasswordTextInputBy => By.CssSelector("#password");
    public static By PerfectScrollbarBy => By.CssSelector("perfect-scrollbar.site-content__aside.nav--is-open");
    public static By SignOutMessageBy => By.CssSelector("h2.signout-message");
    public static By TwoStepAuthenticationHeaderBy => By.XPath("//h1[contains(text(), 'Two-step authentication')]");

    private static TextArea SignOutDescription => GetWebControlWhenVisible<TextArea>(By.CssSelector("h2.signout-message"));
    #endregion
}