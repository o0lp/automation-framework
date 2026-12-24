using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ActionsTests;

[TestClass]
public sealed class CommandInteractionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Clear field to empty it from any previous data")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CommandInteractions, TestTrait.Framework, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanClearAndSetText()
    {
        const string email = "admin@localhost.dev";
        var emailInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<ElementBase>(By.Name("email_input"));

        emailInput.Clear();
        emailInput.SendKeys(email);
        Sa.ShouldBeEquivalentTo(emailInput.Value, email);
        emailInput.Clear();
        Sa.ShouldBeNullOrEmpty(emailInput.Value);
    }

    [TestMethod, Description("Clear field to empty it from any previous data")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CommandInteractions, TestTrait.Framework, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickButtons()
    {
        const string email = "admin@localhost.dev";
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .GetWebElement<ElementBase>(out var emailInput, By.Name("email_input"))
            .FindWebElement<ElementBase>(By.Name("submit_input"));
        var expected = emailInput.Value;

        FluentActions.Invoking(ClickActions)
            .Should()
            .NotThrow();

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.Name("email_input"))
            .Value;

        Sa.ShouldBeEquivalentTo(actual, expected);
        return;
        void ClickActions()
        {
            emailInput.Clear();
            emailInput.SendKeys(email);
            button.Click();
        }
    }

    [TestMethod, Description("Clear field to empty it from any previous data")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CommandInteractions, TestTrait.Framework, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickCheckboxes()
    {
        var checkInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Inputs)
            .FindWebElement<ElementBase>(By.Name("checkbox_input"));
        var current = checkInput.Selected;

        checkInput.Click();
        Sa.ShouldBeFalse(checkInput.Selected.Equals(current));
    }
}