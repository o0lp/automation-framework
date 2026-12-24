using System.Collections;
using System.Collections.ObjectModel;

namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// multi-select web control class
/// </summary>
public sealed class MultiSelect : WebControlBase
{
    /// <summary>
    /// Constructor for sealed class through which the user controls Multiselect elements on the page.
    /// </summary>
    /// <param name="mappedElement"></param>
    /// <param name="seleniumBaseInstance"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect(IWebElement mappedElement, SeleniumBase seleniumBaseInstance) : base(mappedElement, seleniumBaseInstance)
    {
        VerifyElementTag();
        VerifyElementIsMultiSelect();
        Collapse();
    }

    /// <summary>
    /// Deselect the option by the text displayed.
    /// </summary>
    /// <param name="option"></param>
    /// <param name="byValue"></param>
    /// <param name="attribute"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect Deselect(
        ElementBase option,
        bool byValue = false,
        string attribute = "value")
    {
        if (byValue)
        {
            MultiSelectElement.DeselectByValue(option.DomAttribute(attribute));
        } else
        {
            MultiSelectElement.DeselectByText(option.Text);
        }

        return this;
    }

    /// <summary>
    /// Deselect the option by the index, as determined by the "index" attribute of the element.
    /// </summary>
    /// <param name="index"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect Deselect(int index)
    {
        MultiSelectElement.DeselectByIndex(index);
        return this;
    }

    /// <summary>
    /// Deselect the option having a value matching the <paramref name="byText"/> value.
    /// </summary>
    /// <param name="option"></param>
    /// <param name="byText"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect Deselect(IWebElement option, bool byText)
    {
        if (byText)
        {
            MultiSelectElement.DeselectByText(option.Text);
        } else
        {
            MultiSelectElement.DeselectByValue(option.GetDomAttribute("value"));
        }

        return this;
    }

    /// <summary>
    /// Deselect the option having a value matching the <paramref name="byText"/> value.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="byText"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect Deselect(string value, bool byText = true)
    {
        if (byText)
        {
            MultiSelectElement.DeselectByText(value);
        } else
        {
            MultiSelectElement.DeselectByValue(value);
        }

        return this;
    }

    /// <summary>
    /// Converts the list of options for the select element to a collection of <see cref="SelectOption"/>.
    /// </summary>
    /// <param name="attribute"></param>
    /// <returns><see cref="IEnumerable"/> collection of <see cref="SelectOption"/></returns>
    public IEnumerable<SelectOption> GetListOptions(string attribute = "value") => [.. OptionsToList.
        ToSelectOptionList(opt => opt.GetDomAttribute(attribute), opt => opt.Text)];

    /// <summary>
    /// Gets the list of options for the select element.
    /// </summary>
    /// <returns><see cref="IList"/> collection of <see cref="IWebElement"/></returns>
    public IList<IWebElement> GetOptions => OptionsToList;

    /// <summary>
    /// Gets an <see cref="IList"/> collection of all selected <see cref="IWebElement"/> options within the select element
    /// </summary>
    /// <returns><see cref="IList"/> collection of <see cref="IWebElement"/></returns>
    public IList<IWebElement> GetSelected => MultiSelectElement.AllSelectedOptions;

    /// <summary>
    /// Get a list of all selected options within the select element.
    /// </summary>
    /// <returns><see cref="IEnumerable"/> collection of type <see cref="ElementBase"/>ElementBase</returns>
    public IEnumerable<ElementBase> GetSelectedOptions() => [.. MultiSelectElement
        .AllSelectedOptions
        .Select(opt => new ElementBase(opt, SeleniumBaseInstance))];

    /// <summary>
    /// Gets list of options of a select element to an <see cref="IList"/> of the type <see cref="ElementBase"/>.
    /// </summary>
    public IEnumerable<ElementBase> GetSelectElementOptions => SelectElementOptions;

    /// <summary>
    /// Gets the number of elements contained in the collection
    /// </summary>
    /// <returns><see cref="int"/></returns>
    public int ListOptionsCount => OptionsToList.Count;

    /// <summary>
    /// Selects multiple items from the list of available options
    /// </summary>
    /// <param name="valuesToSelect"></param>
    /// <param name="clearSelections"></param>
    /// <param name="byValue"></param>
    /// <param name="action"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect MultiSelectItems(
        IEnumerable<string> valuesToSelect,
        bool clearSelections = true,
        bool byValue = true,
        Action action = null)
    {
        var toSelect = valuesToSelect as string[] ?? [.. valuesToSelect];

        if (toSelect.IsEmpty())
        {
            return this;
        }

        if (clearSelections)
        {
            DeselectAllItems();
        }

        if (byValue)
        {
            MultiSelectElement.MultiSelectItemsByValue(WebDriver, toSelect);
        } else
        {
            MultiSelectElement.MultiSelectItemsByText(WebDriver, toSelect);
        }

        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Selects multiple items from the list of available options by index
    /// </summary>
    /// <param name="indexesToSelect"></param>
    /// <param name="clearSelections"></param>
    /// <param name="action"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect MultiSelectItemsByIndex(
        List<int> indexesToSelect,
        bool clearSelections = true,
        Action action = null)
    {
        if (indexesToSelect.IsEmpty())
        {
            return this;
        }

        if (clearSelections)
        {
            DeselectAllItems();
        }

        SelectElement.MultiSelectByIndex(WebDriver, indexesToSelect);
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Deselects all currently selected items in the list
    /// </summary>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect RemoveAllItems()
    {
        DeselectAllItems();
        return this;
    }

    /// <summary>
    /// Selects a single item from the options list either by text or value
    /// </summary>
    /// <param name="valueToSelect"></param>
    /// <param name="action"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    /// <exception cref="InvalidSelectorException"></exception>
    public MultiSelect Select(string valueToSelect, Action action = null)
    {
        if (ShouldExitWithoutSettingControl(valueToSelect) || SelectedValues.Any(v => v.HasValue(valueToSelect)))
        {
            return this;
        }

        var items = GetListItems().Aggregate(string.Empty, (current, listItem) => $"{current}, {listItem}");
        var msg = $"{valueToSelect} is not a valid selection. Valid selections: {items}";
        var option = SelectElementOptions.FirstOrDefault(opt => opt.Text.Equals(valueToSelect) || opt.Value.Equals(valueToSelect));

        switch (option)
        {
            case null:
                throw new InvalidSelectorException(msg);
            default:
                DeselectAllItems();
                SelectElement.SelectByText(option.Text.Equals(valueToSelect) ? valueToSelect : valueToSelect!);
                break;
        }

        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Selects multiple items from the options list either by text or value
    /// </summary>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect Select(IEnumerable<string> valuesToSelect, Action action = null)
    {
        var valuesToSet = (valuesToSelect as string[] ?? valuesToSelect).ToList();

        if (valuesToSet.IsEmpty())
        {
            return this;
        }

        SelectNonContiguousItems(valuesToSet);
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Selects all items that are not currently selected
    /// </summary>
    /// <param name="clearSelections"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect SelectAllItems(bool clearSelections = true)
    {
        if (clearSelections)
        {
            DeselectAllItems();
        }

        var selections = new List<string>();

        GetOptions
            .ForEach(option =>
            {
                if (option.Selected)
                {
                    return;
                }

                selections.Add(option.Text);
            });
        MultiSelectItems(selections, clearSelections, false);
        return this;
    }

    /// <summary>
    /// Select a single item from the list by index
    /// </summary>
    /// <param name="index"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect SelectByIndex(int index)
    {
        DeselectAllItems();
        MultiSelectElement.SelectByIndex(index);
        return this;
    }

    /// <summary>
    /// Select a single item from the list by text
    /// </summary>
    /// <param name="text"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect SelectByText(string text)
    {
        DeselectAllItems();
        MultiSelectElement.SelectByText(text);
        return this;
    }

    /// <summary>
    /// Select a single item from the list by value
    /// </summary>
    /// <param name="value"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect SelectByValue(string value)
    {
        DeselectAllItems();
        MultiSelectElement.SelectByValue(value);
        return this;
    }

    /// <summary>
    /// Select contiguous list of items from the options list
    /// i.e. in a select list of 10 items, this will allow selection
    /// of items 1-5; 2, 3, 4, 5 etc.
    /// </summary>
    /// <param name="valuesToSelect"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect SelectContiguousItems(List<string> valuesToSelect)
    {
        DeselectAllItems();

        var actions = new Actions(WebDriver);
        var modifier = Keys.Shift;
        var toSelect = new List<IWebElement>();

        OptionsToList
            .ForEach(opt =>
            {
                if (valuesToSelect.Any(v => v.HasValue(opt.Text)))
                {
                    toSelect.Add(opt);
                }
            });

        var first = toSelect.First();
        var except = new[] { first };
        var remaining = toSelect.Except(except);

        actions
            .Click(first)
            .KeyDown(modifier);
        remaining.ForEach(opt => actions.Click(opt));
        actions
            .KeyUp(modifier)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Select non-contiguous list of items from the options list
    /// i.e. in a select list of 10 items, this will allow selection
    /// of items 1, 3, 5 etc.
    /// </summary>
    /// <param name="valuesToSelect"></param>
    /// <returns><see cref="MultiSelect"/></returns>
    public MultiSelect SelectNonContiguousItems(List<string> valuesToSelect)
    {
        DeselectAllItems();

        var actions = new Actions(WebDriver);
        var modifier = Keys.Control;
        var toSelect = new List<IWebElement>();

        OptionsToList
            .ForEach(opt =>
            {
                if (valuesToSelect.Any(v => v.HasValue(opt.Text)))
                {
                    toSelect.Add(opt);
                }
            });

        var first = toSelect.First();
        var except = new[] { first };
        var remaining = toSelect.Except(except);

        actions
            .Click(first)
            .KeyDown(modifier);
        remaining.ForEach(opt => actions.Click(opt));
        actions
            .KeyUp(modifier)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Gets the text values of the options of a select element.
    /// </summary>
    /// <returns>A <see cref="ReadOnlyCollectionBase"/> collection of <see cref="MultiSelect"/> elements</returns>
    public ReadOnlyCollection<string> GetListItems() => SelectElementOptions
        .Where(x => !x.Text.IsNullOrEmpty())
        .Select(y => y.Text)
        .ToReadOnlyCollection();

    /// <summary>
    /// Gets the list of text values for the currently selected options.
    /// </summary>
    /// <returns>A <see cref="ReadOnlyCollectionBase"/> collection of <see cref="string"/> elements</returns>
    public ReadOnlyCollection<string> SelectedValues => SelectedOptions.Select(opt => opt.Text).ToReadOnlyCollection();

    /// <summary>
    /// Gets the list of text values from the options for the select element.
    /// </summary>
    /// <param name="attribute"></param>
    /// <returns>A <see cref="ReadOnlyCollectionBase"/> collection of <see cref="string"/> elements</returns>
    public ReadOnlyCollection<string> Values(string attribute = "value") => OptionsToList.Select(opt => opt.GetDomAttribute(attribute)).ToReadOnlyCollection();

    /// <summary>
    /// Collapses (hides) the select list if it is expanded for selection
    /// </summary>
    /// <exception cref="WebControlNotCollapsedException"></exception>
    private void Collapse()
    {
        Retry(() =>
        {
            if (Expanded)
            {
                MappedElement.SendKeys(Keys.Escape);
                SeleniumBaseInstance.WaitFor(() => !Expanded, FastTimeoutMs, SuperFastTimeoutMs);
            }
            if (Expanded)
            {
                throw new WebControlNotCollapsedException();
            }
        });
    }

    /// <summary>
    /// Clears all selected entries.
    /// </summary>
    /// <remarks>Note this is only valid when the SELECT supports multiple selections.</remarks>
    private void DeselectAllItems() => MultiSelectElement.DeselectAll();

    /// <summary>
    /// Determines whether the SelectElement is expanded for selection
    /// </summary>
    private bool Expanded => Style.HasValue("display: block");

    /// <summary>
    /// Initializes a new instance of the <see cref="T:OpenQA.Selenium.Support.UI.SelectElement" /> class
    /// to provide a more convenient method for manipulating the selection of options for an HTML select element.
    /// </summary>
    private SelectElement MultiSelectElement => new(MappedElement);

    /// <summary>
    /// Gets the list of options for the select element.
    /// </summary>
    private IList<IWebElement> OptionsToList => MultiSelectElement.Options;

    /// <summary>
    /// Converts the options of a select element to an <see cref="IList"/> of the type <see cref="ElementBase"/>.
    /// </summary>
    private IList<ElementBase> SelectElementOptions => [.. OptionsToList.Select(opt => new ElementBase(opt, SeleniumBaseInstance))];

    /// <summary>
    /// Converts the list of selected options of a select element to an <see cref="IList"/> of the type <see cref="T:OpenQA.Selenium.IWebElement" />.
    /// </summary>
    private IList<IWebElement> SelectedOptions => MultiSelectElement.AllSelectedOptions;

    /// <summary>
    /// Wrapper to verify whether the parent element supports multiple selections.
    /// </summary>
    /// <exception cref="WebControlInvalidControlTypeDeclaration"></exception>
    private void VerifyElementIsMultiSelect()
    {
        if (SelectElement.IsMultiple)
        {
            return;
        }

        var tag = WrappedElement.TagName;
        var err = $"Cannot wrap the requested \"{tag}\" as a MultiSelect element! The parent element does not support multiple selections!";

        throw new WebControlInvalidControlTypeDeclaration(err);
    }

    /// <summary>
    /// Verify that the element has the 'Select' tag.
    /// </summary>
    /// <exception cref="UnexpectedTagNameException"></exception>
    private void VerifyElementTag()
    {
        var tag = WrappedElement.TagName;

        if (tag.ToLower().Equals("select"))
        {
            return;
        }

        var err = $"Cannot wrap the requested \"{tag}\" as a MultiSelect element! The mapped element must have a 'Select' tag.";
        throw new UnexpectedTagNameException(err);
    }
}