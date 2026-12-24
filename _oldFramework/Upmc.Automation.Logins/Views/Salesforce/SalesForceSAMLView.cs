global using Upmc.Automation.Selenium.Extensions;

namespace Upmc.Automation.Logins.Views.Salesforce;

public class SalesForceSamlView : LoginsPageObjectsBase
{
    public SalesForceSamlView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(ContinueButtonBy);
    }

    public SalesForceSamlView ClickContinueButton()
    {
        ContinueButton.ClickButton();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Clicked Continue Button");
        return this;
    }

    #region Page Objects

    private static Button ContinueButton => GetWebControl<Button>(ContinueButtonBy);

    #endregion
}