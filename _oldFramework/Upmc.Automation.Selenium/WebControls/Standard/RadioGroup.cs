using System.Collections.ObjectModel;

namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// radio group web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class RadioGroup(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// Selects a child radio button based on text of the associated label. If the intent is to locate the
    /// input element using an adjacent<see>label
    ///     <cref>https://www.w3schools.com/tags/tag_label.asp</cref>
    /// </see>/>
    /// attribute, then an <see href="https://www.w3schools.com/xml/xpath_syntax.asp">XPath</see>/> locator must be used.
    /// If the label has the for attribute, the preceding-sibling axes ( preceding-sibling::input ) will be required,
    /// otherwise the following-sibling axes may be required.
    /// </summary>
    /// <remarks>
    /// Example locators:
    /// <list type="bullet">
    /// <item><description>By.XPath($"//label[contains(.,'{label}')]/../input")</description></item> 
    /// <item><description>By.XPath($"//label[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{value.ToLower()}')]/preceding-sibling::input")</description></item> 
    /// </list>
    /// </remarks>
    /// <param name="by"></param>
    /// <param name="labelValue"></param>
    /// <param name="action"></param>
    public void Select(
        By by,
        string labelValue,
        Action action = null)
    {
        if (!by.DoesElementExist(SeleniumBaseInstance))
        {
            var err = $"Unable to locate any visible elements from the label \"{labelValue}\" using the \"{by.Criteria}\" locator!";
            throw new NoSuchElementException(err);
        }

        GetChildWebControl<RadioButton>(by).Select();
        action?.Invoke();
    }

    /// <summary>
    /// Get a <see cref="ReadOnlyCollection{T}"/>collection of string values for the elements of the radio group
    /// identified by the specified <param name="by">locator</param> mechanism
    /// </summary>
    /// <remarks>
    /// Suggested locator By.CssSelector("label[for]")
    /// </remarks>
    /// <returns><see cref="ReadOnlyCollection{T}"/>collection of string</returns>
    /// <exception cref="NoSuchElementException"></exception>
    public ReadOnlyCollection<string> Values(By by)
    {
        by ??= By.CssSelector("label[for]");
        var elements = GetWebControls<ElementBase>(by, this).ToList();

        if (elements.IsEmpty())
        {
            throw new NoSuchElementException($"No elements were found matching the locator \"{by.Criteria}\"!");
        }

        return new ReadOnlyCollection<string>([.. elements.Select(e => e.Text)]);
    }
}
