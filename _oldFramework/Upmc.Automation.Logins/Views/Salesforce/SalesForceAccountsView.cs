namespace Upmc.Automation.Logins.Views.Salesforce;

public class SalesForceAccountsView : LoginsPageObjectsBase
{
    public SalesForceAccountsView(SeleniumBase automationBase) : base(automationBase)
    {
        WaitForRequiredElement(TopShopButtonBy);
    }

    public SalesForceAccountsView ClickTopButtonShop()
    {
        TopShopButton.ClickButton();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Top Shop Button");
        return this;
    }

    public SalesForceAccountsView ClickContinueButton()
    {
        ContinueButton.ClickButton();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Continue Button");
        return this;
    }

    #region Page Objects

    private static Button TopShopButton => GetWebControl<Button>(TopShopButtonBy);
    private static Button ContinueButton => GetWebControl<Button>(By.XPath("//*[@value='Continue']"));

    #endregion
}