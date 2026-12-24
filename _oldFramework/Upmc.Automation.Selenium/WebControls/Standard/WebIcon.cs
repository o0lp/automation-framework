namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// web icon control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class WebIcon(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// click web icon
    /// </summary>
    /// <param name="doPageTransitionAction"></param>
    /// <param name="openNewTab"></param>
    /// <returns></returns>
    public WebIcon ClickWebIcon(bool doPageTransitionAction = false, bool openNewTab = false)
    {
        AnalogClick(doPageTransitionAction);
        if (openNewTab)
        {
            WebDriver.SwitchToNewWindow();
        }

        return this;
    }
}