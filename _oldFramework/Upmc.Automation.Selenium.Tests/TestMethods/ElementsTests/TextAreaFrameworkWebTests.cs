#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class TextAreaTests : SeleniumBaseTest
{
    [TestMethod, Description("Can append a new value to a TextArea element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextArea, TestTrait.Selenium, TestTrait.PR)]
    public void CanAppendTextAreaValue()
    {
        var actual = string.Empty;
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textArea = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .FindWebElement<TextArea>(By.CssSelector("#story"));

        Sa.ShouldNotThrowException(() => actual = textArea.AppendTextAreaValue(expected).Value);
        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can clear the contents of a TextArea element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextArea, TestTrait.Selenium, TestTrait.PR)]
    public void CanClearTextAreaValue()
    {
        var actual = string.Empty;
        var textArea = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .FindWebElement<TextArea>(By.CssSelector("#story"));

        FluentActions.Invoking(() => actual = textArea.ClearTextAreaValue().Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeNullOrEmpty(actual);
    }

    [TestMethod, Description("Can delete the contents of a TextArea element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextArea, TestTrait.Selenium, TestTrait.PR)]
    public void CanDeleteTextAreaValue()
    {
        var actual = string.Empty;
        var textArea = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .FindWebElement<TextArea>(By.CssSelector("#story"));
        var value = GeneralExtensions.GetNewGuidAsString();

        textArea.SetTextAreaValue(value);
        Sa.ShouldNotThrowException(() => actual = textArea.DeleteTextAreaValue().Value);
        Sa.ShouldBeNullOrEmpty(actual);
    }

    [TestMethod, Description("Can get the value from a disabled TextArea element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextArea, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetValueFromDisabledTextAreaElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .GetWebElement<TextArea>(out var textArea, By.CssSelector("#story"));
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            var expected = textArea.Value;

            textArea.ExecuteJavascriptOnElement("return arguments[0].disabled = true;");
            textArea.WaitUntilDisabled(SuperShortTimeout, UltraFastTimeout);
            Sa.ShouldBe(textArea.Value, expected);
        }
    }

    [TestMethod, Description("Can set the value of a TextArea element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.TextArea, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetTextAreaValue()
    {
        var textArea = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .FindWebElement<TextArea>(By.CssSelector("#story"));
        var expected = GeneralExtensions.GetNewGuidAsString();

        Sa.ShouldNotThrowException(SetTextAreaValueActions);
        return;
        void SetTextAreaValueActions()
        {
            var actual = textArea.SetTextAreaValue(expected).Value;

            Sa.ShouldBeEquivalentTo(actual!, expected);
        }
    }

    [TestMethod, Description("Can set the value of a TextArea element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.TextArea, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetTextAreaValueByScript()
    {
        var actual = string.Empty;
        var textArea = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .FindWebElement<TextArea>(By.CssSelector("#story"));
        var expected = GeneralExtensions.GetNewGuidAsString();

        Sa.ShouldNotThrowException(() => actual = textArea.SetTextAreaValueByScript(expected).Value);
        Sa.ShouldBeEquivalentTo(actual, expected);
    }
}