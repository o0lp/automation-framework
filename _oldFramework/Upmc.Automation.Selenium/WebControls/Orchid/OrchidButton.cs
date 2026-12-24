namespace Upmc.Automation.Selenium.WebControls.Orchid;

/// <summary>
/// orchid button control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class OrchidButton(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : ElementBase(mappedElement, seleniumBaseInstance)
{
    /// <summary>
    /// clicks the button
    /// </summary>
    /// <returns></returns>
    public OrchidButton ClickButton()
    {
        MappedElement.Click();
        return this;
    }

    /// <summary>
    /// disabled
    /// </summary>
    /// <returns></returns>
    public bool Disabled()
    {
        return MappedElement.GetDomAttribute("disabled") != null;
    }
}