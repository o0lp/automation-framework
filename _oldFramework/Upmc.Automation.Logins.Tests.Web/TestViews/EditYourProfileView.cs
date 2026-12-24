using Upmc.Automation.Logins.Web.Tests.TestInterfaces;

namespace Upmc.Automation.Logins.Web.Tests.TestViews;

internal class EditYourProfileView : MemberSiteBaseView
{
    public EditYourProfileView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        PageHeaderBy.WaitForRequiredElement(SeleniumBaseInstance, nameof(EditYourProfileView), ExtendedTimeout);
        LogoImageBy.WaitUntilVisible(SeleniumBaseInstance, PageLoadTimeout, MediumQuickTimeout);
    }

    public TwoStepAuthenticationView LoginMember(IMemberSiteTestUser member)
    {
        EnterUsernameValue(member.UserName);
        EnterPasswordValue(member.Password);
        SubmitLogin();
        return CreatePage<TwoStepAuthenticationView>();
    }

    #region LocatorsElementsAndMethods

    private static By PageHeaderBy => GetHeaderLocator(PageHeaders.EditYourProfile);
    private static Button NextButton => GetWebControl<Button>(By.CssSelector("#continue"));
    private static TextInput UserNameTextBox => GetWebControl<TextInput>(By.CssSelector("#usernameOrEmail"));
    private static TextInput PasswordTextBox => GetWebControl<TextInput>(By.CssSelector("#password"));

    private static void EnterPasswordValue(string value)
    {
        if (value.IsNullOrEmpty())
        {
            throw new WebDriverArgumentException("The password value cannot be null or empty!");
        }

        PasswordTextBox
            .Clear()
            .SendKeys(value);
        SeleniumBaseInstance.WriteEvent(LogEventType.ScreenShot, $"Set password to '{value}'");
    }

    private static void EnterUsernameValue(string value)
    {
        if (value.IsNullOrEmpty())
        {
            throw new WebDriverArgumentException("The username value cannot be null or empty!");
        }

        UserNameTextBox
            .Clear()
            .SendKeys(value);
        SeleniumBaseInstance.WriteEvent(LogEventType.ScreenShot, $"Set username to '{value}'");
    }

    private static void SubmitLogin()
    {
        SeleniumBaseInstance.DoPageTransition(ClickAction, false, LongTimeout, QuickTimeout);
        return;
        static void ClickAction()
        {
            NextButton.Click();
            SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "The login credentials were submitted");
        }
    }

    #endregion
}