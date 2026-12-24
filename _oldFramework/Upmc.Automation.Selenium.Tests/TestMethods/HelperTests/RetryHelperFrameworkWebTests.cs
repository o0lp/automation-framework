#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.HelperTests;

[TestClass]
public sealed class RetryHelperTests : SeleniumBaseTest
{
    [TestMethod, Description("Can retry an Action until")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RetryHelper, TestTrait.Selenium, TestTrait.PR)]
    public void Retry()
    {
        var body = SeleniumBaseInstance.GetElement<ElementBase>(By.CssSelector("body"));
        var action = new Func<bool>(() =>
        {
            var i = 0;
            var result = false;

            while (!result)
            {
                i++;

                if (i < 5)
                {
                    body.WaitForAnimation(SuperFastTimeout);
                    continue;
                }
                result = true;
            }

            return true;
        });

        Sa.ShouldNotThrowException(() => RetryHelper.Retry(action));
    }

    [TestMethod, Description("Can retry an Action until the specified condition is true")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RetryHelper, TestTrait.Selenium, TestTrait.PR)]
    public void RetryAction()
    {
        var by = By.Id("revealed");
        var expected = GeneralExtensions.GetNewGuidAsString(upperCase: true);

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.Id("second_button"))
            .ClickButton(doPageTransitionAction: true);
        FrameworkTestsView.GetWebElementWhenVisible<TextBox>(out var textBox, by);
        Sa.ShouldNotThrowException(RetryActions);
        return;
        void RetryActions()
        {
            var condition = new Func<bool>(() => FrameworkTestsView.FindWebElement<TextBox>(by).Value.HasValue(expected));
            RetryHelper.RetryAction(Operation, condition, 1);
        }
        void Operation() => textBox.SetTextBoxValue(expected);
    }

    [TestMethod, Description("Can retry an Action with exceptions")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RetryHelper, TestTrait.Selenium, TestTrait.PR)]
    public void RetryWithExceptions()
    {
        var action = new Func<bool>(() => By.Id("revealed").DoesElementExist(SeleniumBaseInstance));

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.Id("second_button"))
            .ClickButton();
        Sa.ShouldNotThrowException(() => RetryHelper.RetryWithExceptions(action, 5));
    }

    [TestMethod, Description("Can retry an Action with exceptions")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.RetryHelper, TestTrait.Selenium, TestTrait.PR)]
    public void RetryWithExceptionsGeneric()
    {
        var value = GeneralExtensions.GetNewGuidAsString();
        var action = new Func<bool>(() =>
        {
            var input = FrameworkTestsView.FindWebElement<ElementBase>(By.Id("revealed"));

            input.SendKeys(value);
            return !input.Value.IsNullOrEmpty();
        });

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.Id("second_button"))
            .ClickButton();
        Sa.ShouldNotThrowException(() => RetryHelper.RetryWithExceptions<NoSuchElementException>(action, 5));
    }
}