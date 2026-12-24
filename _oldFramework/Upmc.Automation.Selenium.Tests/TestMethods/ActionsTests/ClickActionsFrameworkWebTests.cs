using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.Tests.TestEnumerations;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ActionsTests;

[TestClass]
public sealed class ClickActionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can change browser zoom")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnLinkOnPageWithOnBeforeUnloadEvent()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.PageWithOnBeforeUnloadEvent)
                .GetWebElement<Hyperlink>(out var hyperlink, By.Id("link_1"));
            FluentActions.Invoking(() => hyperlink.ClickOnLink(true))
                .Should()
                .NotThrow();
            Sa.AlertShouldNotBeVisible("because an alert was not expected to be visible on the current page");
        } finally
        {
            if (SeleniumBaseInstance.AlertIsVisible())
            {
                SeleniumBaseInstance.GetVisibleAlert().CloseBrowserAlert();
            }
        }
    }

    [TestMethod, Description("Can click on a link that contains embedded block elements")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnLinkThatContainsEmbeddedBlockElements()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .FindWebElement<Hyperlink>(By.CssSelector("#embeddedBlock"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can click on a link that contains test wrapped in a span")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnLinkThatContainsTextWrappedInASpan()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .FindWebElement<Hyperlink>(By.CssSelector("#link-with-enclosed-span"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can click on an element that overflows and follow it")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnLinkThatOverflowsAndFollowIt()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .FindWebElement<Hyperlink>(By.CssSelector("a#overflowLink"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can click on an element that updates another frame")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnLinkThatUpdatesAnotherFrame()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .SwitchToFrame("source")
            .FindWebElement<Hyperlink>(By.CssSelector("a#otherframe"))
            .ClickOnLink();

        var actual = FrameworkTestsView
            .SwitchToNextFrame("target")
            .GetWebPageSource;
        var expected = ExpectedResults.HelloWebDriver.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the page source was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Can click on a link with enclosed image")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnLinkWithEnclosedImage()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .FindWebElement<Hyperlink>(By.CssSelector("#link-with-enclosed-image"))
            .ClickLink(true);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the web page title is \"{actual}\", and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can click on a surrounding strong tab")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnSurroundingStrongTag()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickStrongTag)
            .FindWebElement<Hyperlink>(By.TagName("a"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the web page title is \"{actual}\", and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Elements found by JavaScript can load updates in another frame")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ElementsFoundByJsCanLoadUpdatesInAnotherFrame()
    {
        const string js = "return document.querySelector('a#otherframe:nth-child(1)');";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .SwitchToFrame("source")
            .FindWebElementFromScript<Hyperlink>(js)
            .ClickOnLink();

        var actual = FrameworkTestsView
            .SwitchToNextFrame("target")
            .GetWebPageSource;
        var expected = ExpectedResults.HelloWebDriver.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the page source was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Should be able to click on an element greater than two viewports")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnAnElementGreaterThanTwoViewports()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickTooBig)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("#click"));
        FluentActions.Invoking(ClickActions)
            .Should()
            .NotThrow();
        return;
        void ClickActions()
        {
            hyperlink.ClickOnLink(true);

            var actual = FrameworkTestsView.GetWebPageTitle;
            var expected = ExpectedResults.Clicks.Description();

            Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
        }
    }

    [TestMethod, Description("Should be able to click on an element in a frame greater than two viewports")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnAnElementInAFrameGreaterThanTwoViewports()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickTooBigInFrame)
            .GetWebElement<ElementBase>(out var frame, By.CssSelector("iframe[name='iframe1-name']"))
            .SwitchToFrame(frame)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("#click"))
            .DoPageTransitionAfterAction(ClickAction)
            .GetWebPageTitle;
        var expected = ExpectedResults.Clicks.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
        return;
        void ClickAction() => hyperlink.Click();
    }

    [TestMethod, Description("Should be able to click on an element in the viewport")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnAnElementInTheViewport()
    {
        var cell = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithTallFrame)
            .SwitchToFrame("tall_frame")
            .FindWebElement<TableRow>(By.CssSelector("table > tbody > tr:last-child > td"));

        cell.Click();

        var actual = cell.ElementIsVisibleInViewport();

        Sa.ShouldBeTrue(actual, "the table divider element was expected to be visible in the viewport");
        FrameworkTestsView
            .SwitchBackToDefaultContent<FrameworkTestsView>();
    }

    [TestMethod, Description("Should be able to click on a hyperlink then use JavaScript to scroll page")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickAnElementThatScrollsPage()
    {
        // Focusing on the click, but not actually following, the link will scroll it into
        // view, which in this case is many pixels greater than 0 
        const int expected = 0;
        const string jScript = "return window.pageYOffset";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Macbeth)
            .FindWebElement<Hyperlink>(By.PartialLinkText("to last speech"))
            .ClickOnLink();

        var actual = Convert.ToInt32(WebDriver.GetJavascriptExecutor().ExecuteScript(jScript));
        Sa.ShouldBeGreaterThan(actual, expected, $"the cursor Y coordinate {actual} should be greater than {expected}");
    }

    [TestMethod, Description("Should not be able to click on a disabled element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnDisabledElement()
    {
        const string jScript = "return document.querySelector(\"form > #btn_1\");";
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickDisabledButton)
            .FindWebElementFromScript<Button>(jScript);

        FluentActions.Invoking(() => button.Click())
            .Should()
            .NotThrow("because the operation was not expected to cause an exception");
    }

    [TestMethod, Description("Should be able to click on link containing line break")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnLinkContainingLineBreak()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTest)
            .RetrieveWebPageTitle(out var initial)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("#multilinelink"));
        FluentActions.Invoking(ClickActions)
            .Should()
            .NotThrow();
        return;
        void ClickActions()
        {
            var condition = new Func<IWebDriver, bool>(_ => FrameworkTestsView.GetWebPageTitle != initial);

            hyperlink.ClickOnLink();
            SeleniumBaseInstance.WaitFor(condition, SuperShortTimeout, UltraFastTimeout);
        }
    }

    [TestMethod, Description("Should be able to click on link in absolutely positioned footer")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnLinkInAbsolutelyPositionedFooter()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FixedFooterNoScroll)
            .FindWebElement<Hyperlink>(By.Id("link"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should be able to click on link in absolutely positioned footer in quirks mode")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnLinkInAbsolutelyPositionedFooterInQuirksMode()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FixedFooterNoScrollQuirksMode)
            .FindWebElement<Hyperlink>(By.CssSelector("#link"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should be able to click on links with no href attribute")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnLinksWithNoHrefAttribute()
    {
        var initial = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("#nohref"))
            .GetWebPageTitle;
        var wait = new Func<IWebDriver, bool>(d => !d.Title.Equals(initial));

        hyperlink.ClickOnLink();
        SeleniumBaseInstance.WaitFor(wait);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.Changed.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should be able to click on link that wraps to the next line")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnLinkThatWrapsToTheNextLine()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickLinkThatWraps)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("#link"))
            .DoPageTransitionAfterAction(ClickLink);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.SubmittedSuccessfully.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
        return;
        void ClickLink() => hyperlink.ClickOnLink(true);
    }

    [TestMethod, Description("Should be able to click on right to left language link")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnRightToLeftLanguageLink()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickRtl)
            .FindWebElement<Hyperlink>(By.CssSelector("#ar_link"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.Clicks.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should be able to click on a span that wraps to the next line")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldBeAbleToClickOnASpanThatWrapsToTheNextLine()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickSpanThatWraps)
            .GetWebElement<Span>(out var span, By.CssSelector("#span"))
            .DoPageTransitionAfterAction(ClickAction);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.SubmittedSuccessfully.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
        return;
        void ClickAction() => span.Click();
    }

    [TestMethod, Description("Should click on first bounding client rect with non zero size")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldClickOnFirstBoundingClientRectWithNonZeroSize()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .FindWebElement<Hyperlink>(By.CssSelector("a#twoClientRects"))
            .ClickLink(true);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBe(actual, expected, $"the browser title is \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should only follow href once")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldOnlyFollowHrefOnce()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .RetrieveListOfWindowHandles(out var initial)
            .FindWebElement<Hyperlink>(By.CssSelector("a#new-window"))
            .ClickLink(false, true);
        Sa.ShouldBeGreaterThan(WebDriver.WindowHandles.Count, initial.Count);
        FrameworkTestsView
            .CloseCurrentTab();
    }

    [TestMethod, Description("Clicking on label should set checkbox")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldSetCheckboxAfterClickingLabel()
    {
        var actual = false;
        var by = By.CssSelector("input[type='checkbox']");
        var label = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.CheckboxWithLabels)
            .FindWebElements<ElementBase>(By.TagName("label"))
            .PickRandom();
        var checkbox = label.GetParentElement<Divider>().GetChildWebControl<Checkbox>(by);

        label.Click();
        FluentActions
            .Invoking(() => actual = checkbox.Selected)
            .Should()
            .NotThrow();
        Sa.ShouldBeTrue(actual, "the checkbox was expected to be selected");
    }

    [TestMethod, Description("Should set related target for mouseOver")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Clicks, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldSetRelatedTargetForMouseOver()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Span>(By.CssSelector("span#movable"))
            .Click();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.CssSelector("div#result"))
            .Text;

        // Note: It is not guaranteed that the relatedTarget property of the mouseover
        // event will be the parent, when using native events. Only check that the mouse
        // has moved to this element, not that the parent element was the related target.
        if (WebDriver.AreNativeEventsEnabled())
        {
            Sa.ShouldBeTrue(actual.StartsWith("parent matches?"));
        } else
        {
            Sa.ShouldBeEquivalentTo(actual, "parent matches? true");
        }
    }
}