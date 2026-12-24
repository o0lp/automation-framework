#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class SearchContextExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can execute Javascript on elements by search context")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteJavascriptOnSearchContext()
    {
        const string getBackgroundColor = "return document.body.style.backgroundColor;";
        const string setBackgroundColor = "document.body.style.backgroundColor = '{0}';";

        try
        {
            var actual = string.Empty;
            var body = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton)
                .FindWebElement<ElementBase>(By.TagName("body"));
            var expected = new[]
            {
                HtmlColorNames.Blue,
                HtmlColorNames.Cyan,
                HtmlColorNames.Green,
                HtmlColorNames.Red,
                HtmlColorNames.Orange
            }.PickRandom().ColorName;

            FluentActions.Invoking(() =>
                {
                    body.WrappedElement.ExecuteJavascriptOnSearchContext(WebDriver, setBackgroundColor.FormatWith(expected));
                    return actual = WebDriver.ExecuteJavascript<string>(getBackgroundColor);
                }).Should()
                .NotThrow();
            Sa.ShouldBeEquivalentTo(actual, expected);
        } finally
        {
            WebDriver.ExecuteJavascript(setBackgroundColor.FormatWith(HtmlColorNames.White));
        }
    }

    [TestMethod, Description("Can execute Javascript on elements by search context")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteJavascriptOnSearchContextWithEventFiringWebDriver()
    {
        const string getBackgroundColor = "return document.body.style.backgroundColor;";
        const string setBackgroundColor = "document.body.style.backgroundColor = '{0}';";

        try
        {
            var actual = string.Empty;
            var expected = new[]
            {
                HtmlColorNames.Blue,
                HtmlColorNames.Cyan,
                HtmlColorNames.Green,
                HtmlColorNames.Red,
                HtmlColorNames.Orange
            }.PickRandom().ColorName;

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton);
            FluentActions.Invoking(() =>
                {
                    WebDriver.ExecuteJavascript(setBackgroundColor.FormatWith(expected));
                    return actual = WebDriver.ExecuteJavascript<string>(getBackgroundColor);
                }).Should()
                .NotThrow();
            Sa.ShouldBeEquivalentTo(actual, expected);
        } finally
        {
            WebDriver.ExecuteJavascript(setBackgroundColor.FormatWith(HtmlColorNames.White));
        }
    }

    [TestMethod, Description("Can locate accessible elements by search context")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void FindFirstAccessibleElement()
    {
        var by = By.CssSelector("li");
        var ul = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<UnOrderedList>(By.CssSelector("ul"))
            .WrappedElement;

        FluentActions.Invoking(() => ul.FindFirstAccessibleElement(by))
            .Should()
            .NotThrow<CannotFindAccessibleElementByException>();
    }

    [TestMethod, Description("Can find visible element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void FindVisibleElementSearchContext()
    {
        IWebElement? element = null;
        var by = By.CssSelector("div.box-popup > p");
        var context = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Divider>(By.CssSelector("div.box-popup"))
            .WrappedElement;

        FluentActions.Invoking(() => element = context.FindVisibleElement(SeleniumBaseInstance, by))
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(element!.IsElementAccessible(), $"the element located by {by.Criteria} was expected to be visible");
    }

    [TestMethod, Description("Can get a reference to an element referencing an ISearchContext")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementFromISearchContext()
    {
        ElementBase? element = null;
        var by = By.CssSelector("ul");
        var context = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Divider>(By.Id("second_div"))
            .WrappedElement;
        var expected = typeof(ElementBase);

        FluentActions.Invoking(() => element = context.GetElement<ElementBase>(by, SeleniumBaseInstance))
            .Should()
            .NotThrow($"the element located by \"{by.Criteria}\" was not expected to throw a NoSuchElementException");
        var actual = element!.GetType().IsAssignableFrom(expected);

        Sa.ShouldBeTrue(actual, $"the element located by {by.Criteria} was expected to be assignable to {expected}");
    }

    [TestMethod, Description("Can get a reference to an element referencing an IWebElement")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementFromISearchContextAsWebElement()
    {
        var by = By.CssSelector("ul");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Divider>(By.Id("second_div"))
            .WrappedElement;

        FluentActions.Invoking(() => parent.GetElement(by))
            .Should()
            .NotThrow($"the element located by \"{by.Criteria}\" was not expected to throw a NoSuchElementException");
    }

    [TestMethod, Description("Can get a reference to a collection of by referencing an ISearchContext")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementsSearchContext()
    {
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElements<ListItem>(out var elements, By.CssSelector("ul > li"))
            .FindWebElement<UnOrderedList>(By.CssSelector("ul"))
            .WrappedElement;
        var actual = parent.GetElements(By.CssSelector("li")).Count;
        var expected = elements.Count;

        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Can get a reference to a collection of by referencing an ISearchContext")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementsFromISearchContext()
    {
        var by = By.CssSelector("li");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElements<Hyperlink>(out var elements, by)
            .FindWebElement<ListItem>(By.CssSelector("ul"))
            .WrappedElement;
        var actual = parent.GetElements<Hyperlink>(by).Count;
        var expected = elements.Count;

        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Can get a reference to a collection of elements referencing an ISearchContext and passing in a condition")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementsFromISearchContextByCondition()
    {
        var context = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<ListItem>(By.CssSelector("ul"))
            .WrappedElement;
        var actual = context.GetElements<Hyperlink>(By.CssSelector("li"), e => e is { Displayed: true, Enabled: true });

        Sa.ShouldBeTrue(actual.Any());
    }

    [TestMethod, Description("Can get a reference to a collection of elements containing specific text")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementsFromISearchContextByText()
    {
        var by = By.CssSelector("ul > li");
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElements<ListItem>(by)
            .PickRandom()
            .Text;
        var actual = FrameworkTestsView
            .FindWebElement<UnOrderedList>(By.CssSelector("ul"))
            .WrappedElement
            .GetElementsByText<ListItem>(SeleniumBaseInstance, by, expected)
            .Select(e => e.Text)
            .ToList();

        Sa.ShouldNotBeEmpty(actual);
    }

    [TestMethod, Description("Can get a reference to a collection of IWebElements referencing an ISearchContext and passing in a condition")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetIWebElementsFromISearchContextByCondition()
    {
        var context = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<ListItem>(By.CssSelector("ul"))
            .WrappedElement;
        var actual = context.GetElements(By.CssSelector("li"), e => e is { Displayed: true });

        Sa.ShouldBeTrue(actual.Any());
    }

    [TestMethod, Description("Can get a reference to the parent of the current element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetParentElementSearchContext()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<UnOrderedList>(out var expected, By.CssSelector("ul"))
            .FindWebElement<ListItem>(By.CssSelector("ul > li:first-child"))
            .WrappedElement
            .GetParentElement<UnOrderedList>(SeleniumBaseInstance);

        Sa.ShouldBeEquivalentTo(actual.TagName, expected.TagName);
    }

    [TestMethod, Description("Can get a reference to the parent of the current element")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetParentWebElement()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<UnOrderedList>(out var expected, By.CssSelector("ul"))
            .FindWebElement<ListItem>(By.CssSelector("ul > li:first-child"))
            .WrappedElement
            .GetParentWebElement(SeleniumBaseInstance);

        Sa.ShouldBeEquivalentTo(actual.TagName, expected.TagName);
    }

    [TestMethod, Description("Can get a shadow root by executing javascript from ISearchContext (ex: IWebDriver)")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetShadowRootByExecutingJavascriptOnSearchContext()
    {
        const string expected = nameof(IWebElement);
        const string jScript = "return arguments[0].querySelector(\"input\");";
        var shadowRoot = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShadowRootPageLink)
            .FindWebElement<Checkbox>(By.CssSelector("custom-checkbox-element"))
            .FindShadowRoot();
        var elementInShadow = shadowRoot.ExecuteJavascriptOnSearchContext(WebDriver, jScript);
        var baseType = elementInShadow.GetType();
        var actual = typeof(IWebElement).IsAssignableFrom(baseType);

        Sa.ShouldBeTrue(actual, $"the element with baseType {baseType} type expected implement the \"{expected}\" interface");
    }

    [TestMethod, Description("Can get a collection of visible web elements")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetVisibleElements()
    {
        var by = By.CssSelector("button");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElements<Button>(out var buttons, By.CssSelector("button[type='button']"))
            .FindWebElement<Divider>(By.Id("first_div"))
            .WrappedElement;
        var actual = parent
            .GetVisibleElements(SeleniumBaseInstance, by)
            .Select(e => e.Text)
            .ToList();
        var expected = buttons.Select(e => e.Text).ToList();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can get a collection of visible web elements by text")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetVisibleElementsByText()
    {
        var by = By.CssSelector("li");
        var listItem = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<UnOrderedList>(out var parent, By.TagName("ul"))
            .FindWebElements<ListItem>(by, parent)
            .PickRandom();
        var expected = listItem.Text;
        var actual = parent
            .WrappedElement
            .GetVisibleElementsByText(SeleniumBaseInstance, by, expected)
            .FirstOrDefault()?
            .Text;

        Sa.ShouldNotBeNull(actual!);
        Sa.ShouldBeEquivalentTo(actual!, expected);
    }

    [TestMethod, Description("Can find an IWebElement within the current context")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetWebElement()
    {
        var by = By.CssSelector("li");
        var listItem = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElements<ListItem>(By.CssSelector("ul > li"))
            .PickRandom();
        var context = listItem.GetParentElement<ListItem>().WrappedElement;
        var actual = context.GetWebElement(by);

        Sa.ShouldNotBeNull(actual, $"because the element located by \"{by.Criteria}\" was not expected to be null");
    }

    [TestMethod, Description("GetWebElement can throw \"NoSuchElementException\"")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetWebElementCanThrowNoSuchElementException()
    {
        var context = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<UnOrderedList>(By.CssSelector("ul"))
            .WrappedElement;

        FluentActions.Invoking(() => context.GetWebElement(SeleniumBaseInstance, By.CssSelector("li:nth-child(9)")))
            .Should()
            .Throw<NoSuchElementException>();
    }

    [TestMethod, Description("Can get a WebElement once it is displayed on the page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetWebElementOnceVisible()
    {
        var by = By.CssSelector("a#anchor");
        var err = $"An exception was not expected using the selector \"{by.Criteria}\" to locate an element";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"))
            .ClickLink();
        FluentActions.Invoking(() => WebDriver.GetWebElementOnceVisible(SeleniumBaseInstance, by))
            .Should()
            .NotThrow(err);
    }

    [TestMethod, Description("Can get a collection of WebElements once they are displayed on the page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetWebElements()
    {
        var by = By.CssSelector("a");
        var err = $"An exception was not expected using the selector \"{by.Criteria}\" to locate an element";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"))
            .ClickLink(true);
        FluentActions.Invoking(() => WebDriver.GetWebElements(SeleniumBaseInstance, by))
            .Should()
            .NotThrow(err);
    }

    [TestMethod, Description("Can get a collection of WebElements once they are displayed on the page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void GetWebElementsOnceVisible()
    {
        IEnumerable<IWebElement>? actual = null;
        var by = By.ClassName("redbox");
        var err = $"An exception was not expected using the selector \"{by.Criteria}\" to locate an element";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.Id("adder"))
            .ClickButton();
        FluentActions.Invoking(() => actual = WebDriver.GetWebElementsOnceVisible(SeleniumBaseInstance, by))
            .Should()
            .NotThrow(err);
        Sa.ShouldNotBeEmpty(actual!.ToList(), $"because using the selector \"{by.Criteria}\" was expected to return a collection of elements");
    }

    [TestMethod, Description("Can wait for animation")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.SearchContext, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForAnimationSearchContext()
    {
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElements<Button>(By.CssSelector("div > button"))
            .PickRandom();

        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow();
        return;
        void Operation()
        {
            button.MouseOver();
            button.WaitForAnimation(QuickTimeout);
        }
    }
}