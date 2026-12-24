namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// button web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public sealed class Button(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase), ICanBeDisabled
{
    /// <summary>
    /// Wrapper method that clicks on the current element
    /// </summary>
    /// <param name="doPageTransitionAction"></param>
    /// <param name="openNewTab"></param>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    /// <returns><see cref="Button"/></returns>
    public Button ClickButton(
        bool doPageTransitionAction = false,
        bool openNewTab = false,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumShort,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.Fast)
    {
        WaitUntilClickAble(timeout, pollInterval);

        if (openNewTab)
        {
            var handles = WebDriver.WindowHandles.ToList();
            var hWndCount = handles.Count;
            var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > hWndCount);

            ControlAction();
            SeleniumBaseInstance.WaitFor(waitFor, timeout, pollInterval);
            WebDriver.SwitchTo().Window(WebDriver.WindowHandles.Except(handles).First());
        } else
        {
            AnalogClick(doPageTransitionAction);
        }

        return this;
        void ControlAction()
        {
            var modifier = Keys.Control;

            ActionsWrapper
                .MoveToElement(WrappedElement)
                .KeyDown(modifier)
                .Click(WrappedElement)
                .KeyUp(modifier)
                .Build()
                .Perform();
        }
    }

    /// <summary>
    /// A boolean attribute that when present, specifies that an element is currently not displayed
    /// </summary>
    public bool Disabled { get; set; }
}