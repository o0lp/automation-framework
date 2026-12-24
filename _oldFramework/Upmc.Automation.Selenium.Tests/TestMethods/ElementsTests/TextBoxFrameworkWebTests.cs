#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.InputSim;
// ReSharper disable UnusedMember.Global

namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class TextBoxTests : SeleniumBaseTest
{
    [TestMethod, Description("Can check if the value of the TextBox has been cleared")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckIsCleared()
    {
        var actual = false;
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();
        var value = GeneralExtensions.GetNewGuidAsString();

        textbox.SendKeys(value);
        textbox.ClearCurrentValue();
        FluentActions.Invoking(() => actual = textbox.IsCleared)
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual);
    }

    [TestMethod, Description("Can clear the current value of a TextBox element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanClearCurrentValue()
    {
        var actual = string.Empty;
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();
        var value = GeneralExtensions.GetNewGuidAsString();

        textbox.SendKeys(value);
        FluentActions.Invoking(() => actual = textbox.ClearCurrentValue().Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeNullOrEmpty(actual);
    }

    [TestMethod, Description("Can click on element then type the new value into a TextBox element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickAndTypeNewTextBoxValue()
    {
        var actual = string.Empty;
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();

        textbox.WrappedElement.SendKeys(expected);
        FluentActions.Invoking(() => actual = textbox.ClickAndTypeNewTextBoxValue(expected).Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can delete all of the current value of a TextBox element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanDeleteAll()
    {
        var actual = string.Empty;
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();
        var value = GeneralExtensions.GetNewGuidAsString();

        textbox.WrappedElement.SendKeys(value);
        FluentActions.Invoking(() => actual = textbox.DeleteAll().Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeNullOrEmpty(actual);
    }

    [TestMethod, Description("Can delete n number of characters from the left of a TextBox element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanDeleteNCharactersFromTheLeft()
    {
        var actual = string.Empty;
        var guid = GeneralExtensions.GetNewGuidAsString();
        var last = guid.Split(['-']).Select(x => "-" + x).Last();
        var n = last.Length;
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();
        var expected = guid.Replace(last, string.Empty);

        textbox.WrappedElement.SendKeys(guid);
        FluentActions.Invoking(() => actual = textbox.DeleteNCharactersFromTheLeft(n).Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can delete the current value of a TextBox element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanDeleteTextBoxValue()
    {
        var actual = string.Empty;
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();
        var value = GeneralExtensions.GetNewGuidAsString();

        textbox.WrappedElement.SendKeys(value);
        FluentActions.Invoking(() => actual = textbox.DeleteTextBoxValue().Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeNullOrEmpty(actual);
    }

    [TestMethod, Description("Can delete all text from the left all of the current value of a TextBox element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanDeleteTextFromTheLeft()
    {
        var actual = string.Empty;
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextInput)
            .FindWebElement<TextBox>(By.Id("textInput"));
        var value = RandomPhrases.GenerateLoremPhrase(2, 2, false, false);
        var expected = $"{value.Split().First()} ";

        textbox.WrappedElement.SendKeys(value);
        FluentActions.Invoking(() => actual = textbox.DeleteTextFromTheLeft().Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value was \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can enter a value in a TextBox element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanEnterTextBoxValue()
    {
        var actual = string.Empty;
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();

        FluentActions.Invoking(() => actual = textbox.EnterValue(expected).Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can set the value of a TextBox")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetTextBoxValue()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            textbox.SetTextBoxValue(expected);

            var actual = textbox.TextBoxValue;
            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can get the the value of a disabled element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetValueFromDisabledElement()
    {
        var fNameBy = By.CssSelector("#fname");
        var values = new RandomNames().GetRandomFullName().Split(" ");
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisablesElements)
            .GetWebElement<TextBox>(out var fName, fNameBy)
            .GetWebElement<TextBox>(out var lName, By.CssSelector("#lname"))
            .FindWebElement<Divider>(By.CssSelector("#clicker"));

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            fName.SetTextBoxValue(values.First());
            lName.SetTextBoxValue(values.Last());
            divider.ClickDivider();
            lName.WaitUntilDisabled();

            var actual = FrameworkTestsView
                .FindWebElement<TextBox>(fNameBy)
                .TextBoxValue;
            var expected = values.First();

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can paste a value from the clipboard to the TextBox")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium)]
    public void CanPasteValue()
    {
        TextBox? actual = null;
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();
        var expected = GeneralExtensions.GetNewGuidAsString();

        Win32Api.CopyValueToClipboard(expected);
        FluentActions.Invoking(() => actual = textbox.PasteValue())
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual!.Value, expected);
    }

    [TestMethod, Description("Can set the value of a TextBox")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetTextBoxValue()
    {
        var actual = string.Empty;
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type=text]"))
            .PickRandom();

        Sa.ShouldNotThrowException(() => actual = textbox.SetTextBoxValue(expected).Value);
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can set the value of a TextBox with typeahead capabilities")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetTextBoxValueForTypeAheadInput()
    {
        var actual = string.Empty;
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AutocompleteAttribute)
            .GetWebElement<TextBox>(out var textbox, By.Id("input_1"))
            .FindWebElements<TableCell>(By.CssSelector("#table_1 > tbody > tr > td:nth-child(1)"))
            .PickRandom()
            .Text;

        FluentActions.Invoking(() => actual = textbox.SetTextBoxValue(expected, true).Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can set the value of a TextBox")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetValue()
    {
        var actual = string.Empty;
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type='text']"))
            .PickRandom();
        var expected = GeneralExtensions.GetNewGuidAsString();

        FluentActions.Invoking(() => actual = textbox.SetValue(expected).Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can set the value of a TextBox")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TextBox, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetValueForTypeAheadInput()
    {
        var actual = string.Empty;
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AutocompleteAttribute)
            .GetWebElement<TextBox>(out var textbox, By.Id("input_1"))
            .FindWebElements<TableCell>(By.CssSelector("#table_1 > tbody > tr > td:nth-child(1)"))
            .PickRandom()
            .Text;

        FluentActions.Invoking(() => actual = textbox.SetValue(expected, true).Value)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected);
    }
}