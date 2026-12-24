namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// password input web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class PasswordInput(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : TextBox(mappedElement, seleniumBase)
{
    /// <summary>
    /// enter new password value
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public PasswordInput EnterNewPasswordValue(string value)
    {
        SetTextBoxValue(value);
        return this;
    }
}