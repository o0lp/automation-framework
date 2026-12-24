#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.ObjectModel;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class UnOrderedListTests : SeleniumBaseTest
{
    [TestMethod, Description("Can enumerate the ListItems of a parent UnOrderedList elements")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.UnOrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void CanEnumerateListItems()
    {
        IEnumerable<ListItem>? elements = null!;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.UnOrderedList)
            .GetWebElement<UnOrderedList>(out var unOrderedList, By.TagName("ul"))
            .GetWebElements<ListItem>(out var listItems, By.TagName("li"));
        Sa.ShouldNotThrowException(() => elements = unOrderedList.EnumerateListItems());

        var actual = elements.Select(l => l.Text).ToList();
        var expected = listItems.Select(l => l.Text).ToList();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can enumerate the child IWebElements of the parent UnOrderedList element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.UnOrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListItems()
    {
        ICollection<IWebElement>? elements = null!;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.UnOrderedList)
            .GetWebElement<UnOrderedList>(out var unOrderedList, By.TagName("ul"))
            .GetWebElements<UnOrderedList>(out var listItems, By.TagName("li"));
        Sa.ShouldNotThrowException(() => elements = unOrderedList.GetListItems());

        var actual = elements.Select(l => l.Text).ToList();
        var expected = listItems.Select(l => l.Text).ToList();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can check if element with given text value is selected")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.UnOrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void CheckIsSelected()
    {
        var actual = false;
        var listItem = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.UnOrderedList)
            .GetWebElement<UnOrderedList>(out var unOrderedList, By.TagName("ul"))
            .FindWebElements<ListItem>(By.TagName("li"), unOrderedList)
            .PickRandom();

        var value = listItem.Text;

        listItem.ClickOnListItem();
        Sa.ShouldNotThrowException(() => actual = unOrderedList.IsSelected(value));
        Sa.ShouldBeTrue(actual!, $"because the list item with value \"{value}\" should be selected!");
    }

    [TestMethod, Description("Can select check if element with given text value is selected")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.UnOrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldSelect()
    {
        UnOrderedList? ul = null;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.UnOrderedList)
            .GetWebElement<UnOrderedList>(out var unOrderedList, By.TagName("ul"))
            .GetRandomWebElement<ListItem>(out var listItem, By.TagName("li"), unOrderedList);
        Sa.ShouldNotThrowException(() => ul = unOrderedList.Select(listItem.Text));
        Sa.ShouldBeTrue(ul!.IsSelected(listItem.Text));
        Sa.ShouldBeTrue(listItem.HasCssClassValue("selected"));
    }

    [TestMethod, Description("Can select check if element with given text value is selected")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.UnOrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldSelectMultiple()
    {
        UnOrderedList? ul = null;
        var list = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.UnOrderedListWithCheckboxes)
            .GetWebElement<UnOrderedList>(out var unOrderedList, By.TagName("ul"))
            .FindWebElements<ListItem>(By.TagName("li"), unOrderedList)
            .Select(li => li.Text)
            .ToList();
        var expected = list
            .Except(new List<string> { list.First() })
            .Take(3)
            .ToList();

        Sa.ShouldNotThrowException(() => ul = unOrderedList.Select(expected));

        var actual = FrameworkTestsView
            .FindWebElements<Checkbox>(By.CssSelector("input:checked"), ul)
            .Select(cb => cb.Value)
            .ToList();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a read only list of the text values of each list item")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.UnOrderedList, TestTrait.Selenium, TestTrait.PR)]
    public void ValuesReadOnlyList()
    {
        ReadOnlyCollection<string>? actual = null;
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.UnOrderedListWithCheckboxes)
            .GetWebElement<UnOrderedList>(out var unOrderedList, By.TagName("ul"))
            .FindWebElements<ListItem>(By.TagName("li"), unOrderedList)
            .Select(li => li.Text)
            .ToList();

        Sa.ShouldNotThrowException(() => actual = unOrderedList.Values);
        Sa.ShouldBeEquivalentTo(actual!, expected);
    }
}