using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.WebDriver;

namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class FluentWaitTests : SeleniumBaseTest
{
    [TestMethod, Description("Can use FluentWaitBuilder to construct a FluentWait as a local delegate")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.FluentWaitBuilder, TestTrait.Selenium, TestTrait.PR)]
    public void FluentWaitBuilder()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.Id("reveal"))
            .ClickButton();

        const string testStep = "because FluentWait was not expected to cause an exception";
        var fluentWait = new FluentWait(SeleniumBaseInstance, ShortTimeout, FastTimeout, testStep);
        var condition = new Func<IWebDriver, bool>(_ => By.Id("revealed").ElementIsVisible(SeleniumBaseInstance));

        FluentActions.Invoking(() => fluentWait.Wait.Until(condition))
            .Should()
            .NotThrow(testStep);

        var actual = FrameworkTestsView
            .FindWebElementWhenVisible<ElementBase>(By.Id("revealed"))
            .SendKeys("Displayed")
            .DomProperty("value");

        Sa.ShouldBeEquivalentTo(actual, "Displayed");
    }

    [TestMethod, Description("FluentWaitBuilder to construct a local delegate")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.FluentWaitBuilder, TestTrait.Selenium, TestTrait.PR)]
    public void FluentWaitBuilderIgnoresExceptions()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.CssSelector("#reveal"))
            .Click();

        const string testStep = "because FluentWait was should not throw NoSuchElementException or WebDriverTimeoutException exceptions";
        var condition = new Func<IWebDriver, ElementBase>(_ => FrameworkTestsView.FindWebElement<ElementBase>(By.CssSelector("#no_such_id"), failIfNotFound: false));
        var fluentWait = new FluentWait(
            SeleniumBaseInstance,
            ShortTimeout,
            FastTimeout,
            testStep,
            ignoredExceptionTypes: [typeof(NoSuchElementException), typeof(WebDriverTimeoutException)]);

        FluentActions.Invoking(() => fluentWait.Wait.Until(condition))
            .Should()
            .NotThrow(testStep);

        var actual = FrameworkTestsView
            .FindWebElementWhenVisible<ElementBase>(By.Id("revealed"))
            .SendKeys("Displayed")
            .DomProperty("value");

        Sa.ShouldBeEquivalentTo(actual, "Displayed");
    }

    [TestMethod, Description("FluentWaitBuilder to construct a local delegate")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.FluentWaitBuilder, TestTrait.Selenium, TestTrait.PR)]
    public void FluentWaitBuilderThrowsException()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.Id("reveal"))
            .Click();

        const string testStep = "because FluentWait was expected to throw a WebDriverTimeoutException";
        var fluentWait = new FluentWait(SeleniumBaseInstance, ShortTimeout, FastTimeout, testStep);
        var condition = new Func<IWebDriver, bool>(_ => SeleniumBaseInstance.GetElements<ElementBase>(By.Id("no_such_id")).Any(e => e.Displayed));

        FluentActions.Invoking(() => fluentWait.Wait.Until(condition))
            .Should()
            .Throw<NoSuchElementException>(testStep);

        var actual = FrameworkTestsView
            .FindWebElementWhenVisible<ElementBase>(By.Id("revealed"))
            .SendKeys("Displayed")
            .DomProperty("value");

        Sa.ShouldBeEquivalentTo(actual, "Displayed");
    }
}