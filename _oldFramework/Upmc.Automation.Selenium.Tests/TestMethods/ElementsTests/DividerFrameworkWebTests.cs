using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class DividerTests : SeleniumBaseTest
{
    [TestMethod, Description("Can interact with a disabled element")]
    [TestCategory<TestTrait>(TestTrait.Divider, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanBeDisabledDivider()
    {
        var by = By.CssSelector("div.clickable");
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisablesElements)
            .FindWebElement<Divider>(by);

        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            divider.ExecuteJavascriptOnElement("return arguments[0].disabled = true;");
            divider.WaitUntilDisabled(SuperShortTimeout, UltraFastTimeout);
            Sa.ShouldBeTrue(FrameworkTestsView.FindWebElement<Divider>(by).Disabled);
        }
    }

    [TestMethod, Description("Can click on a clickable divider")]
    [TestCategory<TestTrait>(TestTrait.Divider, TestTrait.Elements, TestTrait.Framework, TestTrait.Regression)]
    public void CanClickOnDivider()
    {
        var fNameBy = By.CssSelector("#fname");
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisablesElements)
            .GetWebElement<Divider>(out var divider, By.CssSelector("div.clickable"))
            .GetWebElement<TextBox>(out var fName, By.CssSelector("#fname"));
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            divider.ClickDivider();
            fName.WaitUntilDisabled(SuperShortTimeout, UltraFastTimeout);
            Sa.ShouldBeTrue(fName.Disabled, $" because the TextBox located by \"{fNameBy.Criteria}\" should be disabled");
        }
    }

    [TestMethod, Description("Can instantiate an instance of a Divider element")]
    [TestCategory<TestTrait>(TestTrait.Divider, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void DividerCanHideWhenEmpty()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithHiddenElement);
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            var by = By.Id("box");
            var hidden = FrameworkTestsView.FindWebElement<Divider>(by).Hidden;

            Sa.ShouldBeTrue(hidden, $"because the hidden property of the element located by \"{by.Criteria}\" was {hidden} and should be true");
        }
    }
}