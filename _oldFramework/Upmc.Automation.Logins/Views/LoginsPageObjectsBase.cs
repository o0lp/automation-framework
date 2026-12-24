#nullable enable
namespace Upmc.Automation.Logins.Views;

public class LoginsPageObjectsBase : PageObjectsBase
{
    protected LoginsPageObjectsBase(SeleniumBase seleniumBase) : base(seleniumBase) { }

    protected static void WaitForRequiredElement(
        By by,
        string? view = null,
        ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
        ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
    {
        by.WaitUntilVisible(SeleniumBaseInstance, timeout, pollingInterval);
        by.WaitUntilEnabled(SeleniumBaseInstance, timeout, pollingInterval);

        if (view is not null)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Information, $"The {view} has finished loading!");
        }
    }

    #region Page Objects

    public static By ContinueButtonBy => By.XPath("//*[@value='Continue']");
    public static By HomeTabBy => By.XPath("//one-app-launcher-header/button");
    public static By LeadTypeDropdownBy => By.CssSelector("#p3");
    public static By PasswordTextInputBy => By.CssSelector("#password");
    public static By Question0TextBoxBy => By.CssSelector("#cqChallengeQuestion0_txtChallengeQuestionAnswer");
    public static By RelatedLeadsTableBy => By.CssSelector("#Lead_body");
    public static By SearchInputBy => By.CssSelector("#phSearchInput");
    public static By SiteCoreUserNameTextBoxBy => By.CssSelector("#Username");
    public static By TopShopButtonBy => By.XPath("//*[@id='topButtonRow']/input[@title='Shop']");
    public static By TwoStepAuthenticationHeaderBy => By.XPath("//h1[contains(text(), 'Two-step authentication')]");
    public static By UserName1TextBoxBy => By.CssSelector("#userid1");
    public static By UserNameTextBoxBy => By.CssSelector("#username");

    #endregion
}

