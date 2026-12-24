namespace Upmc.Automation.Logins.Web.Tests.TestViews;

internal class WebStartupView(SeleniumBase seleniumBase) : PageObjectsBase(seleniumBase)
{
    public B2CLoginView OpenLoginPage(AppValues appValue = AppValues.LoginUpmcHealthPlan)
    {
        var linkPartial = appValue.Description();
        var waitFor = new Func<IWebDriver, bool>(d => d.Url.HasValue(linkPartial));

        WebDriver.OpenBlankPage();
        SeleniumBaseInstance.NavigateToUri(SeleniumBaseInstance.ApplicationBaseUri, MediumTimeout);
        SeleniumBaseInstance.WaitFor(waitFor, MediumLongTimeout, QuickTimeout);
        return CreatePage<B2CLoginView>();
    }
}