namespace Upmc.Automation.Logins.Views;

public class PasswordView : LoginsPageObjectsBase
{
    public PasswordView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(PasswordTextInputBy, nameof(PasswordView), ExtendedTimeout);
    }

    public PasswordView EnterPassword(string password)
    {
        PasswordTextBox.SendKeys(password);
        SubmitButton.ClickButton();
        return this;
    }

    #region Page Objects

    private static Button SubmitButton => GetWebControl<Button>(By.Id("submit"));
    private static TextInput PasswordTextBox => GetWebControl<TextInput>(PasswordTextInputBy);

    #endregion
}