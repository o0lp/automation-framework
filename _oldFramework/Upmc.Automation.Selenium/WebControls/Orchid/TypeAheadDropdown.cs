namespace Upmc.Automation.Selenium.WebControls.Orchid;

/// <summary>
/// type ahead dropdown web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class TypeAheadDropdown(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : ElementBase(mappedElement, seleniumBaseInstance)
{
    /// <summary>
    /// clicks the type ahead dropdown
    /// </summary>
    /// <returns></returns>
    public TypeAheadDropdown Click()
    {
        MappedElement.Click();
        return this;
    }

    /// <summary>
    /// clicks an option in the ods select dropdown
    /// </summary>
    /// <param name="option"></param>
    /// <returns></returns>
    public TypeAheadDropdown ClickOdsSelectOption(string option)
    {
        var options = MappedElement.FindElements(By.TagName("li"));

        if (options[0].Text.IsNullOrEmpty())
        {
            MappedElement.Click();
            options = MappedElement.FindElements(By.TagName("li"));
        }

        foreach (var item in options)
        {
            if (item.Text != option)
            {
                continue;
            }

            item.Click();
            break;
        }
        return this;
    }
}