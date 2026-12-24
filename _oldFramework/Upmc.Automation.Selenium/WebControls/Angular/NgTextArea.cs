namespace Upmc.Automation.Selenium.WebControls.Angular;

/// <summary>
/// ng text area control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class NgTextArea(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : TextArea(mappedElement, seleniumBaseInstance)
{
    /// <summary>
    /// clears the ng text area value
    /// </summary>
    /// <param name="action"></param>
    /// <returns></returns>
    public NgTextArea ClearNgTextAreaValue(Action action = null)
    {
        MappedElement.Clear();
        WaitForAnimation(FastTimeoutMs);
        action?.Invoke();
        return this;
    }

    private bool IsNgTextAreaCleared => DomAttribute("ng-reflect-model").IsNullOrEmpty();
}