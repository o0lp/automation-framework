#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.Tests.TestEnumerations;
using static Bogus.DataSets.Name;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ExtensionsTests;

[TestClass]
public sealed class SeleniumBaseExtensionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can wait until alert is visible")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void AlertIsVisible()
    {
        try
        {
            FrameworkTestsView
                .TriggerJavascriptAlert();
            Sa.AlertShouldBeVisible("because an alert was expected to be visible on the current page");
        } finally
        {
            SeleniumBaseInstance.GetVisibleAlert()?.CloseBrowserAlert();
        }
    }

    [TestMethod, Description("Can change browser zoom")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ChangeBrowserZoom()
    {
        try
        {
            var expected = $"{Randomization.GetRandomInt(49, 75)}%";
            SeleniumBaseInstance.ChangeBrowserZoom(expected);

            var actual = SeleniumBaseInstance.GetBrowserZoom();
            Sa.ShouldBeEquivalentTo(actual, expected, $"because the actual zoom is {actual} and was expected to be {expected}");
        } finally
        {
            SeleniumBaseInstance.ChangeBrowserZoom();
        }
    }

    [TestMethod, Description("Can close browser alerts")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CloseBrowserAlert()
    {
        try
        {
            for (var i = 0; i < 3; i++)
            {
                FrameworkTestsView
                    .TriggerJavascriptAlert();

                switch (i)
                {
                    case 0:
                        if (SeleniumBaseInstance.AlertIsVisible())
                        {
                            SeleniumBaseInstance.CloseBrowserAlert();
                        }

                        break;
                    case 1:
                        if (SeleniumBaseInstance.WebDriver.AlertIsVisible())
                        {
                            SeleniumBaseInstance.CloseBrowserAlert();
                        }

                        break;
                    case 2:
                        SeleniumBaseInstance.GetVisibleAlert().CloseBrowserAlert();
                        break;
                }
            }
        } finally
        {
            SeleniumBaseInstance.GetVisibleAlert()?.CloseBrowserAlert();
        }
    }

    [TestMethod, Description("Should allow forward click of mouse")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CloseTab()
    {
        FrameworkTestsView
            .RetrieveCurrentWindowHandle(out var expected)
            .OpenLinkInNewTab();
        SeleniumBaseInstance.CloseTab(true);

        var actual = FrameworkTestsView
            .GetCurrentWindowHandle;
        Sa.ShouldBeEquivalentTo(actual, expected, $"the handle of the current tab \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should allow forward click of mouse")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CloseTabFromHandle()
    {
        FrameworkTestsView
            .RetrieveCurrentWindowHandle(out var expected)
            .OpenLinkInNewTab();
        FrameworkTestsView
            .RetrieveCurrentWindowHandle(out var handle);

        FluentActions.Invoking(() => SeleniumBaseInstance.CloseTab(handle))
            .Should()
            .NotThrow($"because closing the tab with handle: {expected} ] was not expected to cause an exception");

        var actual = FrameworkTestsView
            .GetCurrentWindowHandle;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the handle of the current tab \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can perform an action that will result in a transition/update of the DOM")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void DoPageTransition()
    {
        var testStep = $"because transitioning to the {AvailablePageLinks.AvailablePagesIndex.RelativePath} page was not expected to cause an exception";

        FluentActions.Invoking(() => SeleniumBaseInstance.DoPageTransition(TransitionAction))
            .Should()
            .NotThrow(testStep);

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.AvailablePagesIndex.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"because the current web page title \"{actual}\" was expected to be \"{expected}\"");
        return;
        void TransitionAction() => FrameworkTestsView.OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);
    }

    [TestMethod, Description("Can check if elements are present using a collection of locators")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementsPresent()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);

        var locators = new List<(By, string)>
        {
            (By.LinkText(AvailablePageLinks.ActualXhtmlPage.RelativePath), AvailablePageLinks.ActualXhtmlPage.RelativePath),
            (By.LinkText(AvailablePageLinks.ClickRtl.RelativePath), AvailablePageLinks.ClickRtl.RelativePath),
            (By.LinkText(AvailablePageLinks.XhtmlTest.RelativePath), AvailablePageLinks.XhtmlTest.RelativePath)
        };
        var actual = SeleniumBaseInstance.ElementsPresent(locators);

        Sa.ShouldBeTrue(actual);
    }

    [TestMethod, Description("Can use the automaton base instance to execute Javascript on the current webpage")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteJavascript()
    {
        const string getBackgroundColor = "return document.body.style.backgroundColor;";
        const string setBackgroundColor = "document.body.style.backgroundColor = '{0}';";
        var expected = CollectionsData.HtmlColorNamesList.PickRandom().ColorName;

        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.ExecuteJavascript(setBackgroundColor.FormatWith(expected)));

        var actual = WebDriver.ExecuteJavascript<string>(getBackgroundColor);

        Sa.ShouldBeEquivalentTo(actual, expected);
        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.ExecuteJavascript(setBackgroundColor.FormatWith("")));
    }

    [TestMethod, Description("Can use the automaton base instance to execute Javascript on the current webpage")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteJavascriptWithReturn()
    {
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElements<Hyperlink>(AvailablePagesFilteredLinksBy)
            .PickRandom();
        var href = expected.Href.Split("/").Last();
        var script = $"return document.querySelector(\"a[href*='{href}']\");";
        var actual = SeleniumBaseInstance.ExecuteJavascript<Hyperlink>(script);

        Sa.ShouldBeEquivalentTo(actual.LinkText, expected.LinkText);
    }

    [TestMethod, Description("Can deal with elements on pages that leverage the React client library, for which the virtual DOM can/does play havoc with maintaining elements at runtime.")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ExecuteOperationOnIWebControl()
    {
        var by = By.CssSelector("input.input-field.half-width");
        var condition = new Func<IWebDriver, bool>(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by));
        var gender = EnumHelpers.RandomEnum<Gender>();
        var rndNames = new RandomNames();
        var expected = rndNames.GetFirstName(gender);

        var textBox = FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.REFLECT_URL)
            .WaitForThisCondition(condition, IntermediateTimeout, SuperFastTimeout)
            .FindWebElements<TextBox>(by)
            .First();

        // setting a name in the input element
        textBox.SendKeys(expected);
        // refresh the page
        WebDriver.Navigate().Refresh();
        // textBox is now stale
        FluentActions.Invoking(Operation)
            .Should()
            .NotThrow<StaleElementReferenceException>();

        var actual = FrameworkTestsView
            .FindWebElements<TextBox>(by)
            .First()
            .Value;

        Sa.ShouldBeEquivalentTo(actual, expected);
        return;
        bool Operation() => SeleniumBaseInstance.ExecuteOperationOnWebElement(textBox, by, _ =>
        {
            var e = WebDriver.GetElement(by);
            e.SendKeys(expected);
            this.WriteEvent(LogEventType.Information, $"Value: {e.GetDomAttribute("value")}");
        });
    }

    [TestMethod, Description("Can find visible element")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void FindVisibleElement()
    {
        var by = By.CssSelector("#div_1 > span");
        var testStep = $"because the element located by \"{by.Criteria}\" was expected to be visible";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CssVisibilityProperty);
        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.FindVisibleElement(by), testStep);
        Sa.ShouldBeVisible(by);
    }

    [TestMethod, Description("Can perform a forward click of the mouse")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ForwardMouseClick()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .OpenAvailablePageInNewTab(AvailablePageLinks.MouseInteraction)
            .FindWebElement<Hyperlink>(By.CssSelector("a#click"))
            .ClickOnLink(true);
        WebDriver.Navigate().Back();
        SeleniumBaseInstance.DoPageTransition(MouseClickAction);

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.WeArriveHere.Description();
        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        return;
        void MouseClickAction() => SeleniumBaseInstance.ForwardMouseClick();
    }

    [TestMethod, Description("Can get a reference to an Alert")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetAlert()
    {
        try
        {
            FrameworkTestsView
                .TriggerJavascriptAlert();
            Sa.ShouldNotThrowException(Operation, "because the operation was not expected to cause an exception");
            return;
            void Operation() => SeleniumBaseInstance.GetAlert(MediumFastTimeout, FastTimeout).CloseBrowserAlert();
        } finally
        {
            SeleniumBaseInstance.GetVisibleAlert(QuickTimeout, SuperFastTimeout)?.CloseBrowserAlert();
        }
    }

    [TestMethod, Description("Can get the name of the current browser process by name")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetBrowserProcessByName()
    {
        var expected = SeleniumBaseInstance.DriverType.Description();
        var processName = SeleniumBaseInstance.GetBrowserProcessByName().ProcessName;
        var actual = processName.HasValue(expected);

        Sa.ShouldBeTrue(actual, $"because the name of the returned process was \"{processName}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Can get a reference to an element")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetElement()
    {
        var by = By.CssSelector("body > div");
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<ElementBase>(by)
            .GetType();
        var element = SeleniumBaseInstance.GetElement<ElementBase>(by);
        var actual = element.GetType().IsAssignableFrom(expected);

        Sa.ShouldBeTrue(actual, $"the element located by {by.Criteria} was expected to be visible");
    }

    [TestMethod, Description("Can get a reference to an element referencing an IWebElement")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementCanThrowNoSuchElementException()
    {
        var findsBy = By.CssSelector("ul > li:last-child > a:nth-child(0)");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);
        Sa.ShouldThrowException<NoSuchElementException>(TestAction, $"the element located by \"{findsBy.Criteria}\" does not exist and was expected to throw a NoSuchElementException");
        return;
        void TestAction() => SeleniumBaseInstance.GetElement<Hyperlink>(findsBy);
    }

    [TestMethod, Description("Can get a reference to a collection of elements referencing an IWebElement")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetElements()
    {
        var by = By.CssSelector("div > button");
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElements<Hyperlink>(by)
            .Count;

        Sa.ShouldBe(SeleniumBaseInstance.GetElements<Button>(by).Count, expected);
    }

    [TestMethod, Description("Can get a reference to a collection of elements by referencing the parent element")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementsFromParentElement()
    {
        ICollection<Button>? actual = null;
        var by = By.CssSelector("button");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElements<Button>(out var expected, By.CssSelector("div > button"))
            .FindWebElement<Divider>(By.CssSelector("div"));

        Sa.ShouldNotThrowException(() => actual = SeleniumBaseInstance.GetElements<Button>(by, parent));
        Sa.ShouldNotBeNull(actual!, "because the collection of button elements was not expected to be empty");
        Sa.ShouldBe(actual!.Count, expected.Count);
        Sa.ShouldBeOfType(actual.PickRandom(), typeof(Button));
    }

    [TestMethod, Description("Can get a reference to a collection of elements referencing an IWebElement from the parent element")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetElementsFromParentWrappedElement()
    {
        ICollection<Button>? actual = null;
        var by = By.CssSelector("button");
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElements<Divider>(out var expected, By.CssSelector("div > button"))
            .FindWebElement<Button>(By.CssSelector("div"))
            .WrappedElement;

        Sa.ShouldNotThrowException(() => actual = SeleniumBaseInstance.GetElements<Button>(parent, by));
        Sa.ShouldNotBeNull(actual!, "because the collection of button elements was not expected to be empty");
        Sa.ShouldBe(actual!.Count, expected.Count);
        Sa.ShouldBeOfType(actual.PickRandom(), typeof(Button));
    }

    [TestMethod, Description("Can get a reference to a visible alert")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetVisibleAlert()
    {
        try
        {
            var phrase = RandomPhrases.GenerateLoremPhrase();

            FrameworkTestsView
                .TriggerJavascriptAlert(phrase);
            Sa.ShouldNotThrowException(Operation, "because the operation was not expected to cause an exception");
            return;
            void Operation() => SeleniumBaseInstance.GetVisibleAlert(ShortTimeout, SuperFastTimeout).CloseBrowserAlert();
        } finally
        {
            SeleniumBaseInstance.GetVisibleAlert()?.CloseBrowserAlert();
        }
    }

    [TestMethod, Description("Can get a reference to a elements by text")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void GetVisibleElementsByTextSimple()
    {
        var expected = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("ul > li:first-child"))
            .Text;
        var actual = SeleniumBaseInstance
            .GetVisibleElementsByText(By.CssSelector("ul > li"), expected)
            .Select(e => e.Text)
            .ToList();

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can invoke an action then wait for the page to load")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void InvokeActionAndWaitForAngularPageToLoad()
    {
        const string userName = "tomsmith";
        const string password = "SuperSecretPassword!";
        var signInButtonBy = By.CssSelector("button > i[class*='sign-in']");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LoginPage)
            .GetWebElement<TextInput>(out var userNameInput, By.CssSelector("input#username"))
            .GetWebElement<TextInput>(out var passwordInput, By.CssSelector("input#password"))
            .GetWebElement<Button>(out var signInButton, signInButtonBy);

        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.InvokeActionAndWaitForAngularPageToLoad(ClickAction), "because the operation was not expected to cause an exception");
        return;
        void ClickAction()
        {
            userNameInput.EnterValueByScript(userName);
            passwordInput.EnterValueByScript(password);
            signInButton.JScriptClick();
            signInButtonBy.WaitUntilNoLongerVisible(SeleniumBaseInstance, ShortTimeout, FastTimeout);
        }
    }

    [TestMethod, Description("Can invoke an action then wait for condition")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void InvokeActionAndWaitForCondition()
    {
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.CssSelector("input#adder"));
        var by = By.CssSelector("div#box0");
        var condition = new Func<IWebDriver, bool>(_ => by.DoesElementExist(SeleniumBaseInstance));

        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.InvokeActionAndWaitForCondition(ClickAction, condition), "because the operation was not expected to cause an exception");
        Sa.ShouldBeTrue(by.ElementExists(SeleniumBaseInstance), $"because the element located by \"{by.Criteria}\" was expected to exist");
        return;
        void ClickAction() => button.JScriptClick();
    }

    [TestMethod, Description("Can check whether JQuery is defined")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void JQueryIsUnDefined()
    {
        var actual = SeleniumBaseInstance.JQueryIsUnDefined();

        Sa.ShouldBeTrue(actual, "because JQuery was expected to be undefined");
    }

    [TestMethod, Description("Can move by offset")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void MoveByOffset()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction);
        SeleniumBaseInstance.MoveToPointInViewport(8, 12);
        SeleniumBaseInstance.MoveByOffset(13, 15);

        var result = FrameworkTestsView
            .FindWebElement<Span>(By.CssSelector("span#absolute-location"))
            .Text
            .Split(", ");
        var assertions = new[]
        {
            Math.Abs(int.Parse(result[0]) - 21) < 2,
            Math.Abs(int.Parse(result[1]) - 27) < 2
        };

        assertions.ForEach(act => Sa.ShouldBeTrue(act, "was unable to move by offset from pointer location"));
    }

    [TestMethod, Description("Can move by offset and click from current pointer location")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void MoveByOffsetAndClick()
    {
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Button>(By.Id("second_button"));
        var location = button.Location;
        var x = location.X;
        var y = location.Y;

        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.MoveByOffsetAndClick(x, y);
    }

    [TestMethod, Description("Can move by offset from current pointer location")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void MoveToPointInViewport()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction);
        SeleniumBaseInstance.MoveToPointInViewport(8, 12);
        SeleniumBaseInstance.MoveByOffset(13, 15);

        var result = FrameworkTestsView
            .FindWebElement<Span>(By.CssSelector("span#absolute-location"))
            .Text
            .Split(", ");
        var assertions = new[]
        {
            Math.Abs(int.Parse(result[0]) - 21) < 2,
            Math.Abs(int.Parse(result[1]) - 27) < 2
        };

        assertions.ForEach(act => Sa.ShouldBeTrue(act, "was unable to move by offset from pointer location"));
    }

    [TestMethod, Description("Can move mouse to location relative to body of page")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void MoveToLocation()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MousePositionTracker)
            .MoveTo(50, 100)
            .GetWebElement<ElementBase>(out var header, By.CssSelector("#status"))
            .VerifyMatchingCoordinates(Sa, header, 40, 20);
    }

    [TestMethod, Description("Can move mouse to location and click on page")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void MoveToLocationAndClick()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .RetrieveWebPageTitle(out var expected)
            .FindWebElement<ElementBase>(By.Id("first_link"));
        var location = hyperlink.Location;
        var x = location.X;
        var y = location.Y;

        SeleniumBaseInstance.DoPageTransition(Operation);

        var actual = FrameworkTestsView.GetWebPageTitle;

        Sa.ShouldNotBeEquivalentTo(actual, expected);
        return;
        void Operation() => SeleniumBaseInstance.MoveToLocationAndClick(x, y);
    }

    [TestMethod, Description("Can navigate to the specified uri")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework)]
    public void NavigateToUriSettingPageLoadTimeout()
    {
        var uri = new Uri(FrameworkTestingSettings.UPMC_HEALTH_PLAN_URL);

        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.NavigateToUri(uri, MediumTimeout);
    }

    [TestMethod, Description("Can navigate to the maternity page and verify active navigation link exists")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework)]
    public void VerifyAgentBrowserSizeForMaternityPageActiveNavigationLink()
    {
        // This page will change what is shown based on browser size,
        // so this test is to verify that the browser is properly resized to show the active navigation link for the maternity page.
        // If the browser is not resized properly, then the active navigation link will not be visible and the test will fail when it tries to find the element.
        var uri = new Uri($"{FrameworkTestingSettings.UPMC_HEALTH_PLAN_URL}/maternity");
        SeleniumBaseInstance.NavigateToUri(uri, MediumTimeout);
        var element = By.CssSelector("a[aria-current='page'][href='/maternity']");
        Sa.ShouldBeTrue(element.ElementExists(SeleniumBaseInstance), "Browser is expanded to see links");
    }

    [TestMethod, Description("Can navigate to the specified uri")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void NavigateToUri()
    {
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.NavigateToUri(new Uri("https://practicesoftwaretesting.com/"));
    }

    [TestMethod, Description("Can navigate to the specified url")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void NavigateToUrl()
    {
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.NavigateToUrl("https://practicesoftwaretesting.com/");
    }

    [TestMethod, Description("Can open web link in a new tab")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void OpenLinkInNewTab()
    {
        var link = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"))
            .Href;

        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldBe(FrameworkTestsView.GetListOfWindowHandles.Count, 2);
        WebDriver.CloseTab();
        return;
        void TestActions() => SeleniumBaseInstance.OpenLinkInNewTab(link);
    }

    [TestMethod, Description("Can open a blank tab in the current browser")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void OpenNewTab()
    {
        var expected = WebDriver.WindowHandles.Count;

        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldBeGreaterThan(WebDriver.WindowHandles.Count, expected);
        SeleniumBaseInstance.CloseTab(WebDriver.CurrentWindowHandle);
        return;
        void TestActions() => SeleniumBaseInstance.OpenNewTab();
    }

    [TestMethod, Description("Can monitor for events from the browser's JavaScript engine")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void StartJavaScriptEngineMonitor()
    {
        var messages = new List<string>();
        var textArea = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LogEntryAdded)
            .FindWebElement<TextArea>(By.TagName("textarea"));

        using var monitor = StartMonitor();
        var waitFor = new Func<IWebDriver, bool>(_ => messages is not null && messages.IsNotEmpty());

        monitor.JavaScriptConsoleApiCalled += (_, e) =>
        {
            messages.Add(e.MessageContent!);
        };
        monitor.StartEventMonitoring().AsTaskResultAsync();
        FrameworkTestsView
            .FindWebElements<Button>(By.CssSelector("button.button"))
            .ForEach(btn => btn.ClickButton());
        SeleniumBaseInstance.WaitFor(waitFor, QuickTimeout, SuperFastTimeout);
        monitor.StopEventMonitoring();
        Sa.ShouldNotBeEmpty(messages, "because the collection of messages was not expected to be empty");

        var actual = WebDriver
            .Manage()
            .Logs
            .GetLog(LogType.Browser)
            .Select(x => x.Message)
            .ToList();
        var expected = textArea.Value.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).PickRandom();

        Sa.ShouldContainEquivalentOf(actual, expected);
        return;

        IJavaScriptEngine StartMonitor()
        {
            try
            {
                return SeleniumBaseInstance.StartJavaScriptEngineMonitor(ref messages);
            } catch (TestException ex) when (ex.InnerException is WebDriverException { InnerException: WebDriverException protocolException } &&
                protocolException.Message.Contains("DevTools version is not in the supported range", StringComparison.Ordinal))
            {
                Assert.Inconclusive($"JavaScript monitoring cannot run with this browser and Selenium combination. {protocolException.Message}");
                throw;
            }
        }
    }

    [TestMethod, Description("Can wait for specified condition")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitFor()
    {
        var by = By.CssSelector("div.label");
        var expected = GeneralExtensions.GetNewGuidAsString();
        var radio = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AjaxyPage)
            .GetWebElement<TextBox>(out var typer, By.Name("typer"))
            .GetWebElement<Button>(out var submit, By.CssSelector("input[type=submit]"))
            .FindWebElements<RadioButton>(By.CssSelector("input[type='radio']"))
            .PickRandom();
        var condition = new Func<IWebDriver, bool>(_ => FrameworkTestsView.FindWebElements<Divider>(by).Any(d => d.Text.HasValue(expected)));

        typer.SetValue(expected);
        radio.Select();
        submit.WrappedElement.Submit();
        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, QuickTimeout), "because the operation was not expected to cause an exception");
    }

    [TestMethod, Description("Can wait for required elements to exist in the DOM")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForAllElements()
    {
        const int expected = 7;
        var actual = 0;
        var by = By.CssSelector("frameset > frame");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElement<Hyperlink>(By.CssSelector($"a[href*='{AvailablePageLinks.FrameSet.RelativePath}"))
            .ClickOnLink();
        Sa.ShouldNotThrowException(() => actual = TestActions(), "because the operation was not expected to cause an exception");
        Sa.ShouldBe(actual, expected, $"because the actual count {actual} of elements located by \"{by.Criteria}\" should be \"{expected}\"");
        return;
        int TestActions()
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by));
            SeleniumBaseInstance.WaitFor(condition);
            return FrameworkTestsView.FindWebElements<ElementBase>(by).Count;
        }
    }

    [TestMethod, Description("Can wait for Angular to finish processing current requests")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForAngular()
    {
        FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.ANGULAR_DEV_URL);
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.WaitForAngular();
    }

    [TestMethod, Description("Can wait for specified condition")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForCondition()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElements<Hyperlink>(By.CssSelector("a"))
            .FirstOrDefault();
        var condition = new Func<IWebDriver, IWebElement>(ExpectedConditions.ElementToBeClickAble(hyperlink));

        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.WaitForCondition(condition, MediumFastTimeout, SuperFastTimeout);
    }

    [TestMethod, Description("Can wait for a condition to return the expected response using generics")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForConditionGeneric()
    {
        Button? actual = null;
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage);

        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldNotBeNull(actual!, $"because the expected button element should be displayed and enabled");
        return;
        void TestActions()
        {
            var by = By.CssSelector("#myButton");
            var condition = new Func<IWebDriver, Button?>(_ => FrameworkTestsView
                .FindWebElements<Button>(by).
                FirstOrDefault(btn => btn is { Displayed: true, Disabled: false }));
            actual = SeleniumBaseInstance.WaitForCondition<Button?>(condition);
        }
    }

    [TestMethod, Description("Can wait for specified condition, ignoring exceptions")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.WebDriver, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForConditionIgnoringExceptions()
    {
        var condition = new Func<IWebDriver, bool>(d => d.GetWebElements(SeleniumBaseInstance, AvailablePagesLinksBy).All(x => x.Enabled));
        var ignoredExceptions = new[] { typeof(NoSuchElementException), typeof(StaleElementReferenceException) };

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.WaitForConditionIgnoringExceptions(condition, ignoredExceptions, MediumFastTimeout, SuperFastTimeout);
    }

    [TestMethod, Description("Can wait for JQuery to finish loading")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForJQueryToLoad()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .GetWebElement<ElementBase>(out _, By.CssSelector("body"));
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.WaitForJQueryToLoad();
    }

    [TestMethod, Description("Can wait for HTTP GET operation that loads the page to complete")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForPageIdleState()
    {
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            FrameworkTestsView.OpenAvailablePage(AvailablePageLinks.SlowLoadingIframes);
            this.WaitForPageIdleState(MediumTimeout);
        }
    }

    [TestMethod, Description("Can wait for page to load")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForPageToLoad()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction);
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.WaitForPageToLoad();
    }

    [TestMethod, Description("Can wait for an element to become stale")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitForStaleElement()
    {
        var by = By.CssSelector("a");
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(by);
        var testStep = $"the hyperlink located by \"{by.Criteria}\" was expected to go stale, and not throw an exception";

        Sa.ShouldNotThrowException(TestActions, testStep);
        return;
        void TestActions()
        {
            hyperlink.ClickOnLink();
            this.WaitForStaleElement(hyperlink.WrappedElement);
        }
    }

    [TestMethod, Description("Can wait until a specified condition is met")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntil()
    {
        var by = By.CssSelector("a#normal");
        var condition = new Func<IWebDriver, bool>(_ => by.ElementIsVisible(SeleniumBaseInstance));
        var testStep = $"because execution should wait until the element located by \"{by.Criteria}\" is visible";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.Id("first_link"))
            .ClickOnLink();
        Sa.ShouldNotThrowException(TestActions, testStep);
        return;
        void TestActions() => this.WaitUntil(condition);
    }

    [TestMethod, Description("Can wait until an alert is present in the DOM")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilAlertIsPresent()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AlertHtml)
                .FindWebElement<Button>(By.TagName("button"))
                .ClickButton();
            Sa.ShouldNotThrowException(TestActions);
            return;
            void TestActions() => this.WaitUntilAlertIsPresent(SuperShortTimeout, SuperFastTimeout);
        } finally
        {
            SeleniumBaseInstance.GetVisibleAlert()?.CloseBrowserAlert();
        }
    }

    [TestMethod, Description("Can wait until an alert is present in the DOM")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilAlertIsVisible()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.SlowLoadingAlert)
                .FindWebElement<Button>(By.TagName("button"))
                .ClickButton();
            Sa.ShouldNotThrowException(TestActions);
            return;
            void TestActions() => SeleniumBaseInstance.WaitUntilAlertIsVisible(SuperShortTimeout, SuperFastTimeout);
        } finally
        {
            SeleniumBaseInstance.GetVisibleAlert()?.CloseBrowserAlert();
        }
    }

    [TestMethod, Description("Can wait until angular is ready")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilAngularIsReady()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.WaitUntilAngularIsReady();
    }

    [TestMethod, Description("Can wait until the page is ready")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilDocumentIsReady()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.WaitUntilDocumentIsReady();
    }

    [TestMethod, Description("Can wait until JQuery is ready")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilJQueryIsReady()
    {
        FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.THE_INTERNET_URL);
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => SeleniumBaseInstance.WaitUntilJQueryIsReady();
    }

    [TestMethod, Description("Can wait for an element to become stale")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitUntilStaleExtensions()
    {
        var by = By.CssSelector("first_button");
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"))
            .ClickOnLink(true);
        var testStep = $"the hyperlink located by \"{by.Criteria}\" was expected to go stale, and not throw a WebDriverTimeoutException";

        Sa.ShouldNotThrowException<WebDriverTimeoutException>(Operation, testStep);
        return;
        void Operation()
        {
            hyperlink.ClickOnLink();
            SeleniumBaseInstance.WaitUntilStale(by);
        }
    }

    [TestMethod, Description("Can wait while angular components are loading")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitWhileAngularComponentsAreLoading()
    {
        FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.ANGULAR_JS_SEARCH_FILTER_URL);
        Sa.ShouldNotThrowException(SeleniumBaseInstance.WaitWhileAngularComponentsAreLoading, "because the operation was not expected to cause an exception");
    }

    [TestMethod, Description("Can wait while angular legacy components are loading")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitWhileAngularLegacyComponentsAreLoading()
    {
        FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.ANGULAR_JS_URL);
        Sa.ShouldNotThrowException(SeleniumBaseInstance.WaitWhileAngularLegacyComponentsAreLoading, "because the operation was not expected to cause an exception");
    }

    [TestMethod, Description("Can wait while angular loads")]
    [TestCategory<TestTrait>(TestTrait.AutomationBase, TestTrait.Extensions, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void WaitWhileAngularLoads()
    {
        FrameworkTestsView
            .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.ANGULAR_JS_FORM_URL);
        Sa.ShouldNotThrowException(SeleniumBaseInstance.WaitWhileAngularLoads, "because the operation was not expected to cause an exception");
    }
}