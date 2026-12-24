#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class WebIconTests : SeleniumBaseTest
{
    [TestMethod, Description("Can click on a web icon")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebIcon, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickWebIcon()
    {
        var actual = string.Empty;
        var webIcon = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.IconButtons)
            .FindWebElement<WebIcon>(By.Id("fa-thumbs-1"));
        var expected = webIcon.ClassAttribute;

        Sa.ShouldNotThrowException(() => actual = webIcon.ClickWebIcon().ClassAttribute);
        Sa.ShouldNotBeEquivalentTo(actual, expected);
    }
}