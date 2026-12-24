namespace Upmc.Automation.Selenium.WebControls.Angular.ListBox;

/// <summary>
/// ng-option web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class NgOption(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : NgElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// mouse over the cell
    /// </summary>
    /// <returns></returns>
    public NgOption MouseOverCell()
    {
        MouseOver();
        return this;
    }

    /// <summary>
    /// move to the cell
    /// </summary>
    /// <returns></returns>
    public NgOption MoveToCell()
    {
        MoveToElement();
        return this;
    }
}