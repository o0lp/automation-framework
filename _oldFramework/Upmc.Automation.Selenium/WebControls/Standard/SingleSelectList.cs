using System.Collections.ObjectModel;

//#pragma warning disable SYSLIB1045
namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// single select list web control
/// </summary>
public sealed class SingleSelectList : ElementBase
{
    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="mappedElement"></param>
    /// <param name="seleniumBase"></param>
    public SingleSelectList(IWebElement mappedElement, SeleniumBase seleniumBase) : base(mappedElement, seleniumBase)
    {
        VerifyElementTag();
        VerifyElementIsNotMultiSelect();
    }

    /// <summary>
    /// Returns the count of items in the select list
    /// </summary>
    public int Count => GetListItems().Count;

    /// <summary>
    /// Character to indicate that the first available value should be selected
    /// </summary>
    public const string FirstAvailableIndicator = "‡";

    /// <summary>
    /// For drop down lists, clicks on the select element to expose the dropdown list
    /// </summary>
    /// <returns><see cref="SingleSelectList"/></returns>
    public SingleSelectList ExposeListItems()
    {
        Click();
        return this;
    }

    /// <summary>
    /// Gets a <see cref="ReadOnlyCollection{T}"/> of string representing the text of the
    /// options in the select list. **<see cref="GetValues"/> method if a list of values
    /// are needed
    /// </summary>
    /// <returns><see cref="ReadOnlyCollection{T}"/> of string</returns>
    public ReadOnlyCollection<string> GetListItems() => OptionsText;

    /// <summary>
    /// Returns a <see cref="IEnumerable{T}"/> collection of <see cref="IWebElement"/> representing
    /// the list of options for the select element.
    /// </summary>
    /// <remarks>The <see cref="GetAvailableOptions"/> method is preferred for interacting with <see cref="SingleSelectList"/> elements</remarks>
    /// <returns><see cref="IEnumerable{T}"/> collection of <see cref="IWebElement"/></returns>
    public IEnumerable<IWebElement> GetOptions() => [.. Options];

    /// <summary>
    /// Gets A list of options and returns them as an <see cref="IEnumerable{T}"/> collection of <see cref="SelectOption"/>.
    /// </summary>
    /// <returns><see cref="IEnumerable{T}"/> collection of <see cref="SelectOption"/></returns>
    public IEnumerable<SelectOption> GetSelectOptions() => SelectOptionsList;

    /// <summary>
    /// Gets A list of options and returns them as an <see cref="IList{T}"/> collection of <see cref="ElementBase"/>.
    /// </summary>
    public IList<ElementBase> GetAvailableOptions => [.. SelectElement.Options.Select(opt => new ElementBase(opt, SeleniumBaseInstance))];

    /// <summary>
    /// Gets a <see cref="ReadOnlyCollection{T}"/> of string representing the
    /// list of values in the select list
    /// </summary>
    /// <returns><see cref="ReadOnlyCollection{T}"/> of string</returns>
    public ReadOnlyCollection<string> GetValues() => InnerText.Split(["\r\n"], StringSplitOptions.RemoveEmptyEntries)
            .Where(z => !z.Contains("...") && !z.IsNullOrEmpty())
            .Select(x => x.Trim())
            .ToReadOnlyCollection();

    /// <summary>
    /// Gets an <see cref="IWebElement"/> representing the selected item within the select element.
    /// </summary>
    /// <remarks>
    /// If more than one item is selected this will return the first item.
    /// </remarks>
    public IWebElement GetSelected => SelectedElement;

    /// <summary>
    /// Gets an <see cref="SelectOption"/> representing the value and text of the selected item.
    /// </summary>
    /// <returns><see cref="SelectOption"/></returns>
    public SelectOption GetSelectedOption()
    {
        var selected = SelectElement.SelectedOption;
        var text = selected.Text;
        var value = selected.GetDomAttribute("value");

        return new SelectOption
        {
            Text = text,
            Value = value
        };
    }

    /// <summary>
    /// Gets a <see cref="ReadOnlyCollection{T}"/> of string representing the
    /// visible text of the available options in the select element
    /// </summary>
    /// <returns><see cref="ReadOnlyCollection{T}"/> of string</returns>
    public ReadOnlyCollection<string> OptionsTextValues => OptionsValues;

    /// <summary>
    /// Select option based on the text displayed in the list of options
    /// </summary>
    /// <param name="value"></param>
    /// <returns><see cref="SingleSelectList"/></returns>
    /// <exception cref="InvalidSelectorException"></exception>
    public SingleSelectList Select(string value)
    {
        if (ShouldExitWithoutSettingControl(value) || value.Equals(Value))
        {
            return this;
        }

        const StringComparison comparer = StringComparison.InvariantCultureIgnoreCase;
        var toSelect = GetFirstValueIfRequired(value);

        if (SelectOptionsList.FirstOrDefault(opt => opt.Text.Equals(toSelect, comparer) || opt.Value.Equals(toSelect, comparer)) is null)
        {
            throw new InvalidSelectorException($"{toSelect} is not a valid selection. Valid selections: {string.Join(", ", OptionsText)}");
        }

        SelectElement.SelectByText(toSelect);
        return this;
    }

    /// <summary>
    /// Select the option by the index, as determined by the "index" attribute of the element.
    /// </summary>
    /// <param name="index"></param>
    /// <returns><see cref="SingleSelectList"/></returns>
    /// <exception cref="T:OpenQA.Selenium.NoSuchElementException">Thrown when no element exists with the specified index attribute.</exception>
    public SingleSelectList SelectByIndex(int index)
    {
        SelectElement.SelectByIndex(index);
        return this;
    }

    /// <summary>
    /// Selects the applicable option based on the text displayed.
    /// </summary>
    /// <remarks>When given "Bar" this method would select an option like:
    /// <para>
    /// &lt;option value="foo"&gt;Bar&lt;/option&gt;
    /// </para>
    /// </remarks>
    /// <param name="value"></param>
    /// <param name="retry"></param>
    /// <returns><see cref="SingleSelectList"/></returns>
    /// <exception cref="T:OpenQA.Selenium.NoSuchElementException">Thrown if there is no element with the given text present.</exception>
    public SingleSelectList SelectByText(string value, bool retry = true)
    {
        if (SelectedOptionText.Equals(value))
        {
            return this;
        }

        if (!retry)
        {
            SelectElement.SelectByText(value!);
            return this;
        }

        Retry(() =>
        {
            SelectElement.SelectByText(value!);
            SeleniumBaseInstance.WaitFor(() => SelectedOptionText.HasValue(value), ShortTimeoutMs);
        });
        return this;
    }

    /// <summary>Select an option by the value.</summary>
    /// <remarks>When given "foo" this method will select an option like:
    /// <para>
    /// &lt;option value="foo"&gt;Bar&lt;/option&gt;
    /// </para>
    /// </remarks>
    /// <param name="value"></param>
    /// <returns><see cref="SingleSelectList"/></returns>
    /// <exception cref="T:OpenQA.Selenium.NoSuchElementException">Thrown when no element with the specified value is found.</exception>
    public SingleSelectList SelectByValue(string value)
    {
        SelectElement.SelectByValue(value);
        return this;
    }

    /// <summary>Gets the text of the selected item within the select element.</summary>
    /// <exception cref="T:OpenQA.Selenium.NoSuchElementException">Thrown if no option is selected.</exception>
    public string SelectedOptionText => SelectedElementText;

    /// <summary>Gets the value of the selected item within the select element.</summary>
    /// <exception cref="T:OpenQA.Selenium.NoSuchElementException">Thrown if no option is selected.</exception>
    public string SelectedOptionValue => SelectedElementValue;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of <see cref="IWebElement"/> representing the list of options for the select element.
    /// <remarks>Preference should be given to the <see cref="SelectOptionsElements"/> framework method</remarks>
    /// </summary>
    public ReadOnlyCollection<IWebElement> SelectElementOptions => Options.ToReadOnlyCollection();

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of <see cref="ElementBase"/> representing the list of options for the select element.
    /// </summary>
    public IEnumerable<ElementBase> SelectOptionsElements => [.. Options.Select(opt => new ElementBase(opt, SeleniumBaseInstance))];

    private string GetFirstValueIfRequired(string value)
    {
        SeleniumBaseInstance.WaitFor(() => GetListItems().Count > 0, LongTimeoutMs);
        return value.Equals(FirstAvailableIndicator) ? GetListItems().First() : value;
    }

    private IEnumerable<IWebElement> Options => SelectElement.Options;

    private ReadOnlyCollection<string> OptionsText => SelectElement
        .Options
        .Where(z => !z.Text.Contains("...") && !z.Text.IsNullOrEmpty())
        .Select(x => x.Text.Trim())
        .ToReadOnlyCollection();

    private ReadOnlyCollection<string> OptionsValues => GetOptions()
        .Where(z => !z.Text.IsNullOrEmpty() && !z.Text.Contains("..."))
        .Select(x => GeneralExtensions.RegExGenerator(@"(?:^\s|\r|\n|▼)", RegexOptions.CultureInvariant).Replace(x.Text, ""))
        .ToReadOnlyCollection();

    private IWebElement SelectedElement => SelectElement.SelectedOption;

    private string SelectedElementText => GeneralExtensions.RegExGenerator(@"(?:^\s|\r|\n|▼)", RegexOptions.CultureInvariant).Replace(SelectedElementValue, "");
    private string SelectedElementValue => SelectedElement?.GetDomProperty("value")?.Trim();

    private IEnumerable<SelectOption> SelectOptionsList => [.. SelectElement
        .Options
        .Where(z => !z.Text.Contains("Select") && !z.Text.IsNullOrEmpty())
        .Select(x => new SelectOption
        {
            Text = x.Text,
            Value = x.GetDomProperty("value")
        })];

    private void VerifyElementIsNotMultiSelect()
    {
        if (SelectElement.IsMultiple)
        {
            throw new UnexpectedTagNameException("The control is configured as multi-selectable but is mapped as single selectable!");
        }
    }

    private void VerifyElementTag()
    {
        if (TagName.ToLower().Equals("select"))
        {
            return;
        }

        throw new UnexpectedTagNameException("Cannot wrap the requested IWebElement. Mapped element must have an 'Select' tag.");
    }
}