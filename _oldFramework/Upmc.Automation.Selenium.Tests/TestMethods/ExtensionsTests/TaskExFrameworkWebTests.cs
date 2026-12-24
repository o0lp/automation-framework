using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class TaskExTests : SeleniumBaseTest
{
    [TestMethod, Description("Can wait for the specified task")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.TaskEx, TestTrait.Selenium, TestTrait.PR)]
    [Timeout(TestTimeouts.ThreePointSevenFiveSeconds, CooperativeCancellation = true)]
    public void CanWaitFor()
    {
        var divBy = By.CssSelector("div.redbox");
        var testStep = $"because the element located by \"{divBy.Criteria}\" was expected to be visible";

        FrameworkTestsView
            .OpenSeleniumHqView(AvailablePageLinks.DynamicHtml)
            .GetWebElement<Button>(out var button, By.Id("adder"));
        button.ClickButton();
        _ = FluentActions.Invoking(() => TaskEx.WaitFor(Task, SuperFastTimeout.TimeoutToInt(), MediumShortTimeout.TimeoutToInt()).AsTaskResultAsync())
            .Should()
            .NotThrowAsync(testStep);
        Sa.ShouldBeTrue(divBy.ElementIsVisible(SeleniumBaseInstance, ShortTimeout, SuperFastTimeout), testStep);
        return;
        bool Task() => divBy.ElementIsVisible(SeleniumBaseInstance, ShortTimeout, SuperFastTimeout);
    }

    [TestMethod, Description("Can wait for the specified task asynchronously")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.TaskEx, TestTrait.Selenium, TestTrait.PR)]
    [Timeout(TestTimeouts.ThreePointSevenFiveSeconds, CooperativeCancellation = true)]
    public void CanWaitForCustomTaskAsync()
    {
        var divBy = By.CssSelector("div.redbox");
        var testStep = $"because the element located by \"{divBy.Criteria}\" was expected to be visible";

        FrameworkTestsView
            .OpenSeleniumHqView(AvailablePageLinks.DynamicHtml)
            .GetWebElement<Button>(out var button, By.Id("adder"));
        button.ClickButton();
        _ = FluentActions.Invoking(() => TaskEx.WaitUntil(Task, FastTimeout.TimeoutToInt(), MediumShortTimeout.TimeoutToInt()).AsTaskResultAsync())
            .Should()
            .NotThrowAsync(testStep);
        Sa.ShouldBeTrue(divBy.ElementIsVisible(SeleniumBaseInstance, ShortTimeout, SuperFastTimeout), testStep);
        return;
        bool Task()
        {
            SuperFastTimeout.WaitForCustomTaskAsync().AsTaskResultAsync();
            return divBy.ElementExists(SeleniumBaseInstance);
        }
    }

    [TestMethod, Description("Can wait until the specified task has completed")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.TaskEx, TestTrait.Selenium, TestTrait.PR)]
    [Timeout(TestTimeouts.ThreePointSevenFiveSeconds, CooperativeCancellation = true)]
    public void CanWaitUntil()
    {
        var divBy = By.CssSelector("div.redbox");
        var testStep = $"because the element located by \"{divBy.Criteria}\" was expected to be visible";

        FrameworkTestsView
            .OpenSeleniumHqView(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.Id("adder"))
            .ClickButton();
        _ = FluentActions.Invoking(() => TaskEx.WaitUntil(Task, FastTimeout.TimeoutToInt(), MediumShortTimeout.TimeoutToInt()).AsTaskResultAsync())
            .Should()
            .NotThrowAsync(testStep);
        Sa.ShouldBeTrue(divBy.ElementIsVisible(SeleniumBaseInstance, ShortTimeout, SuperFastTimeout), testStep);
        return;
        bool Task() => divBy.ElementExists(SeleniumBaseInstance);
    }

    [TestMethod, Description("Can wait until the specified condition has been met")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.TaskEx, TestTrait.Selenium, TestTrait.PR)]
    [Timeout(TestTimeouts.ThreePointSevenFiveSeconds, CooperativeCancellation = true)]
    public void CanWaitUntilConditionMet()
    {
        var divBy = By.CssSelector("div.redbox");
        var testStep = $"because the element located by \"{divBy.Criteria}\" was expected to be visible";

        FrameworkTestsView
            .OpenSeleniumHqView(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.Id("adder"))
            .ClickButton();
        _ = FluentActions.Invoking(() =>
            {
                using var cts = new CancellationTokenSource();
                return TaskEx.WaitUntilConditionMet(Task, cts, FastTimeout.TimeoutToInt(), MediumShortTimeout.TimeoutToInt());
            })
            .Should()
            .NotThrowAsync(testStep);
        Sa.ShouldBeTrue(divBy.ElementIsVisible(SeleniumBaseInstance, ShortTimeout, SuperFastTimeout), testStep);
        return;
        bool Task() => divBy.ElementExists(SeleniumBaseInstance);
    }

    [TestMethod, Description("Can wait until the specified task completes")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.TaskEx, TestTrait.Selenium, TestTrait.PR)]
    [Timeout(TestTimeouts.ThreePointSevenFiveSeconds, CooperativeCancellation = true)]
    public void CanWaitUntilTaskCompletes()
    {
        var divBy = By.CssSelector("div.redbox");
        var testStep = $"because the element located by \"{divBy.Criteria}\" was expected to be visible";

        FrameworkTestsView
            .OpenSeleniumHqView(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.Id("adder"))
            .ClickButton();
        _ = FluentActions.Invoking(() =>
            {
                using var cts = new CancellationTokenSource();
                return TaskEx.WaitUntilTaskCompletes(Task, cts, FastTimeout.TimeoutToInt(), MediumShortTimeout.TimeoutToInt());
            })
            .Should()
            .NotThrowAsync(testStep);
        Sa.ShouldBeTrue(divBy.ElementIsVisible(SeleniumBaseInstance, ShortTimeout, SuperFastTimeout), testStep);
        return;
        bool Task() => divBy.ElementExists(SeleniumBaseInstance);
    }

    [TestMethod, Description("Can wait while the specified task completes")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.TaskEx, TestTrait.Selenium, TestTrait.PR)]
    [Timeout(TestTimeouts.ThreePointSevenFiveSeconds, CooperativeCancellation = true)]
    public void CanWaitWhile()
    {
        var divBy = By.CssSelector("div.redbox");
        var testStep = $"because the element located by \"{divBy.Criteria}\" was expected to be visible";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.Id("first_button"))
            .ClickButton();
        _ = FluentActions.Invoking(() => TaskEx.WaitWhile(Task, SuperFastTimeout.TimeoutToInt(), MediumShortTimeout.TimeoutToInt()))
            .Should()
            .NotThrowAsync(testStep);
        Sa.ShouldBeTrue(divBy.ElementIsVisible(SeleniumBaseInstance, ShortTimeout, SuperFastTimeout), testStep);
        return;
        bool Task() => divBy.ElementExists(SeleniumBaseInstance);
    }
}