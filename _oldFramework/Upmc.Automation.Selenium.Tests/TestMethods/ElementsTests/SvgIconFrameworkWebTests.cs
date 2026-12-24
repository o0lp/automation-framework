#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class SvgIconTests : SeleniumBaseTest
{
    [TestMethod, Description("Can select (check/uncheck RadioButton element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.SvgIcon, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickSvgIcon()
    {
        try
        {
            var svgIcon = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.ScalableVectorGraphics)
                .FindWebElement<SvgIcon>(By.CssSelector("div > span > svg"));

            FluentActions.Invoking(() => svgIcon.ClickSvgIcon())
                .Should()
                .NotThrow();
            Sa.ShouldBeTrue(SeleniumBaseInstance.AlertIsVisible());
        } finally
        {
            SeleniumBaseInstance.GetVisibleAlert()?.CloseBrowserAlert();
        }
    }
}