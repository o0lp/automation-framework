#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.Tests.TestEnumerations;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class HyperlinksTests : SeleniumBaseTest
{
    [TestMethod, Description("Can click on an element and follow it")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Hyperlinks, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void ClickLink()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("tr > td > a#myLink1"));
        FluentActions.Invoking(() => hyperlink.ClickLink(true))
            .Should()
            .NotThrow();

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.AvailablePagesIndex.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can click on link and follow it")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Hyperlinks, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void ClickOnLink()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<Hyperlink>(By.CssSelector("tr > td > a#myLink1"));

        FluentActions.Invoking(() => hyperlink.ClickOnLink(true))
            .Should()
            .NotThrow();

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.AvailablePagesIndex.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can click on link that opens in a new tab")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Hyperlinks, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void ClickOnLinkThatOpensInNewTab()
    {
        List<string>? actual = null;
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Hyperlink>(out var hyperlink, By.LinkText(AvailablePageLinks.CloseableWindow.RelativePath))
            .GetListOfWindowHandles
            .ToList();

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow();
        Sa.ShouldNotBeSameAs(
                actual!,
                expected,
                $"the actual collection of browser handles {string.Join(", ", actual!)} was not expected to be \"{string.Join(", ", expected)}\"");
        return;
        void Operation()
        {
            hyperlink.ClickOnLink(selectNewTab: true);
            actual = [.. FrameworkTestsView.GetListOfWindowHandles];
        }
    }

    [TestMethod, Description("Can ctrl click on link to open page in a new tab")]
    [TestProperty(TestProperties.OpenPdfExternally, TestPropertiesValues.False)]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Hyperlinks, TestTrait.Selenium, TestTrait.PR)]
    public void ControlClickOnLinkToOpenInNewTab()
    {
        var by = By.CssSelector("tr:first-child > td:first-child > a");
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Hyperlink>(out var hyperlink, by)
            .GetListOfWindowHandles
            .ToList();

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow();
        return;
        void Operation()
        {
            hyperlink.ControlClickOnLinkToOpenInNewTab();

            var actual = FrameworkTestsView.GetListOfWindowHandles.ToList();
            var assertion = $"the actual collection of browser handles {string.Join(", ", actual)} should not be the same as \"{string.Join(", ", expected)}\"";

            Sa.ShouldNotBeSameAs(actual, expected, assertion);
        }
    }

    [TestMethod, Description("Can get href property for the element under test")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Hyperlinks, TestTrait.Selenium, TestTrait.PR)]
    public void Href()
    {
        var actual = string.Empty;
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElements<Hyperlink>(By.CssSelector("td > a"))
            .PickRandom();
        var expected = hyperlink.MappedElement.GetDomAttribute("href");

        FluentActions.Invoking(() => actual = hyperlink.Href)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected!);
    }

    [TestMethod, Description("Can move the mouse over an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Hyperlinks, TestTrait.Selenium, TestTrait.PR)]
    public void MouseOverLink()
    {
        Hyperlink? actual = null;
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElements<Hyperlink>(By.CssSelector("td > a"))
            .PickRandom();

        FluentActions.Invoking(() => actual = hyperlink.MouseOverLink())
            .Should()
            .NotThrow();
        Sa.ShouldBeOfType(actual!, typeof(Hyperlink));
    }

    [TestMethod, Description("Can move the mouse over an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Hyperlinks, TestTrait.Selenium, TestTrait.PR)]
    public void LinkText()
    {
        var actual = string.Empty;
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElements<Hyperlink>(By.CssSelector("td > a"))
            .PickRandom();
        var expected = hyperlink.WrappedElement.Text;

        FluentActions.Invoking(() => actual = hyperlink.LinkText)
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can shift click on link to open in a new window")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.Hyperlinks, TestTrait.Selenium, TestTrait.PR)]
    public void OpenLinkInNewWindow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("tr > td > a#myLink1"));
        FluentActions.Invoking(() => hyperlink.OpenLinkInNewWindow())
            .Should()
            .NotThrow();

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.AvailablePagesIndex.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }
}