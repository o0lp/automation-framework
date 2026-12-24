namespace Upmc.Automation.Selenium.WebControls.Orchid;

/// <summary>
/// orchid radio button control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class OrchidRadioButton(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : ElementBase(mappedElement, seleniumBaseInstance)
{
    /// <summary>
    /// click radio button
    /// </summary>
    /// <returns></returns>
    public OrchidRadioButton ClickRadioButton()
    {
        MappedElement.Click();
        return this;
    }

    /// <summary>
    /// disabled state of radio button
    /// </summary>
    /// <returns></returns>
    public bool Disabled()
    {
        return MappedElement.GetDomAttribute("disabled") != null;
    }
}