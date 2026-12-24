namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// hyperlink web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class Hyperlink(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// Clicks on the specified Hyperlink. 
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><description>If <paramref name="doPageTransitionAction"/> is true, will wait for the new page transition.</description></item>    
    /// <item><description>If <paramref name="selectNewTab"/> is true, will switch to the newest tab in the collection of window handles</description></item>    
    /// </list>
    /// </remarks>
    /// <param name="doPageTransitionAction"></param>
    /// <param name="selectNewTab"></param>
    /// <returns><see cref="Hyperlink"/></returns>
    public Hyperlink ClickLink(
        bool doPageTransitionAction = false,
        bool selectNewTab = false)
    {
        ScrollIntoView();
        WaitUntilClickAble();

        if (selectNewTab)
        {
            var handles = WebDriver.WindowHandles.ToList();
            var hWndCount = handles.Count;
            var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > hWndCount);

            NativeClick(doPageTransitionAction);
            SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeoutMs, FastTimeoutMs);
            WebDriver.SwitchTo().Window(WebDriver.WindowHandles.Except(handles).First());
            return this;
        }

        NativeClick(doPageTransitionAction);
        return this;
    }

    /// <summary>
    /// Uses AnalogClick action to click on hyperlink
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><description>If <paramref name="doPageTransitionAction"/> is true, will wait for the new page transition.</description></item>    
    /// <item><description>If <paramref name="selectNewTab"/> is true, will switch to the newest tab in the collection of window handles</description></item>    
    /// </list>
    /// </remarks>
    /// <param name="doPageTransitionAction"></param>
    /// <param name="selectNewTab"></param>
    /// <returns><see cref="Hyperlink"/></returns>
    public Hyperlink ClickOnLink(
        bool doPageTransitionAction = false,
        bool selectNewTab = false)
    {
        // if element is outside the 'viewport', ClickOnElement will fail
        ScrollIntoView();
        WaitUntilClickAble();

        if (selectNewTab)
        {
            var handles = WebDriver.WindowHandles.ToList();
            var hWndCount = handles.Count;
            var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > hWndCount);

            ClickOnElement(doPageTransitionAction);
            SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeoutMs, FastTimeoutMs);
            WebDriver.SwitchTo().Window(WebDriver.WindowHandles.Except(handles).First());
            return this;
        }

        ClickOnElement(doPageTransitionAction);
        return this;
    }

    /// <summary>
    /// Simulates Ctrl-click mouse action that opens a linked page in a new tab
    /// and instructs the driver instance to send future commands to the new tab
    /// </summary>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    public void ControlClickOnLinkToOpenInNewTab(
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumShort,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
    {
        var handles = WebDriver.WindowHandles;
        var modifier = Keys.Control;
        var waitFor = new Func<IWebDriver, bool>(_ => WebDriver.WindowHandles.Except(handles).ToList().IsNotEmpty());

        ControlAction();
        SeleniumBaseInstance.WaitFor(waitFor, timeout, pollInterval);
        WebDriver.SwitchTo().Window(WebDriver.WindowHandles.Except(handles).First());
        return;
        void ControlAction() => new Actions(WebDriver)
            .MoveToElement(WrappedElement)
            .KeyDown(modifier)
            .Click(WrappedElement)
            .KeyUp(modifier)
            .Build()
            .Perform();
    }

    /// <summary>
    /// Returns the value of the href attribute which specifies the link's destination
    /// </summary>
    public string Href => DomAttribute("href");

    /// <summary>
    /// Get the visible (i.e. not hidden by CSS) text of the element
    /// </summary>
    public string LinkText => Text;

    /// <summary>
    /// Moves the mouse and hovers over the location of the specified element.
    /// </summary>
    /// <returns><see cref="Hyperlink"/></returns>
    public Hyperlink MouseOverLink()
    {
        new Actions(WebDriver)
            .MoveToElement(WrappedElement)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Simulates Shift-click mouse action that opens a linked page in a new window
    /// and instructs the driver instance to send future commands to the new window 
    /// </summary>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    public void OpenLinkInNewWindow(
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumShort,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
    {
        var handles = WebDriver.WindowHandles;
        var modifier = Keys.Shift;
        var waitFor = new Func<IWebDriver, bool>(_ => WebDriver.WindowHandles.Except(handles).ToList().IsNotEmpty());

        ControlAction();
        SeleniumBaseInstance.WaitFor(waitFor, timeout, pollInterval);
        WebDriver.SwitchTo().Window(WebDriver.WindowHandles.Except(handles).First());
        return;
        void ControlAction() => ActionsWrapper
            .MoveToElement(WrappedElement)
            .KeyDown(modifier)
            .Click(WrappedElement)
            .KeyUp(modifier)
            .Build()
            .Perform();
    }
}