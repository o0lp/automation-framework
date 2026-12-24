namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// list item web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class ListItem(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// Checks that the element is displayed, then a mouse click is performed
    /// at the last known mouse coordinates
    /// </summary>
    public void ClickContextMenu()
    {
        SeleniumBaseInstance.WaitFor(() => Displayed, MediumTimeoutMs, SuperFastTimeoutMs);
        Click();
    }

    /// <summary>
    /// Using the Actions class, the mouse is moved to the specified element, then
    /// a mouse click is performed at the last known mouse coordinates.
    /// </summary>
    /// <param name="action"></param>
    /// <returns><see cref="ListItem"/></returns>
    public ListItem ClickOnListItem(Action action = null)
    {
        ScrollIntoView();
        new Actions(WebDriver)
            .MoveToElement(WrappedElement)
            .Click()
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }
}