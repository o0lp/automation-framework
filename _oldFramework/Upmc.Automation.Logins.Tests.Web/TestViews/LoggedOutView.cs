namespace Upmc.Automation.Logins.Web.Tests.TestViews;

internal class LoggedOutView : MemberSiteBaseView
{
    public LoggedOutView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        ClassName = $"{GetType().Name}: ";
        WaitForRequiredElement(LoginLinkBy, nameof(LoggedOutView));
    }

    public B2CLoginView ClickLogInAgainLink(AppValues appValue = AppValues.LoginUpmcHealthPlan)
    {
        var description = appValue.Description();
        var startsWith = $"https://{description}";
        var waitFor = new Func<IWebDriver, bool>(d => d.Url.StartsWith(startsWith, StringComparison.OrdinalIgnoreCase));

        LoginAgainLinkBy.WaitUntilExists(SeleniumBaseInstance);
        LoginAgainLink!.ClickOnLink(true);
        SeleniumBaseInstance.WaitFor(waitFor, MediumLongTimeout, QuickTimeout);
        return CreatePage<B2CLoginView>();
    }

    private static By LoginAgainLinkBy => By.CssSelector("p.myhub-login > a");
    private static Hyperlink LoginAgainLink => GetWebControls<Hyperlink>(LoginAgainLinkBy).FirstOrDefault(l => l.LinkText.StartsWith("Login"));
}