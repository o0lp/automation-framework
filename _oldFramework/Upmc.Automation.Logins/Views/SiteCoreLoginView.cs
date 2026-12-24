namespace Upmc.Automation.Logins.Views;

public class SiteCoreLoginView : LoginsPageObjectsBase
{
    public SiteCoreLoginView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(SiteCoreUserNameTextBoxBy, nameof(SiteCoreLoginView), ExtendedTimeout);
    }

    public SiteCoreLoginView LoginToSiteCore(string username, string password)
    {
        UserNameTextBox.SendKeys(username);
        SeleniumBaseInstance.WriteEvent(LogEventType.ScreenShot, $"The username field value was set to '{username}'");

        PasswordTextBox.SendKeys(password);
        SeleniumBaseInstance.WriteEvent(LogEventType.ScreenShot, "The password field value was set.");

        SubmitButton.Click();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "The credentials have been submitted for login", false);
        return this;
    }

    #region Page Objects

    private TextInput UserNameTextBox => GetWebControl<TextInput>(SiteCoreUserNameTextBoxBy);
    private TextInput PasswordTextBox => GetWebControl<TextInput>(By.Id("Password"));
    private Button SubmitButton => GetWebControl<Button>(By.Name("button"));

    #endregion
}