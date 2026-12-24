#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using LogLevel = OpenQA.Selenium.LogLevel;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class WebDriverExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can check if an alert is visible")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckAlertIsVisible()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AlertsHtml)
                .FindWebElement<Hyperlink>(By.CssSelector("#alert"))
                .ClickOnLink();
            FluentActions.Invoking(WaitAction)
                .Should()
                .NotThrow();
            return;
            void WaitAction()
            {
                var condition = new Func<IWebDriver, bool>(d => d.AlertIsVisible());
                SeleniumBaseInstance.WaitFor(condition);
                Sa.AlertShouldBeVisible();
            }
        } finally
        {
            SeleniumBaseInstance.GetVisibleAlert()?.CloseBrowserAlert();
        }
    }

    [TestMethod, Description("Can check the addition of log entries to browser logs")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanCheckBrowserLogEntries()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LogEntryAdded)
            .FindWebElement<Button>(By.Id("consoleLog"))
            .Click();
        FluentActions.Invoking(this.CheckBrowserLogs)
            .Should()
            .NotThrow();
    }

    [TestMethod, Description("Can close the current browser tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanCloseBrowserTab()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .RetrieveWebPageTitle(out var expected)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("a"))
            .DoPageTransitionAfterAction(Operation);
        FluentActions.Invoking(() => WebDriver.CloseTab())
            .Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(FrameworkTestsView.GetWebPageTitle, expected);
        return;
        void Operation() => hyperlink.ControlClickOnLinkToOpenInNewTab();
    }

    [TestMethod, Description("Can close the current window")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanCloseWindow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .RetrieveCurrentWindowHandle(out var expectedWindowHandle)
            .OpenAvailablePageInNewWindow(AvailablePageLinks.XhtmlTest)
            .RetrieveCurrentWindowHandle(out var actualWindowHandle);

        Sa.ShouldNotBeEquivalentTo(actualWindowHandle, expectedWindowHandle);
        WebDriver.CloseWindowHandle(actualWindowHandle);
        FrameworkTestsView
            .RetrieveCurrentWindowHandle(out actualWindowHandle);
        Sa.ShouldBeEquivalentTo(actualWindowHandle, expectedWindowHandle);
    }

    [TestMethod, Description("Can close all child windows")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanCloseWindows()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .RetrieveCurrentWindowHandle(out var expectedWindowHandle)
            .FindWebElements<Hyperlink>(AvailablePagesFilteredLinksBy)
            .First(l => l.Href.HasValue(AvailablePageLinks.XhtmlTest.RelativePath))
            .ShiftClickToOpenNewWindow();
        FrameworkTestsView
            .FindWebElements<Hyperlink>(AvailablePagesFilteredLinksBy)
            .First(l => l.Href.HasValue(AvailablePageLinks.DynamicHtml.RelativePath))
            .ShiftClickToOpenNewWindow();
        WebDriver.CloseChildBrowserWindows(expectedWindowHandle);
        FrameworkTestsView
            .RetrieveCurrentWindowHandle(out var actualWindowHandle);
        Sa.ShouldBeEquivalentTo(actualWindowHandle, expectedWindowHandle);
    }

    [TestMethod, Description("Can delete all cookies from the page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanDeleteCookies()
    {
        const string expected = "gouda";
        var cookie = new Dictionary<string, object>
        {
            { "name", "cheese" },
            { "value", expected },
            { "domain",  "www.selenium.dev" },
            { "secure", true }
        };
        var driver = WebDriver.WrappedDriver;

        if (SeleniumBaseInstance.DriverType is DriverTypes.Chrome)
        {
            ((ChromeDriver)driver).ExecuteCdpCommand("Network.setCookie", cookie!);
        }

        if (SeleniumBaseInstance.DriverType is DriverTypes.Edge)
        {
            ((EdgeDriver)driver).ExecuteCdpCommand("Network.setCookie", cookie!);
        } else
        {
            throw new NotSupportedException();
        }

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .DeleteAllCookies<FrameworkTestsView>();
        Sa.ShouldBeTrue(WebDriver.Manage().Cookies.AllCookies.IsEmpty());
    }

    [TestMethod, Description("Can delete all cookies from the page")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanDeleteSessionCookies()
    {
        const string expected = "gouda";
        var cookie = new Dictionary<string, object>
        {
            { "name", "cheese" },
            { "value", expected },
            { "domain",  "www.selenium.dev" },
            { "secure", true }
        };
        var driver = WebDriver.WrappedDriver;

        if (SeleniumBaseInstance.DriverType is DriverTypes.Chrome)
        {
            ((ChromeDriver)driver).ExecuteCdpCommand("Network.setCookie", cookie!);
        }

        if (SeleniumBaseInstance.DriverType is DriverTypes.Edge)
        {
            ((EdgeDriver)driver).ExecuteCdpCommand("Network.setCookie", cookie!);
        } else
        {
            throw new NotSupportedException();
        }

        FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.SELENIUM_HQ_URL);
        Sa.ShouldBeEquivalentTo(WebDriver.Manage().Cookies.GetCookieNamed("cheese")!.Value, expected);
        FluentActions.Invoking(SeleniumBaseInstance.WebDriver.DeleteAllCookies)
            .Should()
            .NotThrow();
        Sa.ShouldBeEmpty(WebDriver.Manage().Cookies.AllCookies);
    }

    [TestMethod, Description("Can click on sucker fish style menu")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanExecuteJavascript()
    {
        const string getBackgroundColor = "return document.body.style.backgroundColor;";
        const string setBackgroundColor = "document.body.style.backgroundColor = '{0}';";
        var expected = CollectionsData.HtmlColorNamesList.PickRandom().ColorName;
        var actual = string.Empty;

        FluentActions.Invoking(() =>
        {
            WebDriver.ExecuteJavascript(setBackgroundColor.FormatWith(expected));
            return actual = WebDriver.ExecuteJavascript<string>(getBackgroundColor);
        }).Should()
            .NotThrow();
        Sa.ShouldBeEquivalentTo(actual, expected);
        WebDriver.ExecuteJavascript(setBackgroundColor.FormatWith(HtmlColorNames.White));
    }

    [TestMethod, Description("Can check the addition of log entries to browser logs")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetBrowserLogEntries()
    {
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LogEntryAdded)
            .FindWebElements<Button>(By.TagName("button"))
            .PickRandom();
        var dt = DateTime.UtcNow;
        var id = button.Id;
        var level = id switch
        {
            "consoleLog" => LogLevel.Info,
            _ => LogLevel.Severe
        };
        var expected = id switch
        {
            "consoleLog" => "Hello, world!",
            "consoleError" => "Console error has been created!",
            "jsException" => "adddlert is not defined",
            _ => "Error created in call to foo from bar"
        };

        button.WaitForAnimation(SuperFastTimeout);
        button.ClickButton();

        var actual = this
            .GetBrowserLogs(dt)
            .FirstOrDefault(l => l.Level.Equals(level) && l.Message.HasValue(expected));

        Sa.ShouldNotBeNull(actual!, $"the log was expected to contain a {level} event with the the message {expected}");
    }

    [TestMethod, Description("Should return original instance of WebDriver")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetOriginDriverFromWebControl()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.Id("first_button"))
            .GetWebDriverFromWebControl();

        Sa.ShouldBeAssignableTo<IWebDriver>(actual);
    }

    [TestMethod, Description("Should return original instance of WebDriver")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetOriginDriverFromWebElement()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.Id("first_button"))
            .WrappedElement
            .GetWebDriverFromWebElement();

        Sa.ShouldBeAssignableTo<IWebDriver>(actual);
    }

    [TestMethod, Description("Can return a shadow root reference as an argument to JavaScript")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetShadowRootWithJavaScript()
    {
        const string expected = nameof(IWebElement);
        const string js = "return document.querySelector('custom-checkbox-element').shadowRoot.querySelector('input');";
        var path = AvailablePageLinks.ShadowRootPageLink;

        FrameworkTestsView
            .OpenAvailablePage(path);

        var elementInShadow = WebDriver.ExecuteJavascript(js);
        var baseType = elementInShadow?.GetType();
        var actual = typeof(IWebElement).IsAssignableFrom(baseType);

        Sa.ShouldBeTrue(actual, $"the element with baseType {baseType} type expected implement the \"{expected}\" interface");
    }

    [TestMethod, Description("Can open web link in a new tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanOpenLinkInNewTab()
    {
        var link = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .RetrieveListOfWindowHandles(out var handles)
            .FindWebElements<Hyperlink>(By.CssSelector("ul > li > a"))
            .PickRandom()
            .Href;
        var initial = handles.Count;

        WebDriver = WebDriver.OpenLinkInNewTab(link);

        var actual = FrameworkTestsView.GetListOfWindowHandles.Count;

        Sa.ShouldBeGreaterThan(actual, initial);
        WebDriver.CloseTab();
    }

    [TestMethod, Description("Can open a new, blank tab in the current browser")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanOpenNewTab()
    {
        var expected = WebDriver.WindowHandles.Count;

        FluentActions.Invoking(() => WebDriver.OpenNewTab(SeleniumBaseInstance))
            .Should()
            .NotThrow();
        Sa.ShouldBeGreaterThan(WebDriver.WindowHandles.Count, expected);
        SeleniumBaseInstance.CloseTab(WebDriver.CurrentWindowHandle);
    }

    [TestMethod, Description("Can open web link in a new tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanPrintDriverLogsToTestLog()
    {
        var logTypes = new[] { BrowserLogTypes.Browser };

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);
        FluentActions.Invoking(() => this.PrintDriverLogsToConsole(WebDriver.Manage().Logs, logTypes))
            .Should()
            .NotThrow<Exception>();
    }

    [TestMethod, Description("Can set the geographical location of the web browser")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetBrowsersLocation()
    {
        const double latitude = 40.441560848317735;
        const double longitude = -79.99469747457852;

        FluentActions.Invoking(() => WebDriver.SetGeographicLocation(latitude, longitude))
            .Should()
            .NotThrow<Exception>();
    }

    [TestMethod, Description("Can set the size of the web browser")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetBrowserWindowSizeByHeightAndWidth()
    {
        var window = WebDriver.Manage().Window;
        try
        {
            window.Maximize();
            var maximum = window.Size;
            var width = Math.Min(800, maximum.Width * 3 / 4);
            var height = Math.Min(600, maximum.Height * 3 / 4);

            WebDriver.SetBrowserWindowSize(width, height);
            var actual = window.Size;

            const int tolerance = 16;
            Assert.IsTrue(Math.Abs(actual.Width - width) <= tolerance && Math.Abs(actual.Height - height) <= tolerance &&
                          actual.Width < maximum.Width && actual.Height < maximum.Height,
                $"Browser window resize failed (tolerance: {tolerance}px). Maximized: {maximum.Width}x{maximum.Height}; " +
                $"requested: {width}x{height}; actual: {actual.Width}x{actual.Height}.");
        } finally
        {
            window.Maximize();
        }
    }

    [TestMethod, Description("Can set the size of the web browser")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetBrowserWindowSizeByScaleFactor()
    {
        var expected = WebDriver.Manage().Window.Size;

        WebDriver.WrappedDriver.SetBrowserWindowSize(false, 0.6);

        var actual = WebDriver.Manage().Window.Size;

        Sa.ShouldBeLessThan(actual.Height, expected.Height);
        Sa.ShouldBeLessThan(actual.Width, expected.Width);
        WebDriver.SetBrowserWindowSize(true);
    }

    [TestMethod, Description("Can set the size of the web browser")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetBrowserWindowSizeToMaximum()
    {
        WebDriver.WrappedDriver.SetBrowserWindowSize(false, 0.2);

        var expected = WebDriver.Manage().Window.Size;

        WebDriver.SetBrowserWindowSize(true);

        var actual = WebDriver.Manage().Window.Size;
        WebDriver.Manage().Window.Maximize();
        Sa.ShouldBeGreaterThan(actual.Height, expected.Height);
        Sa.ShouldBeGreaterThan(actual.Width, expected.Width);
        WebDriver.SetBrowserWindowSize(true);
    }

    [TestMethod, Description("Can switch to newly opened tabs")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanSwitchToTab()
    {
        const string expected = "Switched to new tab";
        var actual = string.Empty;
        var op = new Func<string>(() => expected);
        var body = FrameworkTestsView
            .FindWebElement<ElementBase>(By.TagName("body"));

        FluentActions.Invoking(() => actual = WebDriver.SwitchToTab(ControlAction, op, SuperShortTimeout, false))
            .Should()
            .NotThrow();

        var testStep = $"because the result of switching to a new tab was \"{actual}\" and expected to be \"{expected}\"";

        Sa.ShouldBeEquivalentTo(actual, expected, testStep);
        return;
        void ControlAction() => body.ExecuteJavascriptOnElement("window.open('about:blank');");
    }

    [TestMethod, Description("Can simulate moving the mouse beyond the border of the browser")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanTriggerMouseleaveEvent()
    {
        var by = By.CssSelector("div.modal-footer > p");
        var modalBy = By.CssSelector("div.modal-footer > p");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ExitIntent);
        FluentActions.Invoking(TriggerAction)
            .Should()
            .NotThrow();
        return;
        void ClickAction() => FrameworkTestsView.FindWebElementWhenVisible<ElementBase>(modalBy).Click();
        void TriggerAction()
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by));

            WebDriver.TriggerMouseleaveEvent();
            SeleniumBaseInstance.WaitFor(() => condition, ShortTimeout, SuperFastTimeout);
            SeleniumBaseInstance.DoPageTransition(ClickAction);
        }
    }

    [TestMethod, Description("Can wait for pseudo element to exists in the DOM")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanWaitForPseudoElement()
    {
        const string pseudoElement = "after";
        var by = By.TagName("h1");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements);
        FluentActions
            .Invoking(() => by.WaitForPseudoElement(SeleniumBaseInstance, pseudoElement))
            .Should()
            .NotThrow<WebDriverTimeoutException>();
    }

    [TestMethod, Description("Can wait for this condition")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void CanWaitForThisCondition()
    {
        var by = By.CssSelector("#no_such_element");
        var condition = new Func<bool>(() => by.ElementDoesNotExist(SeleniumBaseInstance));

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction);
        FluentActions.Invoking(() => WebDriver.WaitForThisCondition(condition, QuickTimeout, new WebDriverTimeoutException()))
            .Should()
            .NotThrow<WebDriverTimeoutException>();
        FluentActions.Invoking(() => WebDriver.WaitForThisCondition(condition, QuickTimeout, "the element should not exist"))
            .Should()
            .NotThrow<WebDriverTimeoutException>();
    }
}