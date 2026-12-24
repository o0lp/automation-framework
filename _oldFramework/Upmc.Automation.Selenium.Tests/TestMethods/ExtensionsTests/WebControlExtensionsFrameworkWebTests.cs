using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;
using Upmc.Automation.Selenium.Tests.TestEnumerations;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class WebControlExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can execute a pair of actions sequentially")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebControlExtensions)]
    public void AndThen()
    {
        var rawData = new[] { 5.6, 8.1, 9.0, 7.5 };
        var normalize = NormalizeData;
        var removeOutliers = RemoveOutliers;

        ProcessData(rawData, normalize);
        ProcessData(rawData, removeOutliers);
        FluentActions.Invoking(() => normalize.AndThen(removeOutliers))
            .Should()
            .NotThrow<Exception>();
        normalize.AndThen(removeOutliers);
        return;
        void NormalizeData(double[] data) => this.WriteEvent(LogEventType.Information, $"Data {data} has been normalized.");
        static void ProcessData(double[] data, Action<double[]> action) => action(data);
        void RemoveOutliers(double[] data) => this.WriteEvent(LogEventType.Information, $"Outliers in data {data} have been removed.");
    }

    [TestMethod, Description("An object can implement an interface")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void AsAnInterface()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElements<Hyperlink>(AvailablePagesFilteredLinksBy)
            .PickRandom()
            .WrappedElement;
        var testStep = $"the underlying element was expected to support this operation. It should implement {typeof(ITakesScreenshot).FullName} interface";
        FluentActions.Invoking(() => hyperlink.As<ITakesScreenshot>().GetScreenshot())
            .Should()
            .NotThrow(testStep);
    }

    [TestMethod, Description("Can throw an exception when the underlying object does not support the suggested interface")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void AsAnInterfaceThrowsNotSupportedException()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElements<Hyperlink>(AvailablePagesFilteredLinksBy)
            .PickRandom()
            .WrappedElement;
        var testStep = $"the underlying element was not expected to support this operation. It should not implement {typeof(ILocatable).FullName} interface";
        FluentActions.Invoking(() => hyperlink.As<ILocatable>().Coordinates)
            .Should()
            .Throw<NotSupportedException>(testStep);
    }

    [TestMethod, Description("Can create an instance of WebControlBase from an IWebControl")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void CreateWebControl()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElements<Hyperlink>(AvailablePagesFilteredLinksBy)
            .PickRandom()
            .WrappedElement;
        var actual = element.CreateWebControl<Hyperlink>(SeleniumBaseInstance);
        var expected = typeof(Hyperlink);
        var testStep = $"the actual element type \"{actual?.GetType().Name}\" was expected to be \"{expected.Name}\"";

        Sa.ShouldBeOfType(actual!, expected, testStep);
    }

    [TestMethod, Description("Can create a collection of IWebControls from a collection of IWebElements")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void CreateWebControls()
    {
        var elements = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElements<Hyperlink>(AvailablePagesFilteredLinksBy)
            .Select(e => e.WrappedElement)
            .ToList();
        var hyperlinks = elements.CreateWebControls<Hyperlink>(SeleniumBaseInstance);
        var actual = hyperlinks.PickRandom();
        var expected = typeof(Hyperlink);
        var testStep = $"the actual element type \"{actual?.GetType().Name}\" was expected to be \"{expected.Name}\"";

        Sa.ShouldBeOfType(actual!, expected, testStep);
    }

    [TestMethod, Description("Can find shadow root elements")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsNotVisibleInViewport()
    {
        var by = By.CssSelector("ul > li:last-child > a");
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElement<ListItem>(by)
            .ElementIsVisibleInViewport();

        Sa.ShouldBeFalse(actual, $"the element located by \"{by.Criteria} was not expected to be visible in the viewport");
    }

    [TestMethod, Description("Can find shadow root elements")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ElementIsVisibleInViewport()
    {
        var by = By.CssSelector("ul > li:first-child");
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElement<ListItem>(by)
            .WrappedElement
            .ElementIsVisibleInViewport(WebDriver);

        Sa.ShouldBeTrue(actual, $"the element located by \"{by.Criteria} was expected to be visible in the viewport");
    }

    [TestMethod, Description("Can deal with elements on pages that leverage the React client library, for which the virtual DOM can/does play havoc with maintaining elements at runtime.")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteOperationOnWebElement()
    {
        const string expected = "John";
        var by = By.CssSelector("input.input-field");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by));
        var nameInputBy = By.CssSelector("div.flex-col-normal-normal:first-child > input.input-field.half-width");
        var nameHtmlElement = FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.REFLECT_URL)
            .WaitForThisCondition(condition)
            .FindWebElementWhenVisible<TextBox>(nameInputBy)
            .WrappedElement;

        // setting a name in the input element
        nameHtmlElement.SendKeys(expected);
        // refresh the page
        WebDriver.Navigate().Refresh();
        // nameHtmlElement is now stale
        Sa.ShouldNotThrowException<StaleElementReferenceException>(Operation);
        //FluentActions
        //    .Invoking(Operation)
        //    .Should()
        //    .NotThrow<StaleElementReferenceException>();

        var actual = FrameworkTestsView
            .FindWebElement<TextBox>(nameInputBy)
            .Value;

        Sa.ShouldBeEquivalentTo(actual, expected);
        return;
        void Operation()
        {
            var result = nameHtmlElement.ExecuteOperationOnWebElement(SeleniumBaseInstance, nameInputBy, _ =>
            {
                var e = WebDriver.GetElement(nameInputBy);
                e.SendKeys(expected);
                this.WriteEvent(LogEventType.Information, $"Value: {e.GetDomAttribute("value")}");
            });

            Sa.ShouldBeTrue(result, $"because the \"ExecuteOperationOnWebElement\" method should return true!");
        }
    }

    [TestMethod, Description("Can find shadow root elements")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void FindShadowRoot()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShadowRootPageLink)
            .FindWebElement<Checkbox>(By.CssSelector("custom-checkbox-element"))
            .FindShadowRoot();

        Sa.ShouldBeAssignableTo<ISearchContext>(actual);
    }

    [TestMethod, Description("Should find element under shadow root")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void FindShadowRootChildElements()
    {
        const string expected = "checkbox";
        var shadowRoot = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShadowRootPageLink)
            .FindWebElement<Checkbox>(By.CssSelector("custom-checkbox-element"))
            .FindShadowRoot();
        var actual = shadowRoot.GetElement<Checkbox>(By.CssSelector("input"), SeleniumBaseInstance).DomAttribute("type");

        Sa.ShouldBeEquivalentTo(actual, expected, $"Did not find a \"{expected}\" element under the shadow root");
    }

    [TestMethod, Description("Can find shadow root elements can throw NoSuchShadowRootException")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void FindShadowRootCanThrowNoSuchShadowRootException()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShadowRootPageLink)
            .FindWebElement<TextBox>(By.CssSelector("input#noShadowRoot"));

        FluentActions.Invoking(Action)
            .Should()
            .Throw<NoSuchShadowRootException>("because the operation was not expected to cause an exception");
        return;
        ISearchContext Action() => element.FindShadowRoot();
    }

    [TestMethod, Description("Can find shadow roots")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void FindShadowRoots()
    {
        const string expected = nameof(ISearchContext);
        var elementType = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShadowRootPageLink)
            .FindWebElement<Checkbox>(By.CssSelector("custom-checkbox-element"))
            .WrappedElement
            .FindShadowRoot()
            .GetType();
        var actual = typeof(ISearchContext).IsAssignableFrom(elementType);

        Sa.ShouldBeTrue(actual, $"the shadow root with baseType {elementType} type was expected implement the \"{expected}\" interface");
    }

    [TestMethod, Description("Can find visible element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void IsWebControlAccessible()
    {
        var actual = false;
        var by = By.CssSelector("#div_1 > span");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CssVisibilityProperty)
            .GetWebElementWhenVisible<Divider>(out var element, by);
        FluentActions.Invoking(() => actual = element.IsElementAccessible())
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by {by.Criteria} was expected to accessible");
    }

    [TestMethod, Description("Should return false when element is not accessible")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void IsWebControlAccessibleShouldBeFalse()
    {
        var actual = false;
        var by = By.CssSelector("#div_2 > span");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CssVisibilityProperty)
            .FindHiddenWebElement<Divider>(by);
        FluentActions.Invoking(() => actual = element.IsElementAccessible())
            .Should()
            .NotThrow();
        Sa.ShouldBeFalse(actual, $"the element located by \"{by.Criteria}\" was not expected to be accessible");
    }

    [TestMethod, Description("Can find visible element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void IsWebElementAccessible()
    {
        var actual = false;
        var by = By.CssSelector("#div_1 > span");
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CssVisibilityProperty)
            .GetWebElementWhenVisible<Divider>(out var element, by);
        FluentActions.Invoking(() => actual = element.IsElementAccessible())
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, $"the element located by {by.Criteria} was expected to accessible");
    }

    [TestMethod, Description("Can click an element by offset from the wrapped element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void MoveToAndClickFromOffset()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Button>(By.Id("plainButton"))
            .WrappedElement
            .MoveToAndClickFromOffset(WebDriver);

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.Click.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Should be able to select multiple items by index")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void MultiSelectByIndex()
    {
        var idxList = new List<int>();
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .GetWebElement<Button>(out var showSelected, By.CssSelector("input[name='showselected']"))
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"))
            .WrappedElement;
        var multiSelect = new SelectElement(element);
        var options = multiSelect.Options.ToList();
        var selections = options.Take(2).ToList();

        selections.ForEach(sel => idxList.Add(options.IndexOf(sel)));
        multiSelect.MultiSelectByIndex(WebDriver, idxList);
        showSelected.ClickButton();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.CssSelector("#result"))
            .Text;
        var expected = string.Join(" ", selections.Select(s => s.GetDomAttribute("label"))).Trim();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Can select multiple items by value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void MultiSelectItemsByText()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"))
            .WrappedElement;
        var multiSelect = new SelectElement(element);
        var toSelect = multiSelect.Options.Select(e => e.Text).ToList();
        var expected = toSelect.Last();

        multiSelect.MultiSelectItemsByText(WebDriver, toSelect);

        var actual = multiSelect.AllSelectedOptions.Select(opt => opt.GetDomAttribute("value")).ToList();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Can select multiple items by value")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void MultiSelectItemsByValue()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"));
        var multiSelect = new SelectElement(element.WrappedElement);
        var toSelect = element.GetListOptions().Select(e => e.Value).ToList();
        var expected = toSelect.Last();

        multiSelect.MultiSelectItemsByValue(WebDriver, toSelect);

        var actual = element.GetSelectedOptions().Select(opt => opt.Value).ToList();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Can scroll an item into view")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ScrollIntoView()
    {
        var by = By.CssSelector("ul > li:last-child > a");
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElement<Hyperlink>(by)
            .WrappedElement;
        var testStep = $"having scrolled the element located by \"{by.Criteria}\" into view, it is expected to be visible in the viewport";

        hyperlink.ScrollIntoView(WebDriver);

        var actual = hyperlink.ElementIsVisibleInViewport(WebDriver);
        Sa.ShouldBeTrue(actual, testStep);
    }

    [TestMethod, Description("Should Throw error getting shadow root with element not having shadow root")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ShadowRootFromElementNotHavingShadowRootsThrowsException()
    {
        var because = $"an instance of {typeof(NoSuchShadowRootException)} was expected to be thrown";
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShadowRootPageLink)
            .FindWebElement<ElementBase>(By.CssSelector("#noShadowRoot"));

        FluentActions.Invoking(() => element.FindShadowRoot())
            .Should()
            .Throw<NoSuchShadowRootException>(because);
    }

    [TestMethod, Description("Should get shadow root reference from JavaScript")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void ShadowRootReferenceFromJavaScript()
    {
        var shadowRoot = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShadowRootPageLink)
            .FindWebElement<Checkbox>(By.CssSelector("custom-checkbox-element"))
            .FindShadowRoot();
        var baseType = shadowRoot.GetType();
        var actual = typeof(ISearchContext).IsAssignableFrom(baseType);

        Sa.ShouldBeTrue(actual, $"expected the baseType {baseType} type to be assignable to ISearchContext");
    }

    [TestMethod, Description("Can 'unwrap' an IWebControl")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void UnwrapElement()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"));
        var testStep = $"because unwrapping the hyperlink with text \"{hyperlink.Text}\", was not expected to throw an exception";

        FluentActions.Invoking(() => Sa.ShouldBeAssignableTo<IWebElement>(hyperlink.WrappedElement))
            .Should()
            .NotThrow(testStep);
    }

    [TestMethod, Description("Can wait for animation")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForAnimationWebControlBase()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"));
        var sw = Stopwatch.StartNew();
        var testStep = $"because waiting for animation of the hyperlink with text \"{hyperlink.LinkText}\", was not expected to throw an exception";

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow(testStep);
        Sa.ShouldBeLessThanOrEqualTo(sw.ElapsedMilliseconds, ShortTimeout.TimeoutToInt());
        sw.Stop();
        return;
        void Operation()
        {
            hyperlink.MouseOverLink();
            hyperlink.WrappedElement.WaitForAnimation(QuickTimeout);
        }
    }

    [TestMethod, Description("Can wait for animation")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForAnimationAtPoint()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"));
        var sw = Stopwatch.StartNew();
        var testStep = $"because waiting for animation of the hyperlink with text \"{hyperlink.LinkText}\", was not expected to throw an exception";

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow(testStep);
        Sa.ShouldBeLessThanOrEqualTo(sw.ElapsedMilliseconds, ShortTimeout.TimeoutToInt());
        sw.Stop();
        return;
        void Operation()
        {
            var location = hyperlink.Location;

            hyperlink.MouseOverLink();
            location.WaitForAnimation(QuickTimeout);
        }
    }

    [TestMethod, Description("Can wait for open animation")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForOpenAnimation()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"));
        var sw = Stopwatch.StartNew();

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow<Exception>($"because waiting for animation of the hyperlink with text \"{hyperlink.LinkText}\" should not throw an exception");
        Sa.ShouldBeLessThanOrEqualTo(sw.ElapsedMilliseconds, ShortTimeout.TimeoutToInt());
        sw.Stop();
        return;
        void Operation()
        {
            hyperlink.ScrollIntoView();
            hyperlink.MouseOverLink();
            hyperlink.WaitForOpenAnimation(QuickTimeout);
        }
    }

    [TestMethod, Description("Can wait for an element to become stale")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForStaleElementReporting()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"));
        var testStep = $"because waiting for the hyperlink with text \"{hyperlink.LinkText}\" to go stale, was not expected to throw an exception";

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow(testStep);
        return;
        void Operation()
        {
            hyperlink.ScrollIntoView();
            hyperlink.ClickOnLink();
            hyperlink.WaitForStaleElement(SeleniumBaseInstance);
        }
    }

    [TestMethod, Description("Can wait until an element is stale")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilElementIsStale()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"));
        var testStep = $"because waiting for the hyperlink with text \"{hyperlink.LinkText}\" to go stale, was not expected to throw an exception";

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow(testStep);
        return;
        void Operation()
        {
            hyperlink.ClickOnLink();
            hyperlink.WrappedElement.WaitUntilElementIsStale(SeleniumBaseInstance);
        }
    }

    [TestMethod, Description("Can wait until an element is stale")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.ReportingEngine, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilStaleReporting()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"));
        var testStep = $"the hyperlink located by \"{AvailablePagesFilteredLinksBy.Criteria}\" was expected to go stale, and not throw a WebDriverTimeoutException";

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow(testStep);
        return;
        void Operation()
        {
            hyperlink.ClickOnLink();
            hyperlink.WaitUntilStale(SeleniumBaseInstance);
        }
    }
}