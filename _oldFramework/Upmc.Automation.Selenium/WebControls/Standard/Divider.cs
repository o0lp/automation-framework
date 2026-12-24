namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// divider web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class Divider(IWebElement element, SeleniumBase autoBase) : ElementBase(element, autoBase), ICanBeDisabled, ICanHideWhenEmpty
{
    /// <summary>
    /// Wrapper method that clicks on the current element
    /// </summary>
    /// <param name="doPageTransitionAction"></param>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    /// <returns><see cref="Button"/></returns>
    public Divider ClickDivider(
        bool doPageTransitionAction = false,
        ApplicationTimeouts timeout = ApplicationTimeouts.SuperShort,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.UltraFast)
    {
        WaitUntilClickAble(timeout, pollInterval);

        if (doPageTransitionAction)
        {
            SeleniumBaseInstance.DoPageTransition(ClickActions);
        } else
        {
            ClickActions();
        }

        return this;
        void ClickActions() => ActionClick(timeout: timeout, pollInterval: pollInterval);
    }

    /// <summary>
    /// A boolean attribute that when present, specifies that an element is currently not displayed
    /// </summary>
    public bool Disabled { get; set; }

    /// <summary>
    /// A boolean attribute that when present, specifies that an element is not yet, or
    /// is no longer, relevant.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Browsers should not display elements that have the hidden attribute</item>
    /// <item> The hidden attribute can also be used to keep a user from seeing an element
    /// until some other condition has been met (like selecting a checkbox, etc.) after
    /// which, a JavaScript could be used to remove the attribute, making the element visible.</item>
    /// </list>
    /// </remarks>
    public bool Hidden { get; set; }
}