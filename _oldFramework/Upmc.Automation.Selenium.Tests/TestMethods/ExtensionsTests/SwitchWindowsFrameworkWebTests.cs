using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class SwitchWindowsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can switch to the first (initial) browser tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SwitchWindows, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToSwitchToFirstWindow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector("a"))
            .OpenHyperlinkInNewTab<FrameworkTestsView>(link);
        FluentActions
            .Invoking(WebDriver.SwitchToFirstWindow)
            .Should()
            .NotThrow<Exception>("was expected to switch to the first (initial windows");
    }

    [TestMethod, Description("Can switch to a new browser tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SwitchWindows, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToSwitchToNewWindow()
    {
        var by = AvailablePageLinks.Clicks.Locator;
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"))
            .WrappedElement;

        new Actions(WebDriver)
            .MoveToElement(wrappedElement)
            .KeyDown(modifier)
            .Click(wrappedElement)
            .KeyUp(modifier)
            .Build()
            .Perform();
        Sa.ShouldNotThrowException<Exception>(() => WebDriver.SwitchToNewWindow(), "was expected to switch to the new browser tab");
        Sa.ShouldBeTrue(by.ElementIsVisible(SeleniumBaseInstance), $"because the element located by \"{by.Criteria}\" should be visible");
    }

    [TestMethod, Description("Can switch to a browser tab by name")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SwitchWindows, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToSwitchToWindowByName()
    {
        var by = AvailablePageLinks.Clicks.Locator;
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickRtl)
            .RetrieveListOfWindowHandles(out var handles)
            .FindWebElements<Hyperlink>(By.TagName("a"))
            .PickRandom()
            .WrappedElement;
        var window = ControlAction();

        Sa.ShouldNotThrowException(() => WebDriver.SwitchToWindowByName(window));
        Sa.ShouldBeVisible(by);
        return;
        string ControlAction()
        {
            new Actions(WebDriver)
                .MoveToElement(wrappedElement)
                .KeyDown(modifier)
                .Click(wrappedElement)
                .KeyUp(modifier)
                .Build()
                .Perform();
            return FrameworkTestsView.GetListOfWindowHandles.Except(handles).First();
        }
    }

    [TestMethod, Description("Can switch to a browser tab by url")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SwitchWindows, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToSwitchToWindowContainingUrl()
    {
        var actual = string.Empty;

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector($"a[href*='{AvailablePageLinks.ClickRtl.RelativePath}'"))
            .RetrieveCurrentUrl(out var expected)
            .OpenHyperlinkInNewTab<FrameworkTestsView>(link);
        Sa.ShouldNotThrowException<Exception>(TestActions, $"was expected to switch to the new browser tab with url \"{expected}\"");
        Sa.ShouldBeEquivalentTo(actual, expected);
        return;
        void TestActions() => actual = WebDriver.SwitchToWindowContainingUrl(expected).Url;
    }

    [TestMethod, Description("Can switch to a browser tab by title")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SwitchWindows, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToSwitchToWindowWithTitle()
    {
        const string title = "Available Pages Table";
        var actual = string.Empty;
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .RetrieveWebPageTitle(out var expected)
            .FindWebElement<Hyperlink>(By.LinkText(AvailablePageLinks.AvailablePagesTable.RelativePath))
            .WrappedElement;

        new Actions(WebDriver)
            .MoveToElement(wrappedElement)
            .KeyDown(modifier)
            .Click(wrappedElement)
            .KeyUp(modifier)
            .Build()
            .Perform();
        Sa.ShouldNotThrowException(() => actual = WebDriver.SwitchToWindowWithTitle(title).Title);
        Sa.ShouldNotBeEquivalentTo(actual, expected);
    }
}