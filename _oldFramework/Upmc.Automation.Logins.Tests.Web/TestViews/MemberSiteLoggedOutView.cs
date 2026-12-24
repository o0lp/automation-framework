namespace Upmc.Automation.Logins.Web.Tests.TestViews;

internal class MemberSiteLoggedOutView : MemberSiteBaseView
{
    public MemberSiteLoggedOutView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(SignOutMessageBy, nameof(LoggedOutView));
    }

    public B2CLoginView OpenLoginPage()
    {
        SeleniumBaseInstance.DoPageTransition(ClickAction);
        return CreatePage<B2CLoginView>();
        static void ClickAction()
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Information, "Clicked Login Link.");
            LoginHyperlink.JScriptClick();
        }
    }

    public MemberSiteLoggedOutView GetSignOutText(out TextVerificationSettings signOutTextValues)
    {
        signOutTextValues = TextVerificationSettings.GetHeaderDescriptionText(nameof(LoggedOutView));
        return this;
    }

    public MemberSiteLoggedOutView VerifySignOutText(SoftAssertions softAssertions, TextVerificationSettings signOutTextValues)
    {
        var actual = SignOutDescription.Text;
        softAssertions.ShouldContain(actual, signOutTextValues.SignOutMessage, $"actualText {actual} contains {signOutTextValues.SignOutMessage}");
        return this;
    }

    private static Hyperlink LoginHyperlink => GetWebControl<Hyperlink>(LoginLinkBy);
    private static TextArea SignOutDescription => GetWebControl<TextArea>(By.CssSelector("h2.signout-message"));
}