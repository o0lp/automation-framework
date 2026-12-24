using Upmc.Automation.Domain.Helpers;
using ListItem = Upmc.Automation.Selenium.WebControls.Standard.ListItem;

// ReSharper disable MemberCanBeMadeStatic.Local
namespace Upmc.Automation.Logins.Views.Salesforce;

public class SalesForceHomeView : LoginsPageObjectsBase
{
    public SalesForceHomeView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(HomeTabBy, "", LongTimeout);
    }

    public SalesForceHomeView NavigateToAccountsTab()
    {
        AccountsTab.ClickLink();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Clicked on the Accounts tab");
        return this;
    }

    public SalesForceHomeView NavigateToLeadsTab()
    {
        LeadsTab.ClickLink();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Clicked on the Leads Tab");
        return this;
    }

    public SalesForceHomeView SelectAccount()
    {
        SelectAccountLink.ClickLink();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Clicked Select account link");
        return this;
    }

    public SalesForceHomeView ClickShopButton()
    {
        ShopLink.ClickLink();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Shop link");
        return this;
    }

    public SalesForceHomeView ClickCreateNewLink()
    {
        CreateNewLink.ClickLink();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Create new link");
        return this;
    }

    public SalesForceHomeView ClickCreateLeadLink()
    {
        CreateNewLeadLink.ClickLink();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Crete New Lead");
        return this;
    }

    public SalesForceHomeView ClickContinueButton()
    {
        ContinueButton.ClickButton();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked Continue Button");
        return this;
    }

    public SalesForceHomeView ClickHomeTab()
    {
        HomeTabBy.WaitUntilEnabled(SeleniumBaseInstance);
        HomeTab.Click();
        return this;
    }

    public SalesForceHomeView ClickEmployerPlaceLink()
    {
        var env = SeleniumBaseInstance.TestEnvironment;
        var locator = env switch
        {
            RunTimeEnvironment.Development => env.Description().ToUpper(),
            _ => env.ToString().ToUpper()
        };
        var elementBy = By.XPath($"//*[text()='UPMC Employer Place {locator}']");

        elementBy.WaitUntilEnabled(SeleniumBaseInstance);
        GetWebControl<ElementBase>(elementBy).Click();
        WebDriver.SwitchToNewWindow();
        return this;
    }

    #region Page Objects

    private Button ContinueButton => GetWebControl<Button>(By.ClassName("btn"));
    private Hyperlink AccountsTab => GetWebControl<Hyperlink>(By.LinkText("Accounts"));
    private Hyperlink LeadsTab => GetWebControl<Hyperlink>(By.LinkText("Leads"));
    private Hyperlink SelectAccountLink => GetWebControl<Hyperlink>(By.XPath("//*[@id='bodyCell']/div[3]/div[1]/div/div[2]/table/tbody/tr[2]/th/a"));
    private Hyperlink CreateNewLink => GetWebControl<Hyperlink>(By.Id("createNewLabel"));
    private Hyperlink CreateNewLeadLink => GetWebControl<Hyperlink>(By.LinkText("Lead"));
    private Hyperlink ShopLink => GetWebControl<Hyperlink>(By.Name("saml_shop"));
    private ListItem HomeTab => GetWebControl<ListItem>(HomeTabBy);

    #endregion
}