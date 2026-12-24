namespace Upmc.Automation.Logins.Views.Salesforce;

public class SalesForceLoginView : LoginsPageObjectsBase
{
    public SalesForceLoginView(SeleniumBase automationBase) : base(automationBase)
    {
        WaitForRequiredElement(PasswordTextInputBy);
    }

    public SalesForceLoginView LoginToSalesForcePortal(string username, string password)
    {
        EnterUserName(username);
        EnterPassword(password);
        SubmitLogin();
        return this;
    }

    #region Page Objects

    private static Button LogInToSandBoxLink => GetWebControl<Button>(By.CssSelector("#Login"));
    private static TextInput UsernameTextInput => GetWebControl<TextInput>(UserNameTextBoxBy);
    private static TextInput PasswordTextInput => GetWebControl<TextInput>(PasswordTextInputBy);

    #endregion
    private void EnterUserName(string username)
    {
        UsernameTextInput.SendKeys(username);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set username to '{username}'");
    }

    private void EnterPassword(string value)
    {
        PasswordTextInput.SendKeys(value);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set Password to '{value}'");
    }

    private void SubmitLogin()
    {
        LogInToSandBoxLink.Click();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Login to sandbox link");
    }
}