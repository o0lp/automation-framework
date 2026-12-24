using System.Collections.ObjectModel;

namespace Upmc.Automation.Selenium.WebControls.Standard;

/// <summary>
/// unordered list web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class UnOrderedList(IWebElement element, SeleniumBase autoBase) : ElementBase(element, autoBase)
{
    /// <summary>
    /// Enumerate the child list item elements of the parent Unordered List
    /// </summary>
    /// <returns><see cref="IEnumerable{ListItem}"/></returns>
    public IEnumerable<ListItem> EnumerateListItems() => [.. GetWebControls<ListItem>(ListItemsBy, this)];

    /// <summary>
    /// Enumerate the child elements of the parent Unordered List
    /// </summary>
    /// <returns><see cref="ICollection{T}"/></returns>
    public ICollection<IWebElement> GetListItems() => ListItemElements;

    /// <summary>
    /// Determines the selection state in Unordered lists that are coded to set
    /// the class=\"selected\" value of a list item
    /// </summary>
    /// <param name="value"></param>
    /// <returns><see cref="bool"/> (<see langword="true"/> or <see langword="false"/>) value.</returns>
    public bool IsSelected(string value) => GetListItemBySelectorText(value).HasCssClassValue("selected");

    /// <summary>
    /// Using the Actions class, the mouse is moved to the specified list item, then
    /// a mouse click is performed at the coordinates of the current mouse position.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="action"></param>
    /// <returns><see cref="UnOrderedList"/></returns>
    public UnOrderedList Select(string value, Action action = null)
    {
        var listItem = GetListItem(value);

        listItem.ClickOnListItem();
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Using the Actions class, the mouse is moved to the specified list item that has
    /// the specified text and then a mouse click is performed at the coordinates of the
    /// current mouse position and is in turn repeated for all values
    /// </summary>
    /// <param name="values"></param>
    /// <param name="action"></param>
    /// <returns><see cref="UnOrderedList"/></returns>
    public UnOrderedList Select(IEnumerable<string> values, Action action = null)
    {
        var valuesToSelect = values.ToList();

        if (valuesToSelect.IsEmpty())
        {
            return this;
        }

        valuesToSelect.ForEach(value => Select(value));
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Provides a collection which cannot be changed of the inner text of the lists child elements
    /// </summary>
    public ReadOnlyCollection<string> Values => ListItems
        .Select(li => li.InnerText.Trim())
        .ToReadOnlyCollection();

    private ICollection<IWebElement> ListItemElements => WrappedElement.FindElements(ListItemsBy);

    private ICollection<ListItem> ListItems => [.. GetWebControls<ListItem>(ListItemsBy, this)];

    private static By ListItemsBy => By.CssSelector("li");

    private ListItem GetListItem(string value)
    {
        var element = ListItems.FirstOrDefault(li => li.Text.HasValue(value));
        return element ?? throw new InvalidSelectorException($"The menu item '{value}' was not found");
    }

    private ListItem GetListItemBySelectorText(string value, By selector = null)
    {
        var by = selector ?? By.XPath($"//li[contains(.,'{value}')]");
        var elements = GetWebControls<ListItem>(by, this).ToList();

        if (elements.IsEmpty())
        {
            throw new InvalidSelectorException($"The list item with '{value}' was not found");
        }

        if (elements.Count.Equals(1))
        {
            return elements.First();
        }

        var targets = elements.Where(e => e.Text.Trim().Equals(value, StringComparison.InvariantCulture)).ToList();

        if (targets.Count.Equals(1))
        {
            return targets.First();
        }

        throw new InvalidSelectorException($"There are multiple list items with the value '{value}'!");
    }
}