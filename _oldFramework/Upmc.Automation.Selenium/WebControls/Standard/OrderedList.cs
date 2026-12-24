using System.Collections;
using System.Collections.ObjectModel;

namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// ordered list web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public class OrderedList(
    IWebElement mappedElement,
    SeleniumBase seleniumBase) : ElementBase(mappedElement, seleniumBase)
{
    /// <summary>
    /// Gets a <see cref="IEnumerable"/> collection of list elements
    /// </summary>
    /// <returns>A <see cref="IEnumerable"/> collection of <see cref="ListItem"/> elements</returns>
    public IEnumerable<ListItem> EnumerateListItems() => ListItemElements;

    /// <summary>
    /// Gets a <see cref="IEnumerable"/> collection of IWebElements
    /// </summary>
    /// <returns>A <see cref="IEnumerable"/> collection of <see cref="IWebElement"/></returns>
    public ICollection<IWebElement> GetListItems()
    {
        var listItems = MappedElement.FindElements(By.TagName("li"));
        return listItems;
    }

    /// <summary>
    /// Selects the item from the list that contains the specified text <paramref name="value"/>
    /// </summary>
    /// <param name="value"></param>
    /// <param name="action"></param>
    /// <returns><see cref="OrderedList"/></returns>
    public OrderedList Select(string value, Action action = null)
    {
        var listItem = GetListItem(value);

        listItem.ClickOnListItem();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Multi-selects all items from the list that contains the specified text from the <paramref name="valuesToSelect"/> collection
    /// </summary>
    /// <param name="valuesToSelect"></param>
    /// <returns><see cref="OrderedList"/></returns>
    public OrderedList SelectNonContiguousItems(List<string> valuesToSelect)
    {
        //UnSelectAllItems();
        var actions = new Actions(WebDriver);
        var modifier = Keys.Control;
        var toSelect = new List<IWebElement>();

        ListItemElements
            .ForEach(li =>
            {
                if (valuesToSelect.Any(v => v.HasValue(li.Text) && !li.HasCssClassValue("selected")))
                {
                    toSelect.Add(li.WrappedElement);
                }
            });

        var first = toSelect.First();
        var except = new[] { first };
        var remaining = toSelect.Except(except);

        actions
            .KeyDown(modifier)
            .Click(first);
        remaining.ForEach(li => actions.Click(li));
        actions
            .KeyUp(modifier)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Unselects all selected items in the list
    /// </summary>
    /// <returns><see cref="OrderedList"/></returns>
    public OrderedList UnSelectAllItems()
    {
        var listItems = ListItemElements.Where(li => li.HasCssClassValue("selected")).ToList();

        if (listItems.IsEmpty())
        {
            return this;
        }

        var actions = new Actions(WebDriver);
        var modifier = Keys.Control;
        var first = listItems.First();
        var remaining = listItems.Except([first]);

        actions
            .KeyDown(modifier)
            .Click(first.WrappedElement);
        remaining.ForEach(li => actions.Click(li.WrappedElement));
        actions
            .KeyUp(modifier)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Returns a <see cref="ReadOnlyCollectionBase"/> collection containing the text values of the list elements
    /// </summary>
    public ReadOnlyCollection<string> Values => ListItemElements
        .Select(li => li.InnerText.Trim())
        .ToReadOnlyCollection();

    private static By ListItemsBy => By.CssSelector("li");
    private ListItem GetListItem(string value)
    {
        var element = GetWebControls<ListItem>(ListItemsBy, this).FirstOrDefault(li => li.Text.HasValue(value));
        return element ?? throw new InvalidSelectorException($"The menu item '{value}' was not found");
    }

    private IEnumerable<ListItem> ListItemElements => GetWebControls<ListItem>(ListItemsBy, this);

}