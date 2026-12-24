namespace Upmc.Automation.Selenium.WebControls.Orchid;

/// <summary>
/// orchid select box control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class OrchidSelectBox(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : ElementBase(mappedElement, seleniumBaseInstance)
{
    /// <summary>
    /// click ods select
    /// </summary>
    /// <returns></returns>
    public OrchidSelectBox ClickOdsSelect()
    {
        MappedElement.Click();
        return this;
    }

    /// <summary>
    /// chick ods select option
    /// </summary>
    /// <param name="option"></param>
    /// <returns></returns>
    public OrchidSelectBox ClickOdsSelectOption(string option)
    {
        var options = MappedElement.FindElements(By.TagName("ods-select-option"));

        if (options[0].Text.IsNullOrEmpty())
        {
            MappedElement.Click();
            options = MappedElement.FindElements(By.TagName("ods-select-option"));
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

    /// <summary>
    /// get all ods select options
    /// </summary>
    /// <param name="elements"></param>
    /// <returns></returns>
    public OrchidSelectBox GetAllOdsSelectOptions(out List<string> elements)
    {
        var results = new List<string>();
        var careOptions = MappedElement.FindElements(By.TagName("ods-select-option"));

        careOptions.ForEach(item => results.Add(item.Text));
        elements = results;
        return this;
    }

    /// <summary>
    /// click ods select option by index
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public OrchidSelectBox ClickOdsSelectOptionByIndex(int index)
    {
        var options = MappedElement.FindElements(By.TagName("ods-select-option"));

        if (options[0].Text.IsNullOrEmpty())
        {
            MappedElement.Click();
        }

        options = MappedElement.FindElements(By.TagName("ods-select-option"));
        options[index].ScrollIntoView(WebDriver);
        options[index].Click();
        return this;
    }

    /// <summary>
    /// click ods select random option
    /// </summary>
    /// <returns></returns>
    public OrchidSelectBox ClickOdsSelectRandomOption()
    {
        var options = MappedElement.FindElements(By.TagName("ods-select-option"));
        var random = Randomization.GetRandomInt(0, options.Count);
        options[random].Click();
        return this;
    }

    /// <summary>
    /// deselect all checkboxes
    /// </summary>
    /// <returns></returns>
    public OrchidSelectBox DeselectAllCheckboxes()
    {
        var options = MappedElement.FindElements(By.TagName("ods-select-option"));
        MappedElement.Click();

        options
            .ForEach(item =>
            {
                if (item.GetDomAttribute("aria-selected") != "true")
                {
                    return;
                }

                item.ScrollIntoView(WebDriver);
                item.Click();
            });
        return this;
    }
}