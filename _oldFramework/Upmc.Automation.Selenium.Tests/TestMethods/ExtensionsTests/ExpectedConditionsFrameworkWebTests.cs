using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class ExpectedConditionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can expect that a modal alert is visible on the current page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void AlertState()
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.AlertState(true));

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
                .FindWebElement<Hyperlink>(By.LinkText(AvailablePageLinks.PageWithOnLoadEvent.RelativePath))
                .ClickOnLink();
            Sa.ShouldNotThrowException<NoAlertPresentException>(() => SeleniumBaseInstance.WaitFor(condition));
            SeleniumBaseInstance.CloseBrowserAlert();
        } finally
        {
            if (SeleniumBaseInstance.AlertIsVisible())
            {
                SeleniumBaseInstance.CloseBrowserAlert();
            }
        }
    }

    [TestMethod, Description("Can expect that Angular has finished loading on the current page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    [Timeout(TestTimeouts.ThreePointSevenFiveSeconds, CooperativeCancellation = true)]
    public void AngularHasFinishedLoading()
    {
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.AngularHasFinishedLoading());

        FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.ANGULAR_JS_FORM_URL);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout));
    }

    [TestMethod, Description("Can expect that a control is clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ControlIsClickAble()
    {
        var by = By.CssSelector("form > button");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickHtml5SubmitButtons)
            .FindWebElements<Hyperlink>(by)
            .PickRandom();
        var testStep = $"because the element located by \"{by.Criteria}\" was expected to be clickable";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(ExpectedConditions.ControlIsClickAble(element)));
        Sa.ShouldBeTrue(element.ElementIsInteractive(), testStep);
    }

    [TestMethod, Description("Can expect that an element exists on the page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsSlow()
    {
        var by = By.CssSelector("iframe[name='selenium']");
        var testStep = $"because the element located by \"{by.Criteria}\" was expected to exist on the page";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SlowLoadingIframes);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(ExpectedConditions.ElementExists(SeleniumBaseInstance, by)));
        Sa.ShouldBeTrue(by.DoesElementExist(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element exists as a child of an element on the page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsFromParent()
    {
        var by = By.CssSelector("div.redbox");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.CssSelector("button#first_button"));
        var testStep = $"because the element located by \"{by.Criteria}\" was expected to exist on the page";

        parent.ClickButton();
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(ExpectedConditions.ElementExists(SeleniumBaseInstance, by, parent)));
        Sa.ShouldBeTrue(by.DoesElementExist(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element exists as a child of an element on the page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementExistsFromParentIWebElement()
    {
        var by = By.CssSelector("div.redbox");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.CssSelector("button#first_button"));
        var testStep = $"because the element located by \"{by.Criteria}\" was expected to exist on the page";

        parent.ClickButton();
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(ExpectedConditions.ElementExists(SeleniumBaseInstance, by, parent)), testStep);
        Sa.ShouldBeTrue(by.DoesElementExist(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element is clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsClickAble()
    {
        var by = By.CssSelector("form > button");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickHtml5SubmitButtons)
            .FindWebElements<Hyperlink>(by)
            .PickRandom();
        var testStep = $"because the element located by \"{by.Criteria}\" was expected to be clickable";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(ExpectedConditions.ElementIsClickAble(element)), testStep);
        Sa.ShouldBeTrue(element.ElementIsInteractive(), testStep);
    }

    [TestMethod, Description("Can expect that an element is clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsEnabled()
    {
        var by = By.CssSelector("ul > li:first-child > a");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElement<Hyperlink>(by);
        var testStep = $"because the element located by \"{by.Criteria}\" was expected to be enabled";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(ExpectedConditions.ElementIsEnabled(by)), testStep);
        Sa.ShouldBeTrue(element.ElementIsInteractive(), testStep);
    }

    [TestMethod, Description("Can expect that an element is selected")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsSelected()
    {
        var by = By.CssSelector("select#multi > option[selected]");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementIsSelected(by));
        var testStep = $"because there was an expectation that the element located by \"{by.Criteria}\" would be selected";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElementWhenVisible<ElementBase>(by);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(condition, MediumFastTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that an element is selected")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsSelectedByWebControl()
    {
        var by = By.CssSelector("form#on-form > select > option[selected='selected']");
        var option = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElement<ElementBase>(by);
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementIsSelected(option));
        var testStep = $"because there was an expectation that the element located by \"{by.Criteria}\" would be selected";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(condition), testStep);
        Sa.ShouldBeTrue(option.Selected, testStep);
    }

    [TestMethod, Description("Can expect that an element is selected")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsSelectedByWebElement()
    {
        var by = By.CssSelector("form#on-form > select > option[selected='selected']");
        var option = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElement<ElementBase>(by)
            .WrappedElement;
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementIsSelected(option));
        var testStep = $"because there was an expectation that the element located by \"{by.Criteria}\" would be selected";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(condition), testStep);
        Sa.ShouldBeTrue(option.Selected, testStep);
    }

    [TestMethod, Description("Can expect that if an element is not selected, a WebDriverTimeoutException will be thrown")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsSelectedCanThrowException()
    {
        var by = By.CssSelector("select#multi > option:nth-child(3)");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementIsSelected(by));
        var testStep = $"because there was an expectation that the element located by \"{by.Criteria}\" would throw a WebDriverTimeoutException";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElementWhenVisible<ElementBase>(by);
        Sa.ShouldThrowException<WebDriverTimeoutException>(TestActions, testStep);
        return;
        void TestActions() => SeleniumBaseInstance.WaitFor(condition, MediumFastTimeout, FastTimeout);
    }

    [TestMethod, Description("Can expect that an element is visible")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisible()
    {
        var by = By.CssSelector("a#validAnchorTag");
        var testStep = $"because there was an expectation that the element located by \"{by.Criteria}\" would be visible";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ElementObscuredByInvisibleElement)
            .FindWebElement<Hyperlink>(By.CssSelector("a#gLink"))
            .ClickOnLink(true);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitForCondition(ExpectedConditions.ElementIsVisible(by)), testStep);
        Sa.ShouldBeTrue(by.ElementIsVisible(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element can be located and is clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisibleBy()
    {
        var by = By.CssSelector("a#validAnchorTag");
        var testStep = $"because there was an expectation that an element located by \"{by.Criteria}\" would be visible";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ElementObscuredByInvisibleElement)
            .FindWebElement<Hyperlink>(By.CssSelector("a#gLink"))
            .ClickOnLink(true);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementIsVisibleBy(SeleniumBaseInstance, by)), testStep);
        Sa.ShouldBeTrue(by.ElementIsVisible(SeleniumBaseInstance), $"because there was an expectation that an element located by \"{by.Criteria}\" would be visible");
    }

    [TestMethod, Description("Can expect that an element can be located and is clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisibleByFromParent()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ElementObscuredByInvisibleElement)
            .FindWebElement<Hyperlink>(By.CssSelector("a#gLink"))
            .ClickOnLink(true);

        var by = By.CssSelector("a#validAnchorTag");
        var parent = FrameworkTestsView
            .FindWebElement<Table>(By.CssSelector("table#wrappingtext"));
        var testStep = $"because there was an expectation that an element located by \"{by.Criteria}\" would be visible";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementIsVisibleBy(SeleniumBaseInstance, by, parent)), testStep);
        Sa.ShouldBeTrue(by.ElementIsVisible(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element can be located and is clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisibleByFromParentIWebControl()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ElementObscuredByInvisibleElement)
            .FindWebElement<Hyperlink>(By.CssSelector("a#gLink"))
            .ClickOnLink(true);

        var by = By.CssSelector("a#validAnchorTag");
        var parent = FrameworkTestsView
            .FindWebElement<Table>(By.CssSelector("table#wrappingtext"))
            .WrappedElement;
        var testStep = $"because there was an expectation that an element located by \"{by.Criteria}\" would be visible";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementIsVisibleBy(SeleniumBaseInstance, by, parent)), testStep);
        Sa.ShouldBeTrue(by.ElementIsVisible(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that a select element is selected")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementSelectionStateToBe()
    {
        var options = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElements<ElementBase>(By.CssSelector("select#multi > option"));

        foreach (var (option, index) in options.WithIndex())
        {
            var by = By.CssSelector($"select#multi > option:nth-child({index + 1})");
            var selected = option.Selected;
            var testStep = selected
                ? $"because there was an expectation that the element located by \"{by.Criteria}\" would be selected"
                : $"because there was an expectation that the element located by \"{by.Criteria}\" would be not selected";

            Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementSelectionStateToBe(by, selected)), testStep);
        }
    }

    [TestMethod, Description("Can expect that a select element is selected")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementSelectionStateToBeForWebControl()
    {
        var options = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElements<ElementBase>(By.CssSelector("select#multi > option"));

        foreach (var (option, index) in options.WithIndex())
        {
            var by = By.CssSelector($"select#multi > option:nth-child({index + 1})");
            var selected = option.Selected;
            var testStep = selected
                ? $"because there was an expectation that the element located by \"{by.Criteria}\" would be selected"
                : $"because there was an expectation that the element located by \"{by.Criteria}\" would be not selected";

            Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementSelectionStateToBe(option, selected)), testStep);
        }
    }

    [TestMethod, Description("Can expect that a select element is/is not selected")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementSelectionStateToBeForWebElement()
    {
        var options = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElements<ElementBase>(By.CssSelector("select#multi > option"));

        foreach (var (item, index) in options.WithIndex())
        {
            var by = By.CssSelector($"select#multi > option:nth-child({index + 1})");
            var option = item.WrappedElement;
            var selected = option.Selected;
            var testStep = selected
                ? $"because there was an expectation that the element located by \"{by.Criteria}\" would be selected"
                : $"because there was an expectation that the element located by \"{by.Criteria}\" would be not selected";

            Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementSelectionStateToBe(option, selected)), testStep);
        }
    }

    [TestMethod, Description("Can expect that an element will be clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementToBeClickAble()
    {
        var by = By.CssSelector("a#validAnchorTag");
        var testStep = $"because there was an expectation that the element located by \"{by.Criteria}\" would be clickable";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ElementObscuredByInvisibleElement)
            .FindWebElement<Hyperlink>(By.CssSelector("a#gLink"))
            .ClickOnLink(true);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementToBeClickAble(by)), testStep);
        Sa.ShouldBeTrue(by.ElementIsEnabled(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element will be clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementToBeClickAbleByWebControl()
    {
        var by = By.CssSelector("select#multi > option");
        var option = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElements<ElementBase>(by)
            .PickRandom();
        var testStep = $"because there was an expectation that the element located by \"{by.Criteria}\" would be clickable";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementToBeClickAble(option)), testStep);
    }

    [TestMethod, Description("Can expect that an element will be clickable")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementToBeClickAbleByWebElement()
    {
        var by = By.CssSelector("select#multi > option");
        var option = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElements<ElementBase>(by)
            .PickRandom()
            .WrappedElement;
        var testStep = $"because there was an expectation that the element located by \"{by.Criteria}\" would be clickable";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => ExpectedConditions.ElementToBeClickAble(option)), testStep);
    }

    [TestMethod, Description("Can expect that the driver can switch to iFrame")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void FrameToBeAvailableAndSwitchToIt()
    {
        var by = By.CssSelector("frameset > frame:nth-child(3)");
        var condition = new Func<IWebDriver, IWebDriver>(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(by));
        var findsBy = By.Id("submitButton");
        var testStep = $"because there was an expectation to locate and switch to an iFrame located by \"{by.Criteria}\"";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FrameSet);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(condition, MediumFastTimeout, FastTimeout), testStep);

        var actual = FrameworkTestsView
            .FindWebElements<Button>(findsBy)
            .FirstOrDefault();

        Sa.ShouldNotBeNull(actual!, $"because the element located by \"{findsBy.Criteria}\" should not be null!");
        FrameworkTestsView
            .SwitchBackToDefaultContent<FrameworkTestsView>();
    }

    [TestMethod, Description("Can expect that the driver can switch to iFrame")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void FrameToBeAvailableAndSwitchToItByName()
    {
        const string frameName = "element_in_frame";
        var by = By.CssSelector("iframe[name='simple_page']");
        var condition = new Func<IWebDriver, IWebDriver>(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(frameName));
        var testStep = $"because there was an expectation to locate and switch to an iframe located by \"{by.Criteria}\"!";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ElementInNestedFrame);
        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.WaitFor(condition, MediumFastTimeout, FastTimeout));

        var element = FrameworkTestsView
            .FindWebElements<ElementBase>(by)
            .FirstOrDefault();

        Sa.ShouldNotBeNull(element!, testStep);
    }

    [TestMethod, Description("Can expect that the specified element is no longer visible")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void InvisibilityOfElementLocated()
    {
        var by = By.CssSelector("input#submitButton");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.InvisibilityOfElementLocated(by));
        var testStep = $"because it was expected that the specified element located by \"{by}\" would not be visible on the page";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<TextInput>(by)
            .ClickOnElement(true);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that the specified element is no longer visible")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void InvisibilityOfElementWithText()
    {
        const string expected = "Invisible box";
        var by = By.CssSelector("div#box");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.InvisibilityOfElementWithText(by, expected));
        var testStep = $"because it was expected that the specified element located by \"{by}\" would not be visible on the page";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithInvisibleElement);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that checking for that elements matching the locator are present on the page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void PresenceOfAllElementsLocatedBy()
    {
        var by = By.CssSelector("form[method='get']");
        var condition = new Func<IWebDriver, IEnumerable<IWebElement>>(ExpectedConditions.PresenceOfAllElementsLocatedBy(by));
        var testStep = $"because it was expected that elements matching the locator \"{by.Criteria}\" would be present on the page";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(Operation, testStep);

        var element = FrameworkTestsView
            .FindWebElements<ElementBase>(by)
            .FirstOrDefault();

        Sa.ShouldNotBeNull(element!, testStep);
        return;
        void Operation() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout);
    }

    [TestMethod, Description("Can expect that an element would be stale in the DOM")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void StalenessOf()
    {
        var by = By.CssSelector("input#submitButton");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.StalenessOf(SeleniumBaseInstance, by));
        var testStep = $"because it was expected that no elements matching the locator \"{by.Criteria}\" would be present on the page";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<Button>(by)
            .ClickButton();
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
        Sa.ShouldBeFalse(by.DoesElementExist(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element would be stale in the DOM")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void StalenessOfWebControl()
    {
        var by = By.CssSelector("input#submitButton");
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<Button>(by);
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.StalenessOf(button));
        var testStep = $"because it was expected that no elements matching the locator \"{by.Criteria}\" would be present on the page";

        button.ClickButton();
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
        Sa.ShouldBeFalse(by.DoesElementExist(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element would be stale in the DOM")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void StalenessOfWebElement()
    {
        var by = By.CssSelector("input#submitButton");
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<Button>(by)
            .WrappedElement;
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.StalenessOf(button));
        var testStep = $"because it was expected that no elements matching the locator \"{by.Criteria}\" would be present on the page";

        button.Click();
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
        Sa.ShouldBeFalse(by.DoesElementExist(SeleniumBaseInstance), testStep);
    }

    [TestMethod, Description("Can expect that an element would containing the specified text is present on the page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void TextToBePresentInElement()
    {
        var by = By.CssSelector("form[style='display: block']");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<ElementBase>(by);
        var expected = element.Text;
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.TextToBePresentInElement(element, expected));
        var testStep = $"because it was expected that the text \"{expected}\" would be present in the element located \"{by.Criteria}\"";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that an element would containing the specified text is present on the page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void TextToBePresentInElementLocatedBy()
    {
        const string expected = "Here's a checkbox:";
        var by = By.CssSelector("form[style='display: block']");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.TextToBePresentInElementLocatedBy(SeleniumBaseInstance, by, expected));
        var testStep = $"because it was expected that the text \"{expected}\" would be present in the element located \"{by.Criteria}\"";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that an element would containing the specified text is present on the page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void TextToBePresentInElementValue()
    {
        var option = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .FindWebElement<MultiSelect>(By.CssSelector("select#multi"))
            .GetSelectElementOptions
            .PickRandom();
        var expected = option.Text;
        var condition = new Func<IWebDriver, bool>(_ => ExpectedConditions.TextToBePresentInElementValue(option.WrappedElement, expected).Equals(true));
        var testStep = $"because there was an expectation that an element is present and contains the text \"{expected}\"";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, MediumFastTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that an element would containing the specified text is present on the page")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void TextToBePresentInWebElement()
    {
        var by = By.CssSelector("form[style='display: block']");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<ElementBase>(by)
            .WrappedElement;
        var expected = element.Text;
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.TextToBePresentInElement(element, expected));
        var testStep = $"because it was expected that the text \"{expected}\" would be present in the element located \"{by.Criteria}\"";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that the tile of the current web page contains a specified value")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void TitleContains()
    {
        var title = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .GetWebPageTitle;
        var expected = title.Split(" ", StringSplitOptions.RemoveEmptyEntries).Where(i => i.Length > 2).PickRandom();
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.TitleContains(expected));
        var testStep = $"because it was expected that the tile of the current web page would contain \"{expected}\"";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that the tile of the current web page is a specified value")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void TitleIs()
    {
        const string expected = "Index of Available Pages";
        const string testStep = $"because it was expected that the tile of the current web page would be \"{expected}\"";
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.TitleIs(expected));

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickStrongTag)
            .OpenAvailablePageInNewTab(AvailablePageLinks.AvailablePagesIndex);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that the url of the current web page contains the specified value")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void UrlContains()
    {
        var expected = new Uri(FrameworkTestingSettings.SELENIUM_DEV_URL).Host;
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.UrlContains(expected));
        var testStep = $"because it was expected that the url of the current web page would contain \"{expected}\"";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect that the url of the current web page can be matched using regular expressions")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void UrlMatches()
    {
        const string expected = @"^https?://(?:[\w-]+.)+[\w-]+(?:/[\w- ./?%&=]*)?$";
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.UrlMatches(expected));
        const string testStep = $"because it was expected that the url returned a match when using regular expressions [\"{expected}\"]";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod,
     Description("Can expect the url of the current page to be the specified value")]
    [TestCategory<TestTrait>(TestTrait.ExpectedConditions, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void UrlToBe()
    {
        var expected = AvailablePageLinks.AvailablePagesIndex.GetUri().AbsoluteUri;
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.UrlToBe(expected));
        var testStep = $"because it was expected that the url returned a match when using regular expressions [\"{expected}\"]";

        FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(expected);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, FastTimeout), testStep);
    }

    [TestMethod, Description("Can expect all elements in a collection are visible")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void VisibilityOfAllElements()
    {
        var by = By.CssSelector("form[method='get']");
        var elements = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElements<ElementBase>(by)
            .Select(e => e.WrappedElement)
            .ToList();
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.VisibilityOfAllElements(elements));

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, SuperFastTimeout));
    }

    [TestMethod, Description("Can expect to that all elements located by selector are visible")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void VisibilityOfAllElementsLocatedBy()
    {
        var by = By.CssSelector("form[method='get']");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by));

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition, MediumFastTimeout, SuperFastTimeout));
    }

    [TestMethod, Description("Can expect that the specified element is enabled")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void WebControlIsEnabled()
    {
        var by = By.CssSelector("form[name='optional'] > input#checkedchecky");
        var condition = new Func<SeleniumBase, bool>(ExpectedConditions.WebControlIsEnabled(by));
        var testStep = $"because the element located by \"{by.Criteria}\" was expected to be enabled";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage);
        Sa.ShouldNotThrowException<WebDriverTimeoutException>(() => SeleniumBaseInstance.WaitFor(() => condition), testStep);
    }
}