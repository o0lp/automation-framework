using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class WebElementTests : SeleniumBaseTest
{
    [TestMethod, Description("Can check if an element is displayed")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckIfElementIsDisplayed()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<ElementBase>(out var element, By.Id("first_button"));
        Sa.ShouldBeTrue(element.Displayed);
    }

    [TestMethod, Description("Can check if an element is enabled")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckIfElementIsEnabled()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<ElementBase>(out var element, By.Id("first_button"));
        Sa.ShouldBeTrue(element.Enabled);
    }

    [TestMethod, Description("Can check if an element is selected")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckIfElementIsSelected()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<ElementBase>(out var element, By.Name("checkbox_input"));
        Sa.ShouldBeTrue(element.Selected);
    }

    [TestMethod, Description("Can get an elements tag name")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetElementTagName()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<ElementBase>(out var button, By.Id("first_button"));
        Sa.ShouldBeEquivalentTo(button.TagName, "button");
    }

    [TestMethod, Description("Can get Css values for an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetCssValue()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<ElementBase>(out var button, By.Name("color_input"));
        Sa.ShouldBeEquivalentTo(button.CssValue("font-size"), "13.3333px");
    }

    [TestMethod, Description("Can get an elements location and size properties")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetLocation()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<ElementBase>(out var button, By.Id("first_button"));
        Sa.ShouldNotBeNull(button.Location.X);     //Gets Location
    }

    [TestMethod, Description("Can get an elements location and size properties")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetSize()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<ElementBase>(out var button, By.Id("first_button"));
        Sa.ShouldNotBeNull(button.Size.Height);    //Gets Size
    }

    [TestMethod, Description("Can get text of an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetTextValue()
    {
        var actual = string.Empty;
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElements<ElementBase>(By.TagName("h2"))
            .PickRandom();
        var expected = element.WrappedElement.Text.Trim();

        Sa.ShouldNotThrowException(() => actual = element.Text);
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("ClickActions on element and check that element is selected")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void ClickElementAndCheckIfElementIsSelected()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTest)
            .FindWebElement<Checkbox>(By.CssSelector("#checkbox1"));

        for (var i = 0; i < 2; i++)
        {
            if (i is 0)
            {
                element.Select();
                Sa.ShouldBeTrue(element.Selected, "the element was expected to be checked!");
            } else
            {
                element.Select(false);
                Sa.ShouldBeFalse(element.Selected, "the element was not expected to be checked!");
            }
        }
    }

    [TestMethod, Description("Element implements IWrapsDriver interface")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void ImplementsIWrapsDriver()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTest)
            .FindWebElement<Divider>(By.CssSelector("#containsSomeDiv"))
            .WrappedElement;

        Sa.ShouldBeAssignableTo<IWrapsDriver>(actual);
    }

    [TestMethod, Description("Element implements IWrapsElement interface")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void ImplementsIWrapsElement()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTest)
            .FindWebElement<Divider>(By.CssSelector("#containsSomeDiv"))
            .WrappedElement;

        Sa.ShouldBeAssignableTo<IWrapsDriver>(actual);
    }

    [TestMethod, Description("Should throw an exception when no such element is found")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowExceptionForNonExistentElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTest);
        Sa.ShouldThrowException<NoSuchElementException>(() =>
                FrameworkTestsView.FindWebElement<ElementBase>(By.CssSelector("#doesnotexist")),
            "because the operation was expected to cause an NoSuchElementException");
    }

    [TestMethod, Description("Test element interactions")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebElements, TestTrait.Selenium, TestTrait.PR)]
    public void TestInteractionCommands()
    {
        var expected = Randomization.GenerateRandomEmailAddress();
        var emailTextInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<Checkbox>(out var checkbox, By.Name("checkbox_input"))
            .FindWebElement<TextBox>(By.Name("email_input"));
        var expectedValueAttribute = emailTextInput.ValueAttribute;

        Sa.ShouldNotThrowException(CheckboxActions);
        Sa.ShouldNotThrowException(InputActions);
        return;
        void InputActions()
        {
            var actual = emailTextInput.SetTextBoxValue(expected).TextBoxValue;
            var actualValueAttribute = emailTextInput.SetTextBoxValue(expected).ValueAttribute;

            Sa.ShouldBe(actual, expected);
            Sa.ShouldBe(actualValueAttribute, expectedValueAttribute);
        }
        void CheckboxActions()
        {
            checkbox.Click(); // ClickActions on the element 
            Sa.ShouldBeFalse(checkbox.Selected); //Verify
        }
    }
}
