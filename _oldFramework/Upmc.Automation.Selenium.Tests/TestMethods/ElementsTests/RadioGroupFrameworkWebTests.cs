#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.ObjectModel;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class RadioGroupTests : SeleniumBaseTest
{
    [TestMethod, Description("Can get a list of values for grouped radio input elements")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.RadioGroup, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetLabelValuesFromRadioGroup()
    {
        ReadOnlyCollection<string>? actual = null;
        var by = By.CssSelector("label[for]");
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.RadioButtons)
            .GetWebElement<RadioGroup>(out var rdoGroup, By.CssSelector("fieldset#group_1"))
            .FindWebElements<ElementBase>(by, rdoGroup)
            .Select(lbl => lbl.Text)
            .ToList();

        FluentActions.Invoking(() => actual = rdoGroup.Values(by))
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual!, expected);
    }

    [TestMethod, Description("Can select a grouped radio input element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.RadioGroup, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectButtonInRadioGroup()
    {
        var rdoButton = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.RadioButtons)
            .GetWebElement<RadioGroup>(out var rdoGroup, By.CssSelector("fieldset#group_1"))
            .FindWebElements<RadioButton>(By.CssSelector("input:not([checked])"))
            .PickRandom();
        var label = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector($"label[for='{rdoButton.Id}']"), rdoGroup)
            .Text;
        var findsBy = By.XPath($"//label[contains(.,'{label}')]/parent::*/input");

        FluentActions.Invoking(() => rdoGroup.Select(findsBy, label))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(rdoButton.Selected, $"because the radio element located by \"{findsBy.Criteria}\" was expected to be selected");
    }
}