#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class TextInputTests : SeleniumBaseTest
{
    [TestMethod, Description("Clear field to empty it from any previous data")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextInput, TestTrait.Selenium, TestTrait.PR)]
    public void CanClearAnElementField()
    {
        var emailInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<TextInput>(By.Name("email_input"));

        emailInput.Clear();
        Sa.ShouldBeNullOrEmpty(emailInput.Text);
    }

    [TestMethod, Description("Can click on element and enter a new value")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextInput, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickAndEnterNewValue()
    {
        TextInput? actual = null;
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<TextInput>(By.Id("placeholderText"));

        Sa.ShouldNotThrowException(() => actual = textInput.ClickAndEnterNewValue(expected));
        Sa.ShouldBeEquivalentTo(actual!.TextInputValue, expected);
    }

    [TestMethod, Description("Can enter text in an input element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.TextInput, TestTrait.Selenium, TestTrait.PR)]
    public void CanEnterTextInputValue()
    {
        const string expected = "admin@localhost.dev";
        var input = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<TextInput>(By.Name("email_input"));

        input.ClearCurrentValue();
        input.EnterValue(expected);
        Sa.ShouldBeEquivalentTo(input.TextBoxValue, expected);
    }

    [TestMethod, Description("Can enter a new value by script")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.TextInput, TestTrait.Selenium, TestTrait.PR)]
    public void CanEnterValueByScript()
    {
        TextInput? actual = null;
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<TextInput>(By.Id("myTextInput2"));

        Sa.ShouldNotThrowException(() => actual = textInput.EnterValueByScript(expected));
        Sa.ShouldBeEquivalentTo(actual!.TextInputValue, expected);
    }

    [TestMethod, Description("Can enter value by script for read-only input elements")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextInput, TestTrait.Selenium, TestTrait.PR)]
    public void CanEnterValueByScriptForReadOnlyElement()
    {
        TextInput? actual = null;
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<TextInput>(By.Id("readOnlyText"));

        Sa.ShouldNotThrowException(() => actual = textInput.EnterValueByScript(expected));
        Sa.ShouldBeEquivalentTo(actual!.TextInputValue, expected);
    }

    [TestMethod, Description("Can not click enter a new value of an element with the readonly attribute")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextInput, TestTrait.Selenium, TestTrait.PR)]
    public void CanNotClickAndEnterNewValueForReadOnlyElement()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<TextInput>(By.Id("readOnlyText"));

        Sa.ShouldThrowException<InvalidElementStateException>(() => textInput.ClickAndEnterNewValue(expected));
        Sa.ShouldNotBeEquivalentTo(textInput.TextInputValue, expected);
    }
}