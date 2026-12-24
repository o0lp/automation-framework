using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class WebLocatorExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can check that an element exists")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void DoesElementExist()
    {
        var actual = true;
        var by = By.CssSelector("a");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => actual = by.DoesElementExist(SeleniumBaseInstance))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria}\" was expected to exist");
    }

    [TestMethod, Description("Can check that an element does not exist")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementDoesNotExist()
    {
        var actual = true;
        var by = By.CssSelector("div.no_such_element");

        FluentActions.Invoking(() => actual = by.ElementDoesNotExist(SeleniumBaseInstance))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria}\" was not expected to exist");
    }

    [TestMethod, Description("Can check that an element exists")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExists()
    {
        var actual = false;
        var by = By.Id("first_button");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => actual = by.DoesElementExist(SeleniumBaseInstance))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria}\" was expected to exist");
    }

    [TestMethod, Description("Can use RelativeBy Above to search for and verify an element exists above an element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsAboveElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.RelativeLocators);
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;

        void TestActions()
        {
            var by = RelativeBy.WithLocator(By.CssSelector("p")).Above(By.CssSelector("p#mid"));
            var actual = by.DoesElementExist(SeleniumBaseInstance);
            Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria}\" was expected to exist");
        }
    }

    [TestMethod, Description("Can check that an element exists as a child of web control")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsAsChild()
    {
        var actual = false;
        var by = By.CssSelector("input#cb_input");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Divider>(By.CssSelector("div"));

        FluentActions.Invoking(() => actual = by.ElementExists(SeleniumBaseInstance, parent))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria}\" was expected to exist as a child of the specified parent element");
    }

    [TestMethod, Description("Can check that an element exists as a child of an IWebElement")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsAsChildOfIWebElement()
    {
        var actual = false;
        var by = By.CssSelector("input#cb_input");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Divider>(By.CssSelector("div"))
            .WrappedElement;

        FluentActions.Invoking(() => actual = by.ElementExists(SeleniumBaseInstance, parent))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria}\" was expected to exist as a child of the specified parent element");
    }

    [TestMethod, Description("Can use RelativeBy Above to search for and verify an element exists below an element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsBelowElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.RelativeLocators);
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;

        void TestActions()
        {
            var relativeBy = RelativeBy.WithLocator(By.XPath("//div[2]")).Below(By.XPath("//div[1]"));
            var actual = relativeBy.DoesElementExist(SeleniumBaseInstance);

            Sa.ShouldBeTrue(actual, $"the element located by \"{relativeBy.Criteria}\" was expected to exist");
        }
    }

    [TestMethod, Description("Can use RelativeBy Above to search for and verify an element right of an element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsByChainingRelativeLocators()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.RelativeLocators);
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var paraBy = By.CssSelector("p");
            var rectBy = By.CssSelector("#rect1");
            var tableBy = By.CssSelector("p > table");
            var relativeBy = RelativeBy.WithLocator(paraBy).Above(tableBy).Above(rectBy);
            var actual = relativeBy.DoesElementExist(SeleniumBaseInstance);
            var assertion = new StringBuilder()
                .Append($"the element located by \"{paraBy.Criteria}\", ")
                .Append($"and is above element located by \"{tableBy}\", ")
                .Append($"which is above the element located by \"{relativeBy}\" was expected to exist!")
                .ToString();

            Sa.ShouldBeTrue(actual, assertion);
        }
    }

    [TestMethod, Description("Can use RelativeBy Above to search for and verify an element exists left of an element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsLeftOfElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage);
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var relativeBy = RelativeBy.WithLocator(By.XPath("//form[1]/button")).LeftOf(By.XPath("//form[1]/button[2]"));
            var actual = relativeBy.DoesElementExist(SeleniumBaseInstance);

            Sa.ShouldBeTrue(actual, $"the element located by \"{relativeBy.Criteria}\" was expected to exist");
        }
    }

    [TestMethod, Description("Can use RelativeBy Above to search for and verify an element exists near an element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsNearElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.RelativeLocators);
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var by = By.TagName("p");
            var nearBy = By.CssSelector("p > table");
            var relativeBy = RelativeBy.WithLocator(by).Near(nearBy);
            var actual = relativeBy.DoesElementExist(SeleniumBaseInstance);

            Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria}\" near \"{nearBy.Criteria}\" was expected to exist");
        }
    }

    [TestMethod, Description("Can use RelativeBy Above to search for and verify an element right of an element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsRightOfElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage);
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var relativeBy = RelativeBy.WithLocator(By.XPath("//form[1]/button")).RightOf(By.XPath("//form[1]/button[1]"));
            var actual = relativeBy.DoesElementExist(SeleniumBaseInstance);

            Sa.ShouldBeTrue(actual, $"the element located by \"{relativeBy.Criteria}\" was expected to exist");
        }
    }

    [TestMethod, Description("Can check that an element is blocked")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsBlocked()
    {
        var actual = false;
        var by = By.Id("first_span");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => actual = by.ElementIsBlocked(SeleniumBaseInstance))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"because the element located by \"{by.Criteria}\" was expected to be blocked");
    }

    [TestMethod, Description("Can check that an element is enabled")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsEnabledSimple()
    {
        var actual = false;
        var by = By.CssSelector("a");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => actual = by.ElementIsEnabled(SeleniumBaseInstance))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria}\" was expected to be enabled");
    }

    [TestMethod, Description("Can check that an element is hidden")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsHidden()
    {
        var actual = false;
        var by = By.CssSelector("div#box");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => actual = by.ElementIsHidden(SeleniumBaseInstance))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element with css locator \"{by.Criteria}\" was expected to be hidden");
    }

    [TestMethod, Description("Can check if an element is not visible")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsNotVisible()
    {
        var actual = false;
        var by = By.Id("box");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => actual = by.ElementIsNotVisible(SeleniumBaseInstance, ShortTimeout, SuperFastTimeout))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element with css locator \"{by.Criteria}\" was not expected to be visible");
    }

    [TestMethod, Description("Can check if an element is visible")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisibleSimple()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => By.Id("first_button").ElementIsVisible(SeleniumBaseInstance, SuperShortTimeout, SuperFastTimeout))
            .Should()
            .NotThrow();
    }

    [TestMethod, Description("Can check that a child of an element is visible")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisibleAsChild()
    {
        var actual = false;
        var childBy = By.Id("first_button");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<ElementBase>(By.Id("first_div"));

        FluentActions.Invoking(() => actual = childBy.ElementIsVisible(SeleniumBaseInstance, parent))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by \"{childBy.Criteria}\" was expected to be visible as a child of parent element");
    }

    [TestMethod, Description("Can check that a child of parent IWebElement element is visible")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisibleAsChildOfIWebElement()
    {
        var actual = false;
        var childBy = By.Id("first_button");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<ElementBase>(By.CssSelector("div#first_div"))
            .WrappedElement;

        FluentActions.Invoking(() => actual = childBy.ElementIsVisible(SeleniumBaseInstance, parent))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by \"{childBy.Criteria}\" was expected to be visible as a child of parent element");
    }

    [TestMethod, Description("Can check that an element no longer exists")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void ElementNoLongerExists()
    {
        var actual = false;
        var by = By.CssSelector("a#first_link");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(by)
            .ClickLink(true);
        FluentActions.Invoking(() => actual = by.ElementNoLongerExists(SeleniumBaseInstance))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"because the element located by \"{by.Criteria}\" was expected to no longer exist");
    }

    [TestMethod, Description("Can wait for a pseudo element to exist in the DOM")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForPseudoElementToExist()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements);
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            const string pseudoElement = "after";
            var by = By.TagName("h1");

            this.WriteEvent(LogEventType.Information, $"the pseudo element located by \"{by.Criteria}\" was expected to be visible!");
            by.WaitForPseudoElement(SeleniumBaseInstance, pseudoElement);
        }
    }

    [TestMethod, Description("Can wait for visibility of all elements of specified locator")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForVisibilityOfAllElements()
    {
        var by = By.CssSelector("ul > li > a");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"))
            .ClickLink();
        FluentActions.Invoking(() => by.WaitForVisibilityOfAllElements(SeleniumBaseInstance))
            .Should()
            .NotThrow();
    }

    [TestMethod, Description("Can wait until an element is blocked on the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilBlocked()
    {
        const string expected = "display: block;";
        var by = By.Id("id01");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CssModalDialog)
            .GetWebElement<Divider>(out var div1, by)
            .FindWebElement<Button>(By.CssSelector("button.w3-button"))
            .ClickButton();
        FluentActions.Invoking(() => by.WaitUntilBlocked(SeleniumBaseInstance))
            .Should()
            .NotThrow();

        Sa.ShouldContainEquivalentOf(div1.Style, expected, $"because the actual style \"{div1.Style}\" of the element located by \"{by.Criteria}\" should contain \"{expected}\"");
        div1.ClickByOffsetFromWrappedElement(-50, 25);
    }

    [TestMethod, Description("Can wait until an element is clickable on the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilClickable()
    {
        var by = By.Id("first_button");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => by.WaitUntilClickAble(SeleniumBaseInstance))
            .Should()
            .NotThrow($"was expected to wait until the element located by \"{by.Criteria}\" was clickable");
    }

    [TestMethod, Description("Can wait until an element is enabled on the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilEnabled()
    {
        var by = By.Id("first_button");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => by.WaitUntilEnabled(SeleniumBaseInstance))
            .Should()
            .NotThrow($"was expected to wait until the element located by \"{by.Criteria}\" was enabled");
    }

    [TestMethod, Description("Can wait until an element exists in the DOM for the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilExists()
    {
        var by = By.CssSelector("a");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        FluentActions.Invoking(() => by.WaitUntilExists(SeleniumBaseInstance))
            .Should()
            .NotThrow($"was expected to wait until the element located by \"{by.Criteria}\" existed in the DOM");
    }

    [TestMethod, Description("Can wait until an element exists in the DOM for the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilExistsAsChild()
    {
        var by = By.CssSelector("div.redbox");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.CssSelector("#first_button"))
            .ClickButton();
        FluentActions.Invoking(() => by.WaitUntilExists(SeleniumBaseInstance, parent))
            .Should()
            .NotThrow<WebDriverTimeoutException>($"was expected to wait until the element located by \"{by.Criteria}\" existed in the DOM");
    }

    [TestMethod, Description("Can wait until child of an IWebElement exists in the DOM for the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilExistsAsChildOfIWebElement()
    {
        var by = By.CssSelector("div.redbox");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.CssSelector("#first_button"))
            .ClickButton();
        FluentActions.Invoking(() => by.WaitUntilExists(SeleniumBaseInstance, parent.WrappedElement))
            .Should()
            .NotThrow<WebDriverTimeoutException>($"was expected to wait until the element located by \"{by.Criteria}\" existed in the DOM");
    }

    [TestMethod, Description("Can wait until an element no longer exists in the DOM for the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilNoLongerExists()
    {
        var by = By.Id("first_link");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(by)
            .ClickLink();
        FluentActions.Invoking(() => by.WaitUntilNoLongerExists(SeleniumBaseInstance))
            .Should()
            .NotThrow($"was expected to wait until the element located by \"{by.Criteria}\" no longer existed in the DOM");
    }

    [TestMethod, Description("Can wait until an element no longer visible on the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilNoLongerVisible()
    {
        var by = By.CssSelector("a#gLink");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ElementObscuredByInvisibleElement)
            .FindWebElement<Hyperlink>(by)
            .ClickLink();
        FluentActions.Invoking(() => by.WaitUntilNoLongerVisible(SeleniumBaseInstance))
            .Should()
            .NotThrow<WebDriverTimeoutException>($"was expected to wait until the element located by \"{by.Criteria}\" was no longer visible on the page");
    }

    [TestMethod, Description("Can wait until an element has gone stale in the DOM")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilStale()
    {
        var by = By.Id("first_link");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(by)
            .ClickLink();
        FluentActions.Invoking(() => by.WaitUntilStale(SeleniumBaseInstance))
            .Should()
            .NotThrow($"was expected to wait until the element located by \"{by.Criteria}\" had gone stale in the DOM");
    }

    [TestMethod, Description("Can wait until an element exists in the DOM for the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilVisible()
    {
        var by = By.CssSelector("div.redbox:nth-child(1)");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Divider>(By.CssSelector("button#first_button"))
            .Click();
        FluentActions.Invoking(() => by.WaitUntilVisible(SeleniumBaseInstance))
            .Should()
            .NotThrow<WebDriverTimeoutException>($"was expected to wait until the element located by \"{by.Criteria}\" is visible on the page");
    }

    [TestMethod, Description("Can wait until an element exists in the DOM for the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilVisibleAsChild()
    {
        var by = By.CssSelector("div.redbox:nth-child(1)");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.CssSelector("button#first_button"));

        parent.ClickButton();
        FluentActions.Invoking(() => by.WaitUntilVisible(SeleniumBaseInstance))
            .Should()
            .NotThrow($"was expected to wait until the element located by \"{by.Criteria}\" existed in the DOM");
    }

    [TestMethod, Description("Can wait until an element exists in the DOM for the current page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.Locators, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilVisibleAsChildOfIWebElement()
    {
        var by = By.CssSelector("div.redbox:nth-child(1)");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<Button>(out var parent, By.CssSelector("button#first_button"));
        parent.ClickButton();
        FluentActions.Invoking(() => by.WaitUntilVisible(SeleniumBaseInstance, parent.WrappedElement))
            .Should()
            .NotThrow($"was expected to wait until the element located by \"{by.Criteria}\" existed in the DOM");
    }
}