#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class TopMenuNavigationTests : SeleniumBaseTest
{
    [TestMethod, Description("Can get a collection of hyperlinks from the navigation menu")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TopMenuNavigation, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetMenuHyperLinks()
    {
        IEnumerable<Hyperlink>? links = null;
        var topMenuNavigation = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.NavElement)
            .GetWebElements<Hyperlink>(out var elements, By.CssSelector("ul > li > a"))
            .FindWebElement<TopMenuNavigation>(By.CssSelector("nav"));

        Sa.ShouldNotThrowException(() => links = topMenuNavigation.GetMenuHyperLinks());
        Sa.ShouldNotBeNull(links!, "because the collection was not expected to be empty");

        var actual = links!.Select(l => l.LinkText).ToList();
        var expected = elements.Select(e => e.LinkText).ToList();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get node hyperlink from menu path")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.TopMenuNavigation, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetNodeFromMenuPath()
    {
        var menuPath = NavElementMenuPaths.GetAll().PickRandom();
        var topMenuNavigation = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.NavElement)
            .FindWebElement<TopMenuNavigation>(By.CssSelector("nav"));

        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            var actual = topMenuNavigation.GetNode(menuPath);
            var expected = menuPath.Segments[0];

            Sa.ShouldBeEquivalentTo(actual!.LinkText, expected);
        }
    }
}
