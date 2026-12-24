#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class PseudoElementTests : SeleniumBaseTest
{
    [TestMethod, Description("Can get background-image property value from ::after pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PseudoElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetPropertyValueFromAfterPseudoElement()
    {
        const string expected = "smiley.gif";
        const string locator = "h1";
        const string property = "background-image";
        const string pseudoElement = "after";
        var body = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements)
            .FindWebElement<ElementBase>(By.TagName("body"));

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property, body);

            Sa.ShouldContain(actual, expected);
        }
    }

    [TestMethod, Description("Can get background-image property value from ::before pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PseudoElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetPropertyValueFromBackdropPseudoElement()
    {
        const string color = "lightgreen";
        const string locator = "#myDialog";
        const string property = "background-color";
        const string pseudoElement = "backdrop";
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements)
            .FindWebElement<Button>(By.CssSelector("#dialogBtn"));

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {

            var clrStruct = Color.FromName(color);
            var expected = $"rgb({clrStruct.R}, {clrStruct.G}, {clrStruct.B})";

            button.ClickButton();
            By.CssSelector(locator).WaitForPseudoElement(SeleniumBaseInstance, pseudoElement);

            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property);

            Sa.ShouldContain(actual, expected);
        }
    }

    [TestMethod, Description("Can get background-image property value from ::before pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PseudoElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetPropertyValueFromBeforePseudoElement()
    {
        const string expected = "smiley.gif";
        const string locator = "h2";
        const string property = "background-image";
        const string pseudoElement = "before";
        var body = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements)
            .FindWebElement<ElementBase>(By.TagName("body"));

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property, body);

            Sa.ShouldContain(actual, expected);
        }
    }

    [TestMethod, Description("Can get color property value from ::first-letter pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PseudoElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetPropertyValueFromFirstLetterPseudoElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            const string color = "red";
            const string locator = "p.intro";
            const string property = "color";
            const string pseudoElement = "first-letter";

            By.CssSelector(locator).WaitForPseudoElement(SeleniumBaseInstance, pseudoElement);

            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property);
            var clrStruct = Color.FromName(color);
            var expected = $"rgb({clrStruct.R}, {clrStruct.G}, {clrStruct.B})";

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get color property value from ::first-line pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PseudoElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetPropertyValueFromFirstLinePseudoElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            const string color = "blue";
            const string locator = "p.intro";
            const string property = "color";
            const string pseudoElement = "first-line";

            By.CssSelector(locator).WaitForPseudoElement(SeleniumBaseInstance, pseudoElement);

            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property);
            var clrStruct = Color.FromName(color);
            var expected = $"rgb({clrStruct.R}, {clrStruct.G}, {clrStruct.B})";

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get color property value from ::marker pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PseudoElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetPropertyValueFromMarkerPseudoElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            const string color = "red";
            const string locator = "ul > li:nth-child(1)";
            const string property = "color";
            const string pseudoElement = "marker";
            var clrStruct = Color.FromName(color);
            var expected = $"rgb({clrStruct.R}, {clrStruct.G}, {clrStruct.B})";

            By.CssSelector(locator).WaitForPseudoElement(SeleniumBaseInstance, pseudoElement, property);
            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property);

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get color property value from ::placeholder pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PseudoElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetPropertyValueFromPlaceholderPseudoElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            const string color = "red";
            const string locator = "input[name=fname]";
            const string property = "color";
            const string pseudoElement = "placeholder";
            var clrStruct = Color.FromName(color);
            var expected = $"rgb({clrStruct.R}, {clrStruct.G}, {clrStruct.B})";

            By.CssSelector(locator).WaitForPseudoElement(SeleniumBaseInstance, pseudoElement, property);
            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property);

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get color property value from ::marker pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PseudoElements, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetPropertyValueFromSelectionPseudoElement()
    {
        const string background = "yellow";
        const string locator = "h4";
        const string property = "background";
        const string pseudoElement = "selection";
        var by = By.CssSelector(locator);
        var clrStruct = Color.FromName(background);
        var expected = $"rgb({clrStruct.R}, {clrStruct.G}, {clrStruct.B})";
        var header = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements)
            .FindWebElement<ElementBase>(by);

        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            header.HighlightOrUnHighlightElement();
            by.WaitForPseudoElement(SeleniumBaseInstance, pseudoElement, property);

            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property);

            Sa.ShouldContain(actual, expected);
        }
    }
}