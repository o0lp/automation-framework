using Upmc.Automation.Logins.Web.Tests.TestInterfaces;

namespace Upmc.Automation.Logins.Web.Tests.TestViews;

// ReSharper disable MemberCanBeMadeStatic.Local
internal class AccountLookupView : MemberSiteBaseView
{
    public AccountLookupView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        PageHeaderBy.WaitForRequiredElement(SeleniumBaseInstance, nameof(AccountLookupView), LongTimeout, MediumQuickTimeout);
        LogoImageBy.WaitUntilVisible(SeleniumBaseInstance, MediumTimeout, FastTimeout);
    }

    public T LookupAccountByMemberId<T>(IMemberSiteTestUser member)
    {
        EnterMemberId(member.MemberId);
        SubmitLookup();
        return CreatePage<T>();
    }

    public TwoStepAuthenticationView LookupAccountByUsername(IMemberSiteTestUser member)
    {
        EnterUsername(member.UserName);
        SubmitLookup();
        return CreatePage<TwoStepAuthenticationView>();
    }

    #region LocatorsAndElements

    private static By NextButtonBy => By.CssSelector("div > #continue");
    private static By PageHeaderBy => GetHeaderLocator(PageHeaders.AccountLookup);
    private Button NextButton => GetWebControl<Button>(NextButtonBy);
    private TextInput MemberIdTextBox => GetWebControl<TextInput>(By.CssSelector("#memberIdInput"));
    private TextInput UserNameTextBox => GetWebControl<TextInput>(By.CssSelector("#usernameOrEmail"));

    #endregion

    #region PrivateMethods

    private void EnterMemberId(string value)
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Entering the member ID {value}");
        MemberIdTextBox.SendKeys(value);
    }

    private void EnterUsername(string value)
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Entering the Username ID {value}");
        UserNameTextBox.SendKeys(value);
    }

    private void SubmitLookup()
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Submitting user for account lookup");
        SeleniumBaseInstance.DoPageTransition(ClickAction, false, LongTimeout, QuickTimeout);
        return;
        void ClickAction()
        {
            NextButton.Click();
            NextButtonBy.WaitUntilNoLongerExists(SeleniumBaseInstance);
        }
    }

    #endregion
}