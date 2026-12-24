using Upmc.Automation.Logins.Web.Tests.TestInterfaces;

namespace Upmc.Automation.Logins.Web.Tests.TestViews;

internal class UsernameFoundView : MemberSiteBaseView
{
    public UsernameFoundView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(PasswordTextInputBy, nameof(UsernameFoundView), ApplicationTimeouts.Extended);
        LogoImageBy.WaitUntilVisible(SeleniumBaseInstance, MediumTimeout, FastTimeout);
    }

    public T LoginUser<T>(IMemberSiteTestUser member)
    {
        EnterPassword(member.Password);
        SubmitPassword();
        return CreatePage<T>();
    }

    private static By CurrentViewContinueButtonBy => By.CssSelector("#continue");
    private Button CurrentViewContinueButton => GetWebControlWhenVisible<Button>(CurrentViewContinueButtonBy);
    private TextInput PasswordTextBox => GetWebControlWhenVisible<TextInput>(PasswordTextInputBy);

    private void EnterPassword(string value)
    {
        PasswordTextBox.SendKeys(value);
    }

    private void SubmitPassword()
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Submitting the password for the user under test");
        SeleniumBaseInstance.DoPageTransition(ClickAction, false, LongTimeout, QuickTimeout);
        return;
        void ClickAction()
        {
            CurrentViewContinueButton.Click();
            CurrentViewContinueButtonBy.WaitUntilNoLongerExists(SeleniumBaseInstance);
        }
    }
}