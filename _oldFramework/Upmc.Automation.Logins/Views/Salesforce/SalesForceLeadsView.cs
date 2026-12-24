namespace Upmc.Automation.Logins.Views.Salesforce;

public class SalesForceLeadsView : LoginsPageObjectsBase
{
    public SalesForceLeadsView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(LeadTypeDropdownBy);
    }

    public SalesForceLeadsView EnterLastName()
    {
        var randomNumber = Randomization.GetRandomInt(1, 100000);
        var lastName = $"test{randomNumber}";

        LastNameEditBox.SendKeys(lastName);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set last name to '{lastName}'");
        return this;
    }

    public SalesForceLeadsView EnterFirstName()
    {
        var randomNumber = Randomization.GetRandomInt(1, 100000);
        var userName = $"user{randomNumber}";

        FirstNameEditBox.SendKeys(userName);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set First name to '{userName}'");
        return this;
    }

    public SalesForceLeadsView ClickContinueButton()
    {
        ContinueButton.ClickButton();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Continue Button");
        return this;
    }

    public SalesForceLeadsView EnterGender(string gender)
    {
        GenderEditBox.SendKeys(gender);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set Gender to '{gender}'");
        return this;
    }

    public SalesForceLeadsView ClickSaveButton()
    {
        SaveButton.ClickButton();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Save Button");
        return this;
    }

    public SalesForceLeadsView ClickDetailsTab()
    {
        DetailsTab.ClickLink();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Details link");
        return this;
    }

    public SalesForceLeadsView ClickShopButton()
    {
        ShopButton.ClickButton();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Shop Button");
        WebDriver.SwitchToWindowContainingUrl("content_aboutyou_step1_Screen3B.aspx");
        return this;
    }

    public SalesForceLeadsView EnterDateOfBirth()
    {
        var date = DateTimeOffset.Now.ToString("MM/dd/yyyy");

        DateOfBirthEditBox.SendKeys(date);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set Birth date to '{date}'");
        return this;
    }

    #region Page Objects

    private Button SaveButton => GetWebControl<Button>(By.Name("save"));
    private Button ShopButton => GetWebControl<Button>(By.Name("saml_shop"));
    private Button ContinueButton => GetWebControl<Button>(By.ClassName("btn"));
    private Hyperlink DetailsTab => GetWebControl<Hyperlink>(By.XPath("//*[contains(text(),'Details')]"));
    private TextBox LastNameEditBox => GetWebControl<TextBox>(By.Id("name_lastlea2"));
    private TextBox GenderEditBox => GetWebControl<TextBox>(By.Id("00N0W000009Fpfk"));
    private TextBox DateOfBirthEditBox => GetWebControl<TextBox>(By.Id("00Nd00000051hyH"));
    private TextInput FirstNameEditBox => GetWebControl<TextInput>(By.Id("name_firstlea2"));

    #endregion
}