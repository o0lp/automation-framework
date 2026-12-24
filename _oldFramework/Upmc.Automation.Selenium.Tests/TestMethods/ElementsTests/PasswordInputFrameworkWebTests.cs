#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class PasswordInputTests : SeleniumBaseTest
{
    [TestMethod, Description("Can enter a new value for a password input")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PasswordInput, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanEnterNewPasswordValue()
    {
        var actual = string.Empty;
        var expected = Randomization.GenerateRandomPassword();

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LoginForm)
            .GetWebElement<PasswordInput>(out var password, By.Id("password"));
        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldBeEquivalentTo(actual, expected);
        return;
        void TestActions()
        {
            password.EnterNewPasswordValue(expected);
            actual = password.TextBoxValue;
        }
    }

    [TestMethod, Description("Can 'peek' the password value")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.PasswordInput, TestTrait.Regression, TestTrait.Selenium)]
    public void CanPeekPasswordValue()
    {
        var actual = string.Empty;
        var webIcon = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LoginForm)
            .GetWebElement<TextBox>(out var username, By.Id("username"))
            .GetWebElement<PasswordInput>(out var password, By.Id("password"))
            .FindWebElement<WebIcon>(By.CssSelector("i.fas.fa-eye"));
        var expected = password.TextBoxValue;

        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldBeEquivalentTo(actual, expected);
        return;
        void TestActions()
        {
            webIcon.ClickAndWaitForAnimation(false, FastTimeout);
            password.CopyToClipBoard();
            username.PasteValueFromClipboard();
            actual = username.TextBoxValue;
        }
    }
}