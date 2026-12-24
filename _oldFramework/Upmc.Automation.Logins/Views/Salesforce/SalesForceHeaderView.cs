namespace Upmc.Automation.Logins.Views.Salesforce;

public class SalesForceHeaderView : LoginsPageObjectsBase
{
    public SalesForceHeaderView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(SearchInputBy);
    }

    public SalesForceHeaderView InputSearchStringAndSubmit(string searchText)
    {
        //TODO: A popup with reminders appears. Find way to write listener
        if (WebDriver.WindowHandles.Count > 1)
        {
            WebDriver.SwitchToFirstWindow();
        }

        SearchInput.SendKeys(searchText);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Set search text to '{searchText}'");
        SearchButton.ClickButton();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Search Button");
        return this;
    }

    #region Page Objects

    private static Button SearchButton => GetWebControl<Button>(By.Id("phSearchButton"));
    private static TextBox SearchInput => GetWebControl<TextBox>(SearchInputBy);

    #endregion

}