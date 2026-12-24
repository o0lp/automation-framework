namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// svg icon web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class SvgIcon(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// Click on an svg element
    /// </summary>
    /// <returns><see cref="SvgIcon"/></returns>
    public SvgIcon ClickSvgIcon()
    {
        ActionsWrapper
            .MoveToElement(WrappedElement)
            .Click(WrappedElement)
            .Build()
            .Perform();
        return this;
    }
}