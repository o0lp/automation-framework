namespace Upmc.Automation.Logins.Views;

public class CCBHPortalLoginView : LoginsPageObjectsBase
{
    public CCBHPortalLoginView(SeleniumBase automationBase) : base(automationBase)
    {
        WaitForRequiredElement(UserNameTextBoxBy, nameof(CCBHPortalLoginView));
    }

    public CCBHPortalLoginView EnterUsername(string userName)
    {
        UserNameTextBox.SetTextAreaValue(userName);
        return this;
    }

    public CCBHPortalLoginView EnterPasswordAndLogin(string password)
    {
        PasswordTextBox.SetTextAreaValue(password);
        LoginButton.ClickButton();
        PasswordTextInputBy.WaitUntilStale(SeleniumBaseInstance, LongTimeout);
        return this;
    }

    #region Page Objects

    private Button LoginButton => GetWebControl<Button>(By.XPath("//button[contains(text(),'Log In')]"));
    private TextArea UserNameTextBox => GetWebControl<TextArea>(UserNameTextBoxBy);
    private TextArea PasswordTextBox => GetWebControl<TextArea>(PasswordTextInputBy);

    #endregion
}