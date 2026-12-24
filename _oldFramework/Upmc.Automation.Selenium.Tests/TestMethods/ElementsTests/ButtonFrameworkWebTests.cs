#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class ButtonTests : SeleniumBaseTest
{
    [TestMethod, Description("Can interact with a disabled element")]
    [TestCategory<TestTrait>(TestTrait.Buttons, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanBeDisabledButton()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var by = By.CssSelector("#btn_1");
            var actual = FrameworkTestsView.FindWebElement<Divider>(by).Disabled;

            Sa.ShouldBeTrue(actual, $"because the disabled state of the element located by \"{by.Criteria}\" is {actual} and should be disabled!");
        }
    }

    [TestMethod, Description("Can click on an element")]
    [TestCategory<TestTrait>(TestTrait.Buttons, TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickButton()
    {
        Button? actual = null;
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<Button>(By.CssSelector("#myButton"));
        var expected = button.Style;

        FluentActions.Invoking(() => actual = button.ClickButton())
            .Should()
            .NotThrow();
        Sa.ShouldBeOfType(actual!, typeof(Button));
        Sa.ShouldNotBeEquivalentTo(actual!.Style, expected);
    }

    [TestMethod, Description("Can transition to a new page after calling ClickButton")]
    [TestCategory<TestTrait>(TestTrait.Buttons, TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanDoPageTransitionAfterClickingButton()
    {
        Button? actual = null;
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<Button>(By.CssSelector("input#submitButton"));

        FluentActions.Invoking(() => actual = button.ClickButton(doPageTransitionAction: true))
            .Should()
            .NotThrow();
        Sa.ShouldBeOfType(actual!, typeof(Button));
    }

    [TestMethod, Description("Can transition to a new page after calling ClickButton")]
    [TestCategory<TestTrait>(TestTrait.Buttons, TestTrait.Elements, TestTrait.Framework, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanOpenInANewTab()
    {
        Button? actual = null;
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<Button>(By.CssSelector("input#submitButton"));

        FluentActions.Invoking(() => actual = button.ClickButton(openNewTab: true))
            .Should()
            .NotThrow();
        Sa.ShouldBeOfType(actual!, typeof(Button));
    }

    [TestMethod, Description("Calling the Click method on a disabled should not throw an exception")]
    [TestCategory<TestTrait>(TestTrait.Buttons, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotThrowExceptionForClickOnDisabledButton()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton);
        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow("because the operation was not expected to cause a WebDriverTimeoutException");
        return;
        void Operation() => WebDriver.FindElements(By.CssSelector("form > #btn_1")).FirstOrDefault()?.Click();
    }

    [TestMethod, Description("Calling the ClickButton method on a disabled element throws an exception")]
    [TestCategory<TestTrait>(TestTrait.Buttons, TestTrait.Elements, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowTimeoutExceptionWhenCallingClickButtonMethodForDisabledButtons()
    {
        const string jScript = "return document.querySelector('#btn_1');";
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton)
            .GetWebElementFromScript<Button>(out var button, jScript);
        FluentActions.Invoking(() => button.ClickButton(timeout: SuperFastTimeout, pollInterval: UltraFastTimeout))
            .Should()
            .Throw<WebDriverTimeoutException>("because the operation was expected to cause a WebDriverTimeoutException");
    }
}