namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// radio button web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public sealed class RadioButton(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// Selects the Radio button element. Radio buttons are normally presented in radio
    /// groups (a collection of radio buttons describing a set of related options).
    /// Only one radio button in a group can be selected at the same time. Selecting
    /// any radio button in that group automatically deselects any other selected radio
    /// button in the same group.
    /// </summary>
    /// <remarks>
    /// 
    /// </remarks>
    /// <param name="action"></param>
    /// <returns><see cref="RadioButton"/></returns>
    public RadioButton Select(Action action = null)
    {
        SelectRadioButton();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Wrapper for WaitUntilClickAble method
    /// </summary>
    /// <param name="maxTimeoutMs"></param>
    /// <param name="pollIntervalMs"></param>
    /// <returns><see cref="RadioButton"/></returns>
    public RadioButton WaitUntilRadioButtonIsClickAble(
        ApplicationTimeouts maxTimeoutMs = ApplicationTimeouts.Medium,
        ApplicationTimeouts pollIntervalMs = ApplicationTimeouts.Quick)
    {
        WaitUntilClickAble(maxTimeoutMs, pollIntervalMs);
        return this;
    }

    private void SelectRadioButton()
    {
        if (Selected)
        {
            return;
        }

        JScriptClick().WaitForAnimation(SuperFastTimeoutMs);
    }
}