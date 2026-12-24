namespace Upmc.Automation.Selenium.WebControls.Angular.Table;

/// <summary>
/// ng-cell web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class NgCell(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : NgElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// ng-cell mouse over
    /// </summary>
    /// <returns></returns>
    public NgCell MouseOverCell()
    {
        MouseOver();
        return this;
    }

    /// <summary>
    /// ng-cell move to cell
    /// </summary>
    /// <returns></returns>
    public NgCell MoveToCell()
    {
        MoveToElement();
        return this;
    }

    /// <summary>
    /// scroll down in the cell
    /// </summary>
    /// <returns></returns>
    public NgCell ScrollDown()
    {
        ActionsWrapper
            .SendKeys(Keys.ArrowDown)
            .SendKeys(Keys.Enter)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// scroll up in the cell
    /// </summary>
    /// <returns></returns>
    public NgCell ScrollUp()
    {
        ActionsWrapper
            .SendKeys(Keys.ArrowUp)
            .SendKeys(Keys.Enter)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// select the cell
    /// </summary>
    /// <returns></returns>
    public NgCell Select()
    {
        MoveToAndClick();
        return this;
    }
}