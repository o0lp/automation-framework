using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.Tests.TestEnumerations;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class PageObjectsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can assert that there are no test warnings or errors")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanAssertNoTestWarningsAndErrors()
    {
        FrameworkTestsView
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            Sa.ShouldBe(1, 1);
            FrameworkTestsView.AssertTestWarningsAndErrors<FrameworkTestsView>(Sa);
        }
    }

    [TestMethod, Description("Can click on the specified web element")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanClickWebElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var by = By.CssSelector("#checkBox1");
            var actual = FrameworkTestsView
                .FindAndClickWebElement(by)
                .FindWebElement<Checkbox>(by)
                .Selected;

            Sa.ShouldBeTrue(actual, $"because the checkbox located by \"{by.Criteria}\" should be selected");
        }
    }

    [TestMethod, Description("Can close an alert that is present in the DOM")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanCloseBrowserAlert()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AlertHtml)
                .GetWebElement<Button>(out var button, By.CssSelector("#btn_1"))
                .VerifyTestActionsDoesNotThrow(Sa, TestActions);
            Sa.ShouldBeFalse(SeleniumBaseInstance.AlertIsVisible());
            return;
            void TestActions()
            {
                button.ClickButton();
                FrameworkTestsView.CloseBrowserAlert();
            }
        } finally
        {
            FrameworkTestsView.CloseBrowserAlert();
        }
    }

    [TestMethod, Description("Can close new browser windows opened during test execution")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanCloseBrowserWindow()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.AvailablePagesTable)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions)
                .RetrieveCurrentWindowHandle(out var actual);
            Sa.ShouldBe(actual, expected);
            return;
            void TestActions() => FrameworkTestsView.CloseWindow<FrameworkTestsView>();
        } finally
        {
            FrameworkTestsView.CloseWindow<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Can close new browser windows opened during test execution")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanCloseCurrentWindowTab()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .OpenAvailablePageInNewTab(AvailablePageLinks.AvailablePagesIndex)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions);
            Sa.ShouldBe(FrameworkTestsView.GetCurrentWindowHandle, expected);
            return;
            void TestActions() => FrameworkTestsView.CloseCurrentWindowTab();
        } finally
        {
            FrameworkTestsView.CloseCurrentWindowTab();
        }
    }

    [TestMethod, Description("Can close new browser tabs opened during test execution")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanCloseNewTab()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .OpenNewTab<FrameworkTestsView>()
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions, "closing the current browser tab should not throw and exception!")
                .RetrieveCurrentWindowHandle(out var actual);
            Sa.ShouldBe(actual, expected);
            return;
            void TestActions() => FrameworkTestsView.CloseTab<FrameworkTestsView>();
        } finally
        {
            FrameworkTestsView.CloseTab();
        }
    }

    [TestMethod, Description("Can close new browser tabs opened during test execution")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanCloseTab()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .OpenNewTab();
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions, "closing the current browser tab should not throw and exception!")
                .RetrieveCurrentWindowHandle(out var actual);
            Sa.ShouldBe(actual, expected);
            return;
            void TestActions() => FrameworkTestsView.CloseTab();
        } finally
        {
            FrameworkTestsView.CloseTab();
        }
    }

    [TestMethod, Description("Can close new browser windows opened during test execution")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanCloseNewWindow()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .OpenNewWindow();
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions)
                .RetrieveCurrentWindowHandle(out var actual);
            Sa.ShouldBe(actual, expected);
            return;
            void TestActions() => FrameworkTestsView.CloseWindow();
        } finally
        {
            FrameworkTestsView.CloseWindow();
        }
    }

    [TestMethod, Description("Can close new browser windows opened during test execution")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanCloseWindow()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .OpenNewWindow<FrameworkTestsView>()
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .CloseWindow<FrameworkTestsView>()
                .RetrieveCurrentWindowHandle(out var actual);
            Sa.ShouldBe(actual, expected);
        } finally
        {
            FrameworkTestsView.CloseWindow();
        }
    }

    [TestMethod, Description("Can create page object for new pages")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanCreatePage()
    {
        FrameworkTestsView
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions() => FrameworkTestsView.OpenAvailablePage(AvailablePageLinks.AvailablePagesTable);
    }

    [TestMethod, Description("Can create page object for new pages")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetListOfWindowHandles()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .OpenAvailablePageInNewTab(AvailablePageLinks.AvailablePagesIndex)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            const int expected = 2;
            var actual = FrameworkTestsView.GetListOfWindowHandles.Count;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get background-image property value from ::before pseudo element")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetPropertyValueFromBeforePseudoElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PseudoElements)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            const string expected = "smiley.gif";
            const string locator = "h2";
            const string property = "background-image";
            const string pseudoElement = "before";
            var actual = FrameworkTestsView.GetPseudoElementPropertyValue(locator, pseudoElement, property);

            Sa.ShouldContain(actual, expected);
        }
    }

    [TestMethod, Description("Can instantiate a variable the element type under test")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebControl()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<ElementBase>(out var element, By.CssSelector("div[style='text-align:center']"))
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var by = By.TagName("table");
            var actual = FrameworkTestsView.FindWebElement<TableRow>(by, element).InnerHtml;
            var expected = WebDriver.FindElements(by).First().GetDomProperty("innerHTML");

            Sa.ShouldContainEquivalentOf(actual, expected!);
        }
    }

    [TestMethod, Description("Can instantiate a variable the element type under test")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebControlFromIWebElement()
    {
        var by = By.TagName("table");
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var table, by)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var element = WebDriver.FindElements(by).First();
            var actual = FrameworkTestsView.CreateWebControl<Table>(element).InnerHtml;
            var expected = table.InnerHtml;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can instantiate a variable for the element type under test")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebControlInDom()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var by = By.TagName("table");
            var actual = FrameworkTestsView.FindWebElement<TableRow>(by).InnerHtml;
            var expected = WebDriver.FindElements(by).First().GetDomProperty("innerHTML");

            Sa.ShouldContainEquivalentOf(actual, expected!);
        }
    }

    [TestMethod, Description("Can get a collection of the element type under test")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebControls()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var by = By.CssSelector("tbody > tr > td > a");
            var actual = FrameworkTestsView.FindWebElements<Hyperlink>(by).Select(a => a.LinkText).ToList();
            var expected = WebDriver.FindElements(by).Select(e => e.Text).ToList();

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can get a collection of the element type under test")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebControlsFromParent()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var parent, By.TagName("table"))
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var by = By.CssSelector("tbody > tr > td > a");
            var actual = FrameworkTestsView.FindWebElements<Hyperlink>(by, parent).Select(a => a.LinkText).ToList();
            var expected = parent.WrappedElement.FindElements(by).Select(e => e.Text).ToList();

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can get a web control once it is visible on the current page")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebControlWhenVisible()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DynamicHtml)
            .FindWebElement<Button>(By.CssSelector("input#adder"))
            .JScriptClick();
        FrameworkTestsView
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var by = By.CssSelector("div#box0");
            var actual = FrameworkTestsView.FindWebElementWhenVisible<Divider>(by);

            Sa.ShouldBeVisibleInViewport(actual, $"because the element located by \"{by.Criteria}\" should be visible in the viewport");
        }
    }

    [TestMethod, Description("Can get a web control once it is visible on the current page")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebControlWhenVisibleFromParent()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ShowHideRadioButtons)
            .GetWebElement<Divider>(out var parent, By.CssSelector("div.container"))
            .GetWebElement<Button>(out var btnHide, By.CssSelector("#hideButton"))
            .GetWebElement<Button>(out var btnShow, By.CssSelector("#showButton"))
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            btnHide.ClickButton(true);
            btnShow.ClickButton();

            var by = By.CssSelector("div > #radio_1");
            var actual = FrameworkTestsView.FindWebElementWhenVisible<RadioButton>(by, parent);

            Sa.ShouldBeVisibleInViewport(actual, $"because the element located by \"{by.Criteria}\" should be visible in the viewport");
        }
    }

    [TestMethod, Description("Can get the source of the current page loaded in the browser")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebPageSource()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Table>(out var table, By.TagName("table"))
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.GetWebPageSource;
            var expected = table.InnerHtml;

            Sa.ShouldContainEquivalentOf(actual, expected);
        }
    }

    [TestMethod, Description("Can get the title of the current page loaded in the browser")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebPageTitle()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.GetWebPageTitle;
            var expected = ExpectedResults.AvailablePagesTable.Description();

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can get the url of the current page loaded in the browser")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanGetWebPageUrl()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.GetWebPageUrl;
            var expected = WebDriver.Url;

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can locate and click on the specified web element")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanLocateAndClickWebElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var by = By.CssSelector("#checkBox1");
            var actual = FrameworkTestsView
                .FindAndClickWebElement(by, true)
                .FindWebElement<Checkbox>(by)
                .Selected;

            Sa.ShouldBeTrue(actual, $"because the checkbox located by \"{by.Criteria}\" should be selected");
        }
    }

    [TestMethod, Description("Can logs a test step to the test log")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanLogTestStep()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var actual = $"Test Step: {GeneralExtensions.GetNewGuidAsString()}";
            FrameworkTestsView.LogTestStep<FrameworkTestsView>(actual);
        }
    }

    [TestMethod, Description("Can logs a test step to the test log")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanNavigateToPage()
    {
        FluentActions
            .Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView
                .NavigateToPage<FrameworkTestsView>(FrameworkTestingSettings.THE_INTERNET_URL)
                .GetWebElementWhenVisible<Hyperlink>(out _, By.CssSelector("ul > li:first-child > a"))
                .FindWebElements<Hyperlink>(By.CssSelector("ul > li > a"))
                .ToList();

            Sa.ShouldNotBeEmpty(actual);
        }
    }

    [TestMethod, Description("Can open a hyperlinked page in a new tab")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanOpenHyperlinkInNewTab()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector("a"))
            .RetrieveListOfWindowHandles(out var initial)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView
                .OpenHyperlinkInNewTab<FrameworkTestsView>(link)
                .RetrieveListOfWindowHandles(out var handles)
                .GetCurrentWindowHandle;
            var expected = handles.Except(initial).First();

            Sa.ShouldBe(actual, expected);
        }
    }

    [TestMethod, Description("Can open a hyperlinked page in a new window")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanOpenHyperlinkInNewWindow()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
                .GetWebElement<Hyperlink>(out var link, By.CssSelector("a"))
                .RetrieveCurrentWindowHandle(out var expected)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions)
                .RetrieveCurrentWindowHandle(out var actual);

            Sa.ShouldNotBeEquivalentTo(actual, expected);
            return;
            void TestActions() => FrameworkTestsView.OpenHyperlinkInNewWindow<FrameworkTestsView>(link);
        } finally
        {
            FrameworkTestsView
                .CloseWindow<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Can open a hyperlinked page in a new window")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanOpenLinkInNewTab()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector("a"))
            .RetrieveCurrentWindowHandle(out var expected)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions()
        {
            FrameworkTestsView
                .OpenLinkInNewTab(link.Href);

            var actual = FrameworkTestsView.GetCurrentWindowHandle;

            Sa.ShouldNotBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Can open a new browser tab")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanOpenNewBrowserTab()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions);
            return;
            void TestActions()
            {
                var actual = FrameworkTestsView
                    .OpenNewTab<FrameworkTestsView>()
                    .GetCurrentWindowHandle;

                Sa.ShouldNotBeEquivalentTo(actual, expected);
            }
        } finally
        {
            FrameworkTestsView
                .CloseCurrentTab();
        }
    }

    [TestMethod, Description("Can open a new browser window")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanOpenNewBrowserWindow()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions, "Opening a new browser window should not throw an exception");
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var actual);
            Sa.ShouldNotBeEquivalentTo(actual, expected);
            return;
            void TestActions() => FrameworkTestsView.OpenNewWindow();
        } finally
        {
            FrameworkTestsView
                .CloseWindow();
        }
    }

    [TestMethod, Description("Can open a new browser window")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanOpenNewWindow()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var expected)
                .VerifyTestActionsDoesNotThrow(Sa, TestActions, "Opening a new window should not throw an exception")
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out var actual);
            Sa.ShouldNotBeEquivalentTo(actual, expected);
            return;
            void TestActions() => FrameworkTestsView.OpenNewWindow<FrameworkTestsView>();
        } finally
        {
            FrameworkTestsView
                .CloseWindow();
        }
    }

    [TestMethod, Description("Can refresh the current page")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanReloadPage()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DynamicHtml)
            .GetWebElement<Button>(out var button, By.CssSelector("#adder"));
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            button.ClickButton(true);
            FrameworkTestsView
                .ReloadPage<FrameworkTestsView>();

            var by = By.CssSelector("div#box0");
            var actual = by.DoesElementExist(SeleniumBaseInstance);

            Sa.ShouldBeFalse(actual, $"because the element located by \"{by.Criteria}\" should not exist in the DOM!");
        }
    }

    [TestMethod, Description("Can select either the first frame on the page or the main document when a page contains iFrames")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchBackToDefaultContent()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithTallFrame)
            .SwitchToFrame("tall_frame")
            .FindWebElement<TableRow>(By.CssSelector("table > tbody > tr:last-child > td"))
            .Click();
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => FrameworkTestsView.SwitchBackToDefaultContent<FrameworkTestsView>();
    }

    [TestMethod, Description("Can switch to the first (initial) browser tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToFirstWindow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector("a"))
            .OpenHyperlinkInNewTab<FrameworkTestsView>(link);
        FluentActions
            .Invoking(FrameworkTestsView.SwitchToFirstWindow)
            .Should()
            .NotThrow<Exception>("was expected to switch to the first (initial windows");
    }

    [TestMethod, Description("Can switch to the first (initial) browser tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToFirstWindowReturnsPageObject()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector("a"))
            .OpenHyperlinkInNewTab<FrameworkTestsView>(link);
        Sa.ShouldNotThrowException(TestActions, "was expected to switch to the first (initial windows");
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.SwitchToFirstWindow<FrameworkTestsView>();

            Sa.ShouldBeOfType(actual, FrameworkTestsView.GetType());
        }
    }

    [TestMethod, Description("Can switch to a new browser tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanToSwitchToNewWindow()
    {
        var by = AvailablePageLinks.Clicks.Locator;
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"))
            .WrappedElement;

        new Actions(WebDriver)
            .MoveToElement(wrappedElement)
            .KeyDown(modifier)
            .Click(wrappedElement)
            .KeyUp(modifier)
            .Build()
            .Perform();
        FluentActions.Invoking(FrameworkTestsView.SwitchToNewWindow)
            .Should()
            .NotThrow<Exception>("was expected to switch to the new browser tab");
        Sa.ShouldBeTrue(by.ElementIsVisible(SeleniumBaseInstance), $"because the element located by \"{by.Criteria}\" should be visible");
    }

    [TestMethod, Description("Can switch to a new browser tab")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanToSwitchToNewWindowReturnsPageObject()
    {
        var by = AvailablePageLinks.Clicks.Locator;
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage)
            .FindWebElement<Hyperlink>(By.CssSelector("a"))
            .WrappedElement;

        new Actions(WebDriver)
            .MoveToElement(wrappedElement)
            .KeyDown(modifier)
            .Click(wrappedElement)
            .KeyUp(modifier)
            .Build()
            .Perform();
        Sa.ShouldNotThrowException(TestActions, "was expected to switch to the new browser tab");
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.SwitchToNewWindow<FrameworkTestsView>();

            Sa.ShouldBeTrue(by.ElementIsVisible(SeleniumBaseInstance), $"because the element located by \"{by.Criteria}\" should be visible");
            Sa.ShouldBeOfType(actual, FrameworkTestsView.GetType());
        }
    }

    [TestMethod, Description("Can switch to a browser tab by name")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowByName()
    {
        var by = AvailablePageLinks.Clicks.Locator;
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickRtl)
            .RetrieveListOfWindowHandles(out var handles)
            .FindWebElements<Hyperlink>(By.TagName("a"))
            .PickRandom()
            .WrappedElement;
        var window = ControlAction();

        Sa.ShouldNotThrowException(() => FrameworkTestsView.SwitchToWindowByName(window));
        Sa.ShouldBeVisible(by);
        return;
        string ControlAction()
        {
            new Actions(WebDriver)
                .MoveToElement(wrappedElement)
                .KeyDown(modifier)
                .Click(wrappedElement)
                .KeyUp(modifier)
                .Build()
                .Perform();
            return FrameworkTestsView.GetListOfWindowHandles.Except(handles).First();
        }
    }

    [TestMethod, Description("Can switch to a browser tab by name")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowByNameReturnsPageObject()
    {
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickRtl)
            .RetrieveListOfWindowHandles(out var handles)
            .FindWebElements<Hyperlink>(By.TagName("a"))
            .PickRandom()
            .WrappedElement;

        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions()
        {
            new Actions(WebDriver)
                .MoveToElement(wrappedElement)
                .KeyDown(modifier)
                .Click(wrappedElement)
                .KeyUp(modifier)
                .Build()
                .Perform();
            var window = FrameworkTestsView.GetListOfWindowHandles.Except(handles).First();
            var actual = FrameworkTestsView.SwitchToWindowByName<FrameworkTestsView>(window);

            Sa.ShouldBeOfType(actual, FrameworkTestsView.GetType());
        }
    }

    [TestMethod, Description("Can switch to a browser tab by name")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowByNameShouldThrowException()
    {
        var handles = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetListOfWindowHandles;
        var invalidWindow = $"{handles.First()}9";

        Sa.ShouldThrowException<NoSuchWindowException>(() => FrameworkTestsView.SwitchToWindowByName<FrameworkTestsView>(invalidWindow));
    }

    [TestMethod, Description("Can switch to a browser tab by url")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowContainingUrl()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector($"a[href*='{AvailablePageLinks.ClickRtl.RelativePath}'"))
            .RetrieveCurrentUrl(out var expected)
            .OpenHyperlinkInNewTab<FrameworkTestsView>(link);
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow<Exception>($"was expected to switch to the new browser tab with url \"{expected}\"");
        return;
        void TestActions()
        {
            FrameworkTestsView.SwitchToWindowContainingUrl(expected);
            Sa.ShouldContainEquivalentOf(WebDriver.Url, expected);
        }
    }

    [TestMethod, Description("Can switch to a browser tab by url")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowContainingUrlReturnsPageObject()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector($"a[href*='{AvailablePageLinks.ClickRtl.RelativePath}'"))
            .RetrieveCurrentUrl(out var expected)
            .OpenHyperlinkInNewTab<FrameworkTestsView>(link);
        Sa.ShouldNotThrowException(TestActions, $"was expected to switch to the new browser tab with url \"{expected}\"");
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.SwitchToWindowContainingUrl<FrameworkTestsView>(expected);

            Sa.ShouldContainEquivalentOf(WebDriver.Url, expected);
            Sa.ShouldBeOfType(actual, FrameworkTestsView.GetType());
        }
    }

    [TestMethod, Description("Can switch to a browser tab by url")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowContainingUrlShouldThrowException()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector($"a[href*='{AvailablePageLinks.ClickRtl.RelativePath}'"))
            .OpenHyperlinkInNewTab<FrameworkTestsView>(link);
        Sa.ShouldThrowException<NoSuchWindowException>(() => FrameworkTestsView.SwitchToWindowContainingUrl<FrameworkTestsView>(FrameworkTestingSettings.SELENIUM_HQ_URL));
    }

    [TestMethod, Description("Can switch to a browser tab by title")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowWithTitle()
    {
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .RetrieveWebPageTitle(out var expected)
            .FindWebElement<Hyperlink>(By.LinkText(AvailablePageLinks.AvailablePagesTable.RelativePath))
            .WrappedElement;

        new Actions(WebDriver)
            .MoveToElement(wrappedElement)
            .KeyDown(modifier)
            .Click(wrappedElement)
            .KeyUp(modifier)
            .Build()
            .Perform();
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            FrameworkTestsView.SwitchToWindowWithTitle(expected);
            Sa.ShouldBeEquivalentTo(WebDriver.Title, expected);
        }
    }

    [TestMethod, Description("Can switch to a browser tab by title")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowWithTitleReturnsPageObject()
    {
        var modifier = Keys.Control;
        var wrappedElement = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .RetrieveWebPageTitle(out var expected)
            .FindWebElement<Hyperlink>(By.LinkText(AvailablePageLinks.AvailablePagesTable.RelativePath))
            .WrappedElement;

        new Actions(WebDriver)
            .MoveToElement(wrappedElement)
            .KeyDown(modifier)
            .Click(wrappedElement)
            .KeyUp(modifier)
            .Build()
            .Perform();
        Sa.ShouldNotThrowException(TestActions);
        FluentActions.Invoking(TestActions)
            .Should()
            .NotThrow();
        return;
        void TestActions()
        {
            var actual = FrameworkTestsView.SwitchToWindowWithTitle<FrameworkTestsView>(expected);

            Sa.ShouldBeEquivalentTo(WebDriver.Title, expected);
            Sa.ShouldBeOfType(actual, FrameworkTestsView.GetType());
        }
    }

    [TestMethod, Description("Can switch to a browser tab by title")]
    [TestCategory<TestTrait>(TestTrait.Extensions, TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanSwitchToWindowWithTitleShouldThrowException()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .RetrieveWebPageTitle(out var expected)
            .OpenAvailablePage(AvailablePageLinks.SimpleTestPage);

        Sa.ShouldThrowException<NoSuchWindowException>(() => FrameworkTestsView.SwitchToWindowWithTitle<FrameworkTestsView>(expected));
    }

    [TestMethod, Description("Can select either the first frame on the page or the main document when a page contains iFrames")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanWaitForNewWindow()
    {
        try
        {
            var initial = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .GetListOfWindowHandles
                .Count;

            Sa.ShouldNotThrowException(TestActions);
            return;
            void TestActions()
            {
                FrameworkTestsView
                    .OpenAvailablePageInNewTab(AvailablePageLinks.AvailablePagesIndex)
                    .WaitForNewWindow(initial, SuperShortTimeout, UltraFastTimeout);
            }
        } finally
        {
            FrameworkTestsView
                .CloseCurrentTab();
        }
    }

    [TestMethod, Description("Can select either the first frame on the page or the main document when a page contains iFrames")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.PageObjects, TestTrait.Regression)]
    public void CanWaitForNewWindowReturnsPageObject()
    {
        try
        {
            var initial = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .GetListOfWindowHandles
                .Count;

            Sa.ShouldNotThrowException(TestActions);
            return;
            void TestActions()
            {
                var actual = FrameworkTestsView
                    .OpenAvailablePageInNewTab(AvailablePageLinks.AvailablePagesIndex)
                    .WaitForNewWindow<FrameworkTestsView>(initial, SuperShortTimeout, UltraFastTimeout);

                Sa.ShouldBeOfType(actual, FrameworkTestsView.GetType());
            }
        } finally
        {
            FrameworkTestsView
                .CloseCurrentTab();
        }
    }
}