namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// text input control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class TextInput(IWebElement element, SeleniumBase autoBase) : TextBox(element, autoBase)
{
    /// <summary>
    /// Clears the current value then moves the mouse and clicks the mouse on
    /// the specified element, then sends the specified value as a sequence of
    /// keystrokes to the element in the browser.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="action"></param>
    /// <returns><see cref="TextInput"/></returns>
    public TextInput ClickAndEnterNewValue(string value, Action action = null)
    {
        if (ShouldExitWithoutSettingControl(value) || Value.Equals(value))
        {
            return this;
        }

        ClearCurrentValue();
        new Actions(WebDriver)
            .MoveToElement(WrappedElement)
            .Click()
            .SendKeys(value!)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Uses Javascript to enters the value of an element by script
    /// </summary>
    /// <param name="value"></param>
    /// <param name="triggerOnBlurEvent"></param>
    /// <param name="action"></param>
    /// <returns><see cref="TextInput"/></returns>
    public TextInput EnterValueByScript(
        string value,
        bool triggerOnBlurEvent = true,
        Action action = null)
    {
        SetValueByScript(value, triggerOnBlurEvent);
        SendKeys(Keys.Tab);
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Get the visible (i.e. not hidden by CSS) text of this element
    /// </summary>
    public string TextInputValue => TextBoxValue;
}