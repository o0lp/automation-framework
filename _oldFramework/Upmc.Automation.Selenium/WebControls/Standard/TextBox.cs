namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// text box web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class TextBox(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase), ICanBeDisabled
{
    /// <summary>
    /// Clears the content of this element.
    /// </summary>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox ClearCurrentValue()
    {
        if (IsCleared)
        {
            return this;
        }

        Clear();
        WaitForAnimation(SuperFastTimeoutMs);
        return this;
    }

    /// <summary>
    /// Moves the mouse to the specified element, clicks the mouse at the last
    /// known mouse coordinates, then sends the specified value as a sequence of
    /// keystrokes to the element in the browser.
    /// </summary>
    /// <param name="value"></param>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox ClickAndTypeNewTextBoxValue(string value)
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
            .SendKeys(Keys.Enter)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Uses the Actions class to send a 'Ctrl a' x to sequence to the specified input
    /// to delete the current value.
    /// </summary>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox DeleteAll()
    {
        ActionsWrapper
            .KeyDown(_controlModifier)
            .SendKeys("a" + "x")
            .KeyUp(_controlModifier)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Uses the Actions class SendKeys method to simulate a series of keystrokes
    /// to highlight <param name="n"></param> characters from the right, then sending
    /// the Delete key to remove the required number of characters.
    /// </summary>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox DeleteNCharactersFromTheLeft(int n)
    {
        var keys = string.Concat(Enumerable.Repeat(Keys.Left, n));

        WebDriver.ResetInputState();
        MoveToEnd();
        ActionsWrapper
            .Click(WrappedElement)
            .SendKeys(Keys.End)
            .KeyDown(_shiftModifier)
            .SendKeys(keys)
            .KeyUp(_shiftModifier)
            .SendKeys(Keys.Delete)
            .Perform();
        return this;
    }

    /// <summary>
    /// Uses the SendKeys method to simulate a series of backspace keystrokes
    /// to delete the current value of the input element
    /// </summary>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox DeleteTextBoxValue()
    {
        if (IsCleared)
        {
            return this;
        }

        var value = Value;
        MoveToEnd();
        value.ToCharArray().ForEach(_ => SendKeys(Keys.Backspace));
        return this;
    }

    /// <summary>
    /// Uses the Actions class SendKeys method to simulate a series of keystrokes
    /// to highlight all text from the right to then sending the Delete key to clear
    /// the value of the input element
    /// </summary>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox DeleteTextFromTheLeft()
    {
        // the click in the below action sequence may fall inside
        // the double-click threshold click threshold, so we call
        // the "release actions" end point to avoid this.
        WebDriver.ResetInputState();
        //MoveToEnd();
        ActionsWrapper
            .Click(WrappedElement)
            .SendKeys(Keys.End)
            .KeyDown(_shiftModifier)
            .KeyDown(_controlModifier)
            .SendKeys(Keys.Left)
            .KeyUp(_controlModifier)
            .KeyUp(_shiftModifier)
            .SendKeys(Keys.Delete)
            .Perform();
        return this;
    }

    /// <summary>
    /// A boolean attribute that when present, specifies that an element is currently not displayed
    /// </summary>
    public bool Disabled { get; set; }

    /// <summary>
    /// Uses the Actions class SendKeys method to simulate the sequence of keystrokes
    /// to set the value of the input element
    /// </summary>
    /// <param name="value"></param>
    /// <param name="action"></param>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox EnterValue(string value, Action action = null)
    {
        ActionsWrapper
            .Click(WrappedElement)
            .SendKeys(value)
            .Build()
            .Perform();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Checks whether the value is null or an empty string
    /// </summary>
    /// /// <returns><see cref="bool"/></returns>
    public bool IsCleared => Value.IsNullOrEmpty();

    /// <summary>
    /// Use the Actions class to paste a value from the clip board to the TextBox
    /// </summary>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox PasteValue()
    {
        ActionsWrapper
            .MoveToElement(WrappedElement)
            .Click()
            .KeyDown(_controlModifier)
            .SendKeys("v")
            .KeyUp(_controlModifier)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Sets the value of the TextBox element
    /// </summary>
    /// <param name="value"></param>
    /// <param name="isTypeAhead"></param>
    /// <param name="sendEnterKey"></param>
    /// <param name="action"></param>
    /// <param name="triggerOnBlurEvent"></param>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox SetTextBoxValue(
        string value,
        bool isTypeAhead = false,
        bool triggerOnBlurEvent = true,
        bool sendEnterKey = false,
        Action action = null)
    {
        if (ShouldExitWithoutSettingControl(value) || Value.Equals(value))
        {
            return this;
        }

        if (isTypeAhead)
        {
            SetTypeAheadValue(value);
            return this;
        }

        Retry(() =>
        {
            ClearCurrentValue();
            SetValueAction(value!, triggerOnBlurEvent, sendEnterKey);
            SeleniumBaseInstance.WaitFor(() => Value.Equals(value), QuickTimeoutMs, SuperShortTimeoutMs);
        });
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Sets the value of the TextBox element
    /// </summary>
    /// <param name="value"></param>
    /// <param name="isTypeAhead"></param>
    /// <param name="sendEnterKey"></param>
    /// <param name="action"></param>
    /// <param name="triggerOnBlurEvent"></param>
    /// <returns><see cref="TextBox"/></returns>
    public TextBox SetValue(
        string value,
        bool isTypeAhead = false,
        bool triggerOnBlurEvent = true,
        bool sendEnterKey = false,
        Action action = null)
    {
        switch (true)
        {
            case { } when ShouldExitWithoutSettingControl(value) || Value.Equals(value):
                break;
            case { } when isTypeAhead:
                SetTypeAheadValue(value);
                break;
            default:
                ClearCurrentValue();
                SetValueAction(value!, triggerOnBlurEvent, sendEnterKey, action);
                break;
        }

        return this;
    }

    /// <summary>
    /// Get the visible (i.e. not hidden by CSS) text of this element
    /// </summary>
    public string TextBoxValue => true switch
    {
        { } when !Value.IsNullOrEmpty() => Value,
        _ => Text.Trim()
    };

    private readonly string _controlModifier = Keys.Control;
    private readonly string _shiftModifier = Keys.Shift;

    private void SetTypeAheadValue(string value)
    {
        value.ToCharArray().ForEach(chr => WrappedElement.SendKeys(chr.ToString()));
        WaitForNewValue(value);
        SendKeys(Keys.Enter);

    }
}