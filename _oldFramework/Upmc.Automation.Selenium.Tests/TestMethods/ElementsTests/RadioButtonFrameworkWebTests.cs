#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class RadioButtonTests : SeleniumBaseTest
{
    [TestMethod, Description("Can select (check/uncheck RadioButton element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.RadioButton, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectRadioButton()
    {
        RadioButton? actual = null;
        var rdoButton = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.RadioButtons)
            .FindWebElements<RadioButton>(By.CssSelector("input:not([checked])"))
            .PickRandom();

        Sa.ShouldNotThrowException(() => actual = rdoButton.Select());
        Sa.ShouldBeTrue(actual!.Selected, $"because the radio element with id {rdoButton.Id} was expected to be selected");
    }

    [TestMethod, Description("Can wait until a RadioButton element is clickable")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.RadioButton, TestTrait.Selenium, TestTrait.PR)]
    public void CanWaitUntilRadioButtonIsClickAble()
    {
        var rdo = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShowHideRadioButtons)
            .GetWebElement<Button>(out var hideButton, By.CssSelector("#hideButton"))
            .GetWebElement<Button>(out var showButton, By.CssSelector("#showButton"))
            .FindWebElements<RadioButton>(By.CssSelector("input:not([checked])"))
            .PickRandom();

        hideButton.ClickButton(true);
        Sa.ShouldNotThrowException(Operation);
        Sa.ShouldBeTrue(rdo.Selected, "because the radio input was expected to be selected");
        return;
        void Operation()
        {
            showButton.ClickButton();
            rdo.WaitUntilRadioButtonIsClickAble(SuperShortTimeout, SuperFastTimeout);
            rdo.Select();
        }
    }
}