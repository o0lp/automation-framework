namespace Upmc.Automation.Logins.Views;

public class EntrustLoginView : LoginsPageObjectsBase
{
    public EntrustLoginView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(UserName1TextBoxBy, nameof(EntrustLoginView), ExtendedTimeout);
    }

    public EntrustLoginView Login(string userName)
    {
        UserNameTextBox.SetTextAreaValue(userName);
        LoginButton.ClickButton();
        return this;
    }

    #region Elements

    private Button LoginButton => GetWebControl<Button>(By.Id("submit"));
    private TextArea UserNameTextBox => GetWebControl<TextArea>(UserName1TextBoxBy);

    #endregion

}