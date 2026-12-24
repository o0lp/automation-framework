#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class ListItemTests : SeleniumBaseTest
{
    [TestMethod, Description("Can click on a context menu in a list item")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.ListItem, TestTrait.Selenium, TestTrait.PR)]
    public void ClickContextMenu()
    {
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.NavigationMenuWithSubmenus)
            .FindWebElement<Hyperlink>(By.CssSelector("nav > ul > li > a[href='#forms']"))
            .GetParentElement<ListItem>()
            .MouseOver();
        var hyperlink = FrameworkTestsView
            .FindWebElement<Hyperlink>(By.CssSelector("a[href*='loginForm.html']"), parent);

        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var expected = hyperlink.Href.Split("../").Last();
            var nestedListItem = hyperlink.GetParentElement<ListItem>();

            nestedListItem.MouseOver();
            nestedListItem.ClickContextMenu();
            SeleniumBaseInstance.WaitFor(d => d.Url.HasValue(expected), ShortTimeout, UltraFastTimeout);

            var actual = FrameworkTestsView.GetCurrentUrl;
            var testStep = $"because the actual url ends with \"{actual}\" and was expected to end with \"{expected}\"";

            Sa.ShouldContainEquivalentOf(actual, expected, testStep);
        }
    }

    [TestMethod, Description("Can click on a list item")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.ListItem, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void ClickOnListItem()
    {
        var listItem = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.NavigationMenu)
            .RetrieveCurrentUrl(out var current)
            .FindWebElements<ListItem>(By.CssSelector("ul > li"))
            .PickRandom();
        var expected = listItem.Text;

        FluentActions.Invoking(() => listItem.ClickOnListItem())
            .Should()
            .NotThrow();
        TaskEx.WaitFor(Task, SuperFastTimeout.TimeoutToInt(), SuperShortTimeout.TimeoutToInt()).AsTaskResultAsync();

        var actual = FrameworkTestsView.GetCurrentUrl.Split("#").Last();
        var testStep = $"because the actual url ends with \"{actual}\" and was expected to end with \"{expected}\"";

        Sa.ShouldContainEquivalentOf(actual, expected, testStep);
        return;
        bool Task() => WebDriver.Url.HasValue(expected);
    }
}