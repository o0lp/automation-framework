#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class SingleSelectListTests : SeleniumBaseTest
{
    [TestMethod, Description("Can expand and collapse a single select list")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanExposeListItems()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='selectomatic']"));
        element.ExposeListItems();
    }

    [TestMethod, Description("Can get a count of the list options")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetCountOfSingleSelectOptions()
    {
        var actual = 0;
        var by = By.CssSelector("select[name='select-default']");
        var singleSelectList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(by);
        var expected = singleSelectList
            .GetAvailableOptions
            .ToDictionary(opt => opt.Value, opt => opt.Text)
            .Count;

        FluentActions.Invoking(() => actual = singleSelectList.Count)
            .Should()
            .NotThrow();
        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Can use FirstAvailableIndicator to select first item in a single select list")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetFirstAvailableOption()
    {
        var selectList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SingleSelectElement)
            .FindWebElement<SingleSelectList>(By.CssSelector("#cars"));
        var expected = selectList.GetListItems().First();

        FluentActions.Invoking(() => selectList.Select(SingleSelectList.FirstAvailableIndicator))
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(selectList.SelectedOptionText, expected);
    }

    [TestMethod, Description("Can get a list of of available options")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfAvailableOptions()
    {
        IEnumerable<string>? actual = null;
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var expected = select.GetOptions().Select(opt => opt.Text.Trim());

        FluentActions.Invoking(() => actual = select.GetAvailableOptions.Select(opt => opt.Text))
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual!, expected);

    }
    [TestMethod, Description("Can get a list of options from single select list")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfSelectElementOptions()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var actual = select.GetOptions().Select(li => li.Text).ToList();
        var expected = select.SelectElementOptions.Select(opt => opt.Text).ToList();

        Sa.ShouldContain(actual, expected);
    }

    [TestMethod, Description("Can get a list of options text for a single select list")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfOptionsText()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var actual = select.GetListItems();
        var expected = new SelectElement(WebDriver.FindElement(By.CssSelector("select[name='select-default']")))
            .Options
            .Select(opt => opt.Text.Trim());

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a list of options text values for a single select list")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfOptionsTextValues()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var actual = select.OptionsTextValues;
        var expected = select.GetListItems();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a list of options text for a single select list")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfOptionsValues()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var expected = new SelectElement(element.WrappedElement)
            .Options
            .Select(opt => opt.GetDomProperty("value"))
            .Where(opt => !opt.IsNullOrEmpty())
            .ToList();
        var actual = element.GetValues();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get convert list of options to SelectOption for a single select list")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetListOfSingleSelectOptions()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var expected = new SelectElement(element.WrappedElement)
            .Options
            .ToSelectOptionList(opt => opt.GetDomProperty("value")!, opt => opt.Text);
        var actual = element.GetSelectOptions();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get the selected option")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetSelectedOption()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var expected = select.GetAvailableOptions.Last().Text;

        select.Select(expected);

        var actual = select.GetSelectedOption().Text;

        Sa.ShouldBeEquivalentTo(actual, expected);
        actual = select.GetSelected.Text;
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get the text of the selected option")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetSelectedOptionText()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var expected = select.GetOptions().PickRandom().Text;

        select.Select(expected);

        var actual = select.SelectedOptionText;

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get the value of the selected option")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetSelectedOptionValue()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='selectomatic']"));
        var expected = select.GetSelectOptions().PickRandom().Value;

        select.SelectByValue(expected);

        var actual = select.SelectedOptionValue;

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get value from option when value attribute does not exist")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetValueFromOptionWhenValueAttributeDoesNotExist()
    {
        var second = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .GetWebElement<ElementBase>(out var first, By.CssSelector("select[name='select-default'] > option:nth-child(1)"))
            .FindWebElement<ElementBase>(By.CssSelector("#blankOption"));

        Sa.ShouldBeEquivalentTo(first.Value, "One");
        Sa.ShouldBeNullOrEmpty(second.Value);
    }

    [TestMethod, Description("Can get value from option when value attribute is an empty string")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetValueFromOptionWhenAttributeIsEmptyString()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<ElementBase>(By.CssSelector("#optionEmptyValueSet"));

        Sa.ShouldBeNullOrEmpty(element.Value);
    }

    [TestMethod, Description("Cannot select a disabled option")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CannotSelectADisabledOption()
    {
        const string expected = "disabled";
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("#visibility"));
        var options = select.SelectOptionsElements;
        var option = options.First(opt => opt.Value.Equals(expected));

        option.Click();
        Sa.ShouldBeFalse(option.Selected, $"the option with value {expected} was not expected to be selected");
    }

    [TestMethod, Description("Can get single option selected by index")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectByIndex()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='selectomatic']"));
        var options = select.GetOptions().ToList();
        var toSelect = options.PickRandom();
        var expected = toSelect.Text;
        var index = options.IndexOf(toSelect);

        select.SelectByIndex(index);

        var actual = select.GetSelectedOption().Text;

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get single option selected by text")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectByText()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var expected = select.GetOptions().PickRandom().Text;

        select.SelectByText(expected);

        var actual = select.GetSelectedOption().Text;

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get single option selected by value")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectedByValue()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='selectomatic']"));
        var expected = select.GetSelectedOption().Value;

        select.SelectByValue(expected);

        var actual = select.GetSelectedOption().Value;

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can select elements in opt groups")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectElementsInOptGroups()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectPage)
            .FindWebElement<ElementBase>(By.CssSelector("#two-in-group"));

        element.Click();
        Sa.ShouldBeTrue(element.Selected, "Expected to be selected");
    }

    [TestMethod, Description("Can select a hidden option")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectHiddenOptions()
    {
        const string expected = "hidden";
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("#visibility"));
        var options = select.SelectOptionsElements;
        var option = options.First(opt => opt.Value.Equals(expected));

        option.Click();
        Sa.ShouldBeTrue(option.Selected, $"the option with value {expected} was expected to be selected");
    }

    [TestMethod, Description("Can select a hidden option")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectOptionFromLongSelectList()
    {
        var actual = string.Empty;
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SingleSelectElement)
            .FindWebElementWhenVisible<SingleSelectList>(By.Id("cars"));
        var expected = select.OptionsTextValues.PickRandom();

        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldBeEquivalentTo(actual, expected, $"the option with value {expected} was expected to be selected");
        return;
        void TestActions() => actual = select.Select(expected).SelectedOptionText;
    }

    [TestMethod, Description("Can select an invisible option")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectInvisibleOptions()
    {
        const string expected = "invisible";
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("#visibility"));
        var options = select.SelectOptionsElements;
        var option = options.First(opt => opt.Value.HasValue(expected));

        option.Click();
        Sa.ShouldBeTrue(option.Selected, $"the option with value {expected} was expected to be selected");
    }

    [TestMethod, Description("Can select transparent options")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectTransparentOptions()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectPage)
            .FindWebElementFromScript<SingleSelectList>("return document.querySelector(\"#transparent\")");
        var option = select.SelectOptionsElements.PickRandom();
        var expected = option.Value;

        option.Click();
        Sa.ShouldBeTrue(option.Selected, $"the option with value {expected} was expected to be selected");
    }

    [TestMethod, Description("Should select first option by default if none are selected")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void FirstOptionShouldBeSelectedByDefaultIfNoneIsSelected()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='select-default']"));
        var options = select.SelectOptionsElements.ToList();
        var one = options[0];
        var two = options[1];

        Sa.ShouldBeTrue(one.Selected);
        two.Click();
        Sa.ShouldBeTrue(two.Selected);
    }

    [TestMethod, Description("Should select first option by default if none are selected")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SingleSelectList, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToChangeTheSelectedOption()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<SingleSelectList>(By.CssSelector("select[name='selectomatic']"));
        var options = select.SelectOptionsElements.ToList();
        var one = options[0];
        var two = options[1];

        Sa.ShouldBeTrue(one.Selected);
        two.Click();
        Sa.ShouldBeTrue(two.Selected);
        one.Click();
        Sa.ShouldBeTrue(one.Selected);
    }
}