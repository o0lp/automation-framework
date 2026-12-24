#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.ObjectModel;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class OrderedListTests : SeleniumBaseTest
{
    [TestMethod, Description("Can enumerate list items for an OrderedList")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.OrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void EnumerateListItems()
    {
        IEnumerable<ListItem>? listItems = null;
        var orderedList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.OrderedLists)
            .FindWebElement<OrderedList>(By.TagName("ol"));

        FluentActions.Invoking(() => listItems = orderedList.EnumerateListItems())
            .Should()
            .NotThrow();

        var actual = listItems!.Select(li => li.Text).ToList();
        var expected = orderedList
            .GetListItems()
            .Select(e => e.Text)
            .Last();

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can enumerate list items for an OrderedList")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.OrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void GetListItems()
    {
        IEnumerable<IWebElement>? listItems = null;
        var orderedList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.OrderedLists)
            .FindWebElement<OrderedList>(By.TagName("ol"));

        FluentActions.Invoking(() => listItems = orderedList.GetListItems())
            .Should()
            .NotThrow();

        var actual = listItems!.Select(li => li.Text).ToList();
        var expected = orderedList
            .EnumerateListItems()
            .Select(e => e.Text)
            .Last();

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can select an item from an OrderedList")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.OrderedList, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void Select()
    {
        var orderedList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectableItemsPage)
            .GetWebElement<Divider>(out var reportingElement, By.CssSelector("#infodiv"))
            .FindWebElement<OrderedList>(By.CssSelector("div > ol#selectable"));
        var itemToSelect = orderedList.EnumerateListItems().PickRandom();

        FluentActions.Invoking(() => orderedList.Select(itemToSelect.Text))
            .Should()
            .NotThrow();

        var actual = reportingElement.Text;
        var expected = itemToSelect.DomAttribute("id");

        Sa.ShouldContainEquivalentOf(actual, expected, $"because the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Can select non-contiguous items from an OrderedList")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.OrderedList, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void SelectNonContiguousItems()
    {
        var orderedList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectableItemsPage)
            .GetWebElement<Divider>(out var reportingElement, By.CssSelector("#infodiv"))
            .FindWebElement<OrderedList>(By.CssSelector("div > ol#selectable"));
        var items = orderedList.GetChildWebControls<ListItem>(By.CssSelector("li:nth-child(odd)")).ToList();
        var valuesToSelect = items.Select(li => li.Text).ToList();

        FluentActions.Invoking(() => orderedList.SelectNonContiguousItems(valuesToSelect))
            .Should()
            .NotThrow();
        Sa.ShouldContainEquivalentOf(reportingElement.Text, items.PickRandom().Id);
    }

    [TestMethod, Description("Can un-select all selected items from an OrderedList")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.OrderedList)]
    public void UnSelectAllItems()
    {
        var orderedList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectableItemsPage)
            .GetWebElement<Divider>(out var reportingElement, By.CssSelector("#infodiv"))
            .GetWebElements<ListItem>(out var items, By.CssSelector("li:nth-child(odd)"))
            .FindWebElement<OrderedList>(By.CssSelector("div > ol#selectable"));
        var valuesToSelect = items.Select(li => li.Text).ToList();

        orderedList.SelectNonContiguousItems(valuesToSelect);

        var actual = orderedList.GetChildWebControls<ListItem>(By.CssSelector("li[class*='ui-selected']"));

        Sa.ShouldBe(actual.Count(), valuesToSelect.Count);

        FluentActions.Invoking(() => orderedList.UnSelectAllItems())
            .Should()
            .NotThrow();
        items = FrameworkTestsView.FindWebElements<ListItem>(By.CssSelector("li[class*='ui-selected']"));
        Sa.ShouldBeEmpty(items);
    }

    [TestMethod, Description("Can get the text values of all list items")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.OrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void Values()
    {
        ReadOnlyCollection<string>? readOnlyCollection = null;
        var orderedList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectableItemsPage)
            .FindWebElement<OrderedList>(By.CssSelector("div > ol#selectable"));
        var expected = orderedList.WrappedElement
            .FindElements(By.TagName("li"))
            .Select(li => li.Text)
            .ToList();

        FluentActions.Invoking(() => readOnlyCollection = orderedList.Values)
            .Should()
            .NotThrow();

        var actual = readOnlyCollection!.ToList();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }
}