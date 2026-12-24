namespace Upmc.Automation.Selenium.WebControls.Orchid;

/// <summary>
/// orchid text input control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class OrchidTextInput(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : ElementBase(mappedElement, seleniumBaseInstance)
{
    /// <summary>
    /// clicks the text input
    /// </summary>
    /// <returns></returns>
    public OrchidTextInput Click()
    {
        MappedElement.Click();
        return this;
    }

    /// <summary>
    /// sets the textbox value
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public OrchidTextInput SetTextboxValue(string value)
    {
        MappedElement.SendKeys(value);
        return this;
    }
}
