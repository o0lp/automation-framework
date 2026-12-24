#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class CheckboxTests : SeleniumBaseTest
{
    [TestMethod, Description("Can 'check' a checkbox")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckCheckbox()
    {
        Checkbox? actual = null;
        var by = By.Id("checkBox1");
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<Checkbox>(by);
        var expected = typeof(Checkbox);

        FluentActions.Invoking(() => actual = checkbox.Check())
            .Should()
            .NotThrow();
        Sa.ShouldBeOfType(actual!, expected, $"because the checkbox located by \"{by.Criteria}\" is of type {actual!.GetType().Name} and was expected be of type {expected}");
        Sa.ShouldBeTrue(checkbox.Checked, $"because the checkbox located by \"{by.Criteria}\" was expected to be checked");
    }

    [TestMethod, Description("Can instantiate an instance of a Checkbox element")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanCreateCheckbox()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);

        Checkbox? actual = null;
        var by = By.Id("cb_input");
        var element = WebDriver.FindElements(by).First();
        var expected = typeof(Checkbox);

        FluentActions.Invoking(() => actual = (Checkbox)Activator.CreateInstance(expected, element, SeleniumBaseInstance)!)
            .Should()
            .NotThrow();
        Sa.ShouldBeOfType(actual!, expected, $"because the element located by \"{by.Criteria}\" is of type {actual!.GetType().Name} and was expected be of type {expected}");
    }

    [TestMethod, Description("Can check that checkbox is checked (selected)")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckCheckboxIsChecked()
    {
        var actual = false;
        var by = By.Id("checkBox5");
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<Checkbox>(by);

        FluentActions.Invoking(() => actual = checkbox.Checked)
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"because the checkbox located by \"{by.Criteria}\" was expected to be selected (checked)");
    }

    [TestMethod, Description("Can check that checkbox is selected (checked)")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckCheckboxIsSelected()
    {
        var actual = false;
        var by = By.Id("checkBox5");
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<Checkbox>(by);

        FluentActions.Invoking(() => actual = checkbox.CheckboxIsSelected())
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"because the checkbox located by \"{by.Criteria}\" was expected to be selected (checked)");
    }

    [TestMethod, Description("Can move to checkbox")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToCheckbox()
    {
        Checkbox? actual = null;
        var by = By.Id("checkBox5");
        var expected = typeof(Checkbox);

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .GetWebElement<Checkbox>(out var checkbox, by)
            .MoveTo(10, 10);
        FluentActions.Invoking(() => actual = checkbox.MoveToCheckbox())
            .Should()
            .NotThrow();
        Sa.ShouldBeOfType(actual!, expected);
    }

    [TestMethod, Description("Can change the selection state of a checkbox")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Regression)]
    public void CanSelect()
    {
        bool? actual = null;
        var by = By.CssSelector("input.checkBoxClassB");
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElements<Checkbox>(by)
            .PickRandom();
        var expected = !checkbox.Selected;
        var testStep = $"because the selection state of the checkbox located by \"{by.Criteria}\" was expected to {expected}";

        FluentActions.Invoking(() => actual = checkbox.Select(expected).Selected)
            .Should()
            .NotThrow();
        Sa.ShouldBe(actual!.Value, expected, testStep);
    }

    [TestMethod, Description("Can change the selection state of a checkbox by script")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectByScript()
    {
        bool? actual = null;
        var by = By.CssSelector("input.checkBoxClassB");
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElements<Checkbox>(by)
            .PickRandom();
        var expected = !checkbox.Selected;
        var testStep = $"because the selection state of the checkbox located by \"{by.Criteria}\" was expected to {expected}";

        FluentActions.Invoking(() => actual = checkbox.Select(expected, true).Selected)
            .Should()
            .NotThrow();
        Sa.ShouldBe(actual!.Value, expected, testStep);
    }

    [TestMethod, Description("Can uncheck a checkbox")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanUncheck()
    {
        const bool expected = false;
        var actual = true;
        var by = By.Id("checkBox5");
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<Checkbox>(by);
        var testStep = $"because the selection state of the checkbox located by \"{by.Criteria}\" was expected to {expected}";

        FluentActions.Invoking(() => actual = checkbox.Uncheck().Selected)
            .Should()
            .NotThrow();
        Sa.ShouldBe(actual, expected, testStep);
    }

    [TestMethod, Description("Can uncheck a checkbox using Javascript")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanUncheckByScript()
    {
        const bool expected = false;
        var actual = true;
        var by = By.Id("checkBox5");
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<Checkbox>(by);

        FluentActions.Invoking(() => actual = checkbox.Uncheck(true).Selected)
            .Should()
            .NotThrow();
        Sa.ShouldBe(actual, expected, $"because the checkbox located by \"{by.Criteria}\" was expected to be un-checked");
    }

    [TestMethod, Description("Can unselect (un-check) on a checkbox element")]
    [TestCategory<TestTrait>(TestTrait.Checkbox, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanUnSelectACheckbox()
    {
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<Checkbox>(By.Name("checkbox_input"));

        checkbox.Select(false);

        var actual = checkbox.Selected;
        Sa.ShouldBeFalse(actual);
    }
}