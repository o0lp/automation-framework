namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// TextArea web control class
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class TextArea(IWebElement element, SeleniumBase autoBase) : ElementBase(element, autoBase), ICanBeDisabled
{
    /// <summary>
    /// Use the SendKeys method to append an additional string value to the text area
    /// </summary>
    /// <param name="value"></param>
    /// <param name="action"></param>
    /// <returns><see cref="TextArea"/></returns>
    public TextArea AppendTextAreaValue(string value, Action action = null)
    {
        if (ShouldExitWithoutSettingControl(value) || Value.ToLower().Equals(value.ToLower()))
        {
            return this;
        }

        //var noteText = $"{Value} {value}".Trim();
        //ClearTextArea();
        ActionsWrapper
            .SendKeys(Keys.End)
            .SendKeys(Keys.Enter)
            .Build()
            .Perform();
        SendKeys(value);
        action?.Invoke();
        return this;
    }

    /// <summary>Clears the content of this element.</summary>
    /// <remarks>If this element is a text entry element, the <see cref="M:OpenQA.Selenium.IWebElement.Clear" />
    /// method will clear the value. It has no effect on other elements. Text entry elements
    /// are defined as elements with INPUT or TEXTAREA tags.</remarks>
    /// <exception cref="T:OpenQA.Selenium.StaleElementReferenceException">Thrown when the target element is no longer valid in the document DOM.</exception>
    /// <returns><see cref="TextArea"/></returns>
    public TextArea ClearTextAreaValue()
    {
        ClearTextArea();
        return this;
    }

    /// <summary>
    /// Converts the current value to an array of Char then iterate backwards to clear the value
    /// </summary>
    /// <param name="action"></param>
    /// <returns><see cref="TextArea"/></returns>
    public TextArea DeleteTextAreaValue(Action action = null)
    {
        Value.ToCharArray().ForEach(c => SendKeys(Keys.Backspace));
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// A boolean attribute that when present, specifies that an element is currently not displayed
    /// </summary>
    public bool Disabled { get; set; }

    /// <summary>
    /// Specifies a short hint that describes the expected value of an input field (e.g. a sample value or a short description of the expected format).
    /// </summary>
    public string PlaceHolder => DomAttribute("placeholder");

    /// <summary>
    /// Use the SendKeys method to set the value of the TextArea element
    /// </summary>
    /// <param name="value"></param>
    /// <param name="clearText"></param>
    /// <param name="action"></param>
    /// <returns><see cref="TextArea"/></returns>
    public TextArea SetTextAreaValue(
        string value,
        bool clearText = true,
        Action action = null)
    {
        if (Value.Equals(value) || ShouldExitWithoutSettingControl(value))
        {
            return this;
        }

        if (clearText)
        {
            ClearTextArea();
        }

        SendKeys(value);
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Sets the value of the Text Area element using JavaScript
    /// </summary>
    /// <param name="value"></param>
    /// <param name="clearText"></param>
    /// <param name="action"></param>
    /// <returns><see cref="TextArea"/></returns>
    public TextArea SetTextAreaValueByScript(
        string value,
        bool clearText = false,
        Action action = null)
    {
        if (Value.Equals(value) || ShouldExitWithoutSettingControl(value))
        {
            return this;
        }

        if (clearText)
        {
            ClearTextArea();
        }

        SetTextAreaValueAction(value);
        action?.Invoke();
        return this;
    }

    private void ClearTextArea() => SetValueByScript("");

    private void SetTextAreaValueAction(string value)
    {
        SetValueByScript(value);
        WaitForNewValue(value);
    }
}