using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class MultiSelectTests : SeleniumBaseTest
{
    [TestMethod, Description("Can get a count of options")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetCountOfSelectOptions()
    {
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultiSelectList)
            .GetWebElement<MultiSelect>(out var multiSelect, By.CssSelector("#cars"))
            .FindWebElements<ElementBase>(By.CssSelector("#cars > option"))
            .Count;

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = multiSelect.ListOptionsCount;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get a list of options from a multi select element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfOptions()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultiSelectList)
            .GetWebElement<MultiSelect>(out var multiSelect, By.CssSelector("#cars"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions() => Sa.ShouldNotBeEmpty(multiSelect.GetListOptions().ToList());
    }

    [TestMethod, Description("Can get a list of options from a multi select element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfOptionsElements()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultiSelectList)
            .GetWebElement<MultiSelect>(out var multiSelect, By.CssSelector("#cars"));
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = multiSelect.GetListItems().ToList();
            var expected = multiSelect.GetOptions.Select(li => li.Text.Trim()).ToList();

            Sa.ShouldContain(actual, expected);
        }
    }

    [TestMethod, Description("Can get a list of all selected options")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfSelectedOptions()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .GetWebElements<ElementBase>(out var options, By.CssSelector("#multi > option[selected='selected']"))
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"))
            .GetSelectedOptions()
            .Select(opt => opt.Value)
            .ToList();
        var expected = options.Select(e => e.Value).ToList();

        Sa.ShouldContain(actual, expected);
    }

    [TestMethod, Description("Can get a list of options from a multi select element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfSelectOptions()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"))
            .GetSelectElementOptions
            .Select(e => e.Text);
        var expected = new SelectElement(WebDriver.FindElement(By.CssSelector("select#multi")))
            .Options
            .Select(opt => opt.Text.Trim());

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a list options from a multi select element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOptions()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"))
            .GetListOptions()
            .Select(e => e.Text);
        var expected = new SelectElement(WebDriver.FindElement(By.CssSelector("select#multi")))
            .Options
            .Select(opt => opt.Text.Trim());

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a list of options from a multi select element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfMultiSelectElementOptions()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"));
        var actual = multiSelect.GetOptions.Select(li => li.Text).ToList();
        var expected = multiSelect.GetSelectElementOptions.Select(opt => opt.Text).ToList();

        Sa.ShouldContain(actual, expected);
    }

    [TestMethod, Description("Can select an option from a multi select element by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanRemoveAllSelections()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"));

        multiSelect.RemoveAllItems();

        var actual = multiSelect.GetSelectedOptions().Count();

        Sa.ShouldBe(actual, 0, "the count of selected options was expected to be 0");
    }

    [TestMethod, Description("Should be able to select multiple items by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelect()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"));
        var option = multiSelect.GetOptions.Last();
        var toSelect = option.Text;

        FluentActions.Invoking(() => multiSelect.Select(toSelect))
            .Should()
            .NotThrow();

        var actual = multiSelect.GetSelectedOptions().First().Text;
        var expected = option.Text;

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can select all items from a multi select element by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Regression)]
    public void CanSelectAllItems()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultiSelectList)
            .FindWebElement<MultiSelect>(By.CssSelector("#cars"));
        var expected = multiSelect.GetListItems();

        multiSelect.SelectAllItems();
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = multiSelect
                .GetSelectedOptions()
                .Select(opt => opt.Text)
                .ToList();

            Sa.ShouldBeEquivalentTo(actual, expected, "the list of selected items was expected to be equivalent to the items in the select list");
        }
    }

    [TestMethod, Description("Can select an option from a multi select element by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Regression)]
    public void CanSelectByIndex()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultiSelectList)
            .FindWebElement<MultiSelect>(By.CssSelector("#cars"));
        var options = multiSelect.GetSelectElementOptions.ToList();
        var toSelect = options.PickRandom();
        var index = options.IndexOf(toSelect);

        multiSelect.SelectByIndex(index);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = multiSelect.GetSelectedOptions().First().Text;
            var expected = toSelect.Text;

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can select an option from a multi select element by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Regression)]
    public void CanSelectByText()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultiSelectList)
            .FindWebElement<MultiSelect>(By.CssSelector("#cars"));
        var option = multiSelect.GetSelectElementOptions.PickRandom();
        var expected = option.Text;

        multiSelect.SelectByText(expected);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = multiSelect.GetSelectedOptions().Select(so => so.Text).ToList();

            Sa.ShouldContainEquivalentOf(actual, expected);
        }
    }

    [TestMethod, Description("Can select an option from a multi select element by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Regression)]
    public void CanSelectByValue()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultiSelectList)
            .FindWebElement<MultiSelect>(By.CssSelector("#cars"));
        var option = multiSelect.GetOptions.PickRandom();
        var toSelect = option.GetDomAttribute("value");

        multiSelect.SelectByValue(toSelect);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = multiSelect.GetSelectedOptions().First().Text;
            var expected = option.Text;

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can select multiple items by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectMultipleOptions()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MultiSelectList)
            .FindWebElement<MultiSelect>(By.CssSelector("#cars"));
        var options = multiSelect.GetSelectElementOptions.Take(3).ToList();
        var selections = options.Select(opt => opt.Text).ToList();

        multiSelect.Select(selections);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = multiSelect.SelectedValues;
            var expected = options.Select(opt => opt.Text).ToList();

            Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
        }
    }

    [TestMethod, Description("Should be able to select multiple items by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectMultipleOptionsByIndex()
    {
        var idxList = new List<int>();
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .GetWebElement<Button>(out var showSelected, By.CssSelector("input[name='showselected']"))
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"));
        var options = select.GetSelectElementOptions.ToList();
        var selections = options.Take(3).ToList();

        selections.ForEach(sel => idxList.Add(options.IndexOf(sel)));
        select.MultiSelectItemsByIndex(idxList);
        showSelected.ClickButton();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.CssSelector("#result"))
            .Text;
        var expected = string.Join(" ", selections.Select(s => s.DomAttribute("label"))).Trim();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Should be able to select multiple items by value")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectMultipleOptionsByText()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"));
        var toSelect = multiSelect.GetListItems().ToList();
        var expected = toSelect.Last();

        multiSelect.MultiSelectItems(toSelect, true, false);

        var actual = multiSelect.GetSelectedOptions().Select(opt => opt.Value).ToList();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Should be able to select multiple items by value")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectMultipleOptionsByValue()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"));
        var values = multiSelect.Values().ToList();
        var expected = values.Last();

        multiSelect.MultiSelectItems(values);

        var actual = multiSelect.GetSelectedOptions().Select(opt => opt.Value).ToList();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Can select multiple, non-contiguous items from a multiple select list")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.CombinedInput)]
    public void CanSelectNonContiguousOptions()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .GetWebElement<Button>(out var showButton, By.CssSelector("input[name='showselected']"))
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"));
        var items = multiSelect.GetListItems().ToList();
        var expected = new List<string> { items.First(), items.ElementAt(3) };

        multiSelect.SelectNonContiguousItems(expected);
        showButton.Click();

        var actual = multiSelect.GetSelectedOptions().Select(opt => opt.Text).ToList();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Can select where value is below visible range")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectWhenValueIsBelowVisibleRange()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#selectWithMultipleLongList"));
        var options = select.GetSelectElementOptions;
        var option = options.Last();
        var selection = option.Text;

        select.Select(selection);
        Sa.ShouldBeTrue(option.Selected);
    }

    [TestMethod, Description("Can deselect a single option by text")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToDeselect()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"));
        var selectedOptions = select.GetSelectedOptions().ToList();
        var selected = selectedOptions.PickRandom();
        var remaining = selectedOptions.Except([selected]).ToList();

        select.Deselect(selected);

        var actual = select.GetSelectedOptions().Select(o => o.Text).ToList();
        var expected = remaining.Select(r => r.Text).ToList();

        Sa.ShouldContain(actual, expected);
    }

    [TestMethod, Description("Can deselect a single option by text")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToDeselectByIndex()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"));
        var options = select.GetOptions.ToList();
        var selectedOptions = select.GetSelected;
        var selected = selectedOptions.PickRandom();
        var remaining = selectedOptions.Except([selected]).ToList();
        var index = options.IndexOf(selected);

        select.Deselect(index);

        var actual = select.GetSelectedOptions().Select(o => o.Text);
        var expected = remaining.Select(r => r.Text);

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can deselect a single option by text")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToDeselectByText()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"));
        var selectedOptions = select.GetSelected.Select(opt => opt.Text).ToList();
        var selected = selectedOptions.PickRandom();

        select.Deselect(selected);

        var actual = select.GetSelectedOptions().Select(o => o.Text);
        var expected = selectedOptions.Except([selected]).ToList();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can deselect a single option by text")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.MultiSelect, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToDeselectByValue()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"));
        var selectedOptions = select.GetSelectedOptions().ToList();
        var selected = selectedOptions.PickRandom();
        var remaining = selectedOptions.Except([selected]).ToList();

        select.Deselect(selected);

        var actual = select.GetSelectedOptions().Select(o => o.Value);
        var expected = remaining.Select(r => r.Value);

        Sa.ShouldBeEquivalentTo(actual, expected);
    }
}