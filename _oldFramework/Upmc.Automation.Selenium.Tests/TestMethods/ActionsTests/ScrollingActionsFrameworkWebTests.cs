using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ActionsTests;

[TestClass]
[TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Scrolling, TestTrait.Selenium, TestTrait.PR)]
public sealed class ScrollingActionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Should be able to scroll to element")]
    public void ShouldBeAbleToScrollToElement()
    {
        var by = By.CssSelector("div > ul > li");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll)
            .FindWebElements<ListItem>(by)
            .Last();

        element.MoveToElement();
        Sa.ShouldBeVisibleInViewport(element, $"because the element located by \"{by.Criteria}\" should be visible in the viewport");
    }

    [TestMethod, Description("Should be able to scroll to element that is out of view in nested/scrolling frames")]
    public void ShouldBeAbleToScrollToElementBelowViewablePage()
    {
        var by = By.Id("button2");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll3)
            .FindWebElement<Button>(by);

        FluentActions
            .Invoking(ScrollingActions)
            .Should()
            .NotThrow();
        return;
        void ScrollingActions()
        {
            element.ScrollIntoView();
            Sa.ShouldBeVisibleInViewport(element, $"because the element located by \"{by.Criteria}\" should be visible in the viewport");
        }
    }

    [TestMethod, Description("Should be able to click on an element that is hidden by an overflow")]
    public void ShouldBeAbleToScrollToElementHiddenByOverflow()
    {
        var listItem = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll)
            .FindWebElements<ListItem>(By.CssSelector("ul > li"))
            .Last();
        var expected = listItem.Text;

        FluentActions.Invoking(ScrollingActions)
            .Should()
            .NotThrow();
        return;
        void ScrollingActions()
        {
            listItem.ClickOnListItem();

            var actual = FrameworkTestsView
                .FindWebElement<Span>(By.CssSelector("div > span#clicked"))
                .Text;

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
    }

    [TestMethod, Description("Should be able to scroll to an element that is hidden by a Y-axis overflow")]
    public void ShouldBeAbleToScrollToElementHiddenByYOverflow()
    {
        var by = By.CssSelector("div > div > a#link");
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithYOverflowAuto)
            .FindWebElement<Hyperlink>(by);

        hyperlink.MoveToElement();
        Sa.ShouldBeVisibleInViewport(hyperlink, $"because the hyperlink located by \"{by.Criteria}\" should be visible in the viewport!");
    }

    [TestMethod, Description("Should be able to click on an element that is contained within a frame that is out of view")]
    public void ShouldBeAbleToScrollToElementInFrameThatIsOutOfView()
    {
        try
        {
            var checkboxBy = By.Name("scroll_checkbox");
            var frame = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.PageWithScrollingFrameOutOfView)
                .FindWebElement<ElementBase>(By.CssSelector("iframe[name='scrolling_frame']"));

            FluentActions.Invoking(ScrollingActions)
                .Should()
                .NotThrow();
            return;
            void ScrollingActions()
            {
                frame.ScrollIntoView();
                FrameworkTestsView
                    .SwitchToFrame(frame)
                    .GetWebElement<Checkbox>(out var checkbox, checkboxBy);
                checkbox
                    .ScrollIntoView()
                    .MoveToElement();
                Sa.ShouldBeVisibleInViewport(checkbox, $"because the element located by \"{checkboxBy.Criteria}\" was expected to visible in the viewport");
            }
        } finally
        {
            FrameworkTestsView.SwitchBackToDefaultContent<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Should be able to scroll to an element that is contained within a nested frame that is out of view")]
    public void ShouldBeAbleToScrollToElementInNestedFrameThatIsOutOfView()
    {
        try
        {
            var frames = new[] { "scrolling_frame", "nested_scrolling_frame" };
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.PageWithNestedScrollingFramesOutOfView);
            frames
                .ForEach(fName => FrameworkTestsView.SwitchToFrame(fName));

            var element = FrameworkTestsView.FindWebElement<Checkbox>(By.Name("scroll_checkbox"));

            element.Click();
            Sa.ShouldBeTrue(element.Selected, "Element was expected to be selected");
        } finally
        {
            FrameworkTestsView.SwitchBackToDefaultContent<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Should be able to click on elements hidden by double overflow")]
    public void ShouldBeAbleToScrollToElementOnPageWithDoubleOverflow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithDoubleOverflowAuto);

        const string expected = "Clicked Successfully!";
        var initial = WebDriver.Title;
        var condition = new Func<IWebDriver, bool>(_ => !WebDriver.Title.Equals(initial));

        FrameworkTestsView
            .FindWebElement<Hyperlink>(By.CssSelector("a#link"))
            .MoveToElement()
            .JScriptClick();
        SeleniumBaseInstance.WaitFor(condition, ShortTimeout, FastTimeout);

        var actual = WebDriver.Title;
        Sa.ShouldBeEquivalentTo(actual, expected, $"the page title is \"{actual}, it was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should be able to scroll to an element that is partially hidden")]
    public void ShouldBeAbleToScrollToElementOnPageWithPartiallyHiddenElement()
    {
        var by = By.CssSelector("#btn");
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithPartiallyHiddenElement)
            .FindWebElement<Button>(by);

        button.MoveToElement();
        Sa.ShouldBeVisibleInViewport(button, $"because the button located by \"{by.Criteria}\" should be visible in the viewport!");
    }

    [TestMethod, Description("Should be able to click on an element contained in a tall frame")]
    public void ShouldBeAbleToScrollToElementOnPageWithTallFrame()
    {
        try
        {
            var by = By.CssSelector("body > input[type=checkbox]");
            var checkbox = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.PageWithTallFrame)
                .SwitchToFrame("tall_frame")
                .FindWebElement<Checkbox>(by);

            checkbox.ScrollIntoView();
            Sa.ShouldBeVisibleInViewport(checkbox, $"because the checkbox located by \"{by.Criteria}\" should be visible in the viewport");
        } finally
        {
            FrameworkTestsView.SwitchBackToDefaultContent<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Should be able to scroll to an element in overflow if the click point is out of view but the element is in view")]
    public void ShouldBeAbleToScrollToElementInOverflowIfClickPointIsOutOfViewButElementIsInView()
    {
        const string expected = "clicked";
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll5)
            .DoPageTransitionAfterAction(ClickAction)
            .FindWebElement<Divider>(By.CssSelector("span#clicked"))
            .Text;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the text of the clicked element is \"{actual}\", it was expected to be \"{expected}\"");
        return;
        void ClickAction() => FrameworkTestsView.FindWebElement<Divider>(By.CssSelector("div#inner")).JScriptClick();
    }

    [TestMethod, Description("Should be able to click on an element that is contained within a scrolling frame")]
    public void ShouldBeAbleToScrollToElementInScrollingFrame()
    {
        try
        {
            var element = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.PageWithScrollingFrame)
                .SwitchToFrame("scrolling_frame")
                .FindWebElements<Checkbox>(By.Name("scroll_checkbox"))
                .First();

            element.Click();
            Sa.ShouldBeTrue(element.Selected, "the element is expected to be selected");
        } finally
        {
            FrameworkTestsView.SwitchBackToDefaultContent<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Should be able to scroll to and click on an element that is hidden by an overflow")]
    public void ShouldBeAbleToScrollToElementThatIsOutOfBoundsInAnOverflow()
    {
        var by = By.CssSelector("table.fixTableHead > tbody > tr:last-child a#link");
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ScrollToOutOfBoundsOverflow)
            .FindWebElement<Hyperlink>(by);
        var testStep = $"because the hyperlink located by \"{by.Criteria}\" should be visible in the viewport";

        FluentActions.Invoking(ScrollingActions)
            .Should()
            .NotThrow();
        return;
        void ScrollingActions()
        {
            hyperlink.ScrollIntoView().MoveToElement();
            Sa.ShouldBeVisibleInViewport(hyperlink, testStep);
        }
    }

    [TestMethod, Description("Should be able to scroll to element that is out of view in nested/scrolling frames")]
    public void ShouldBeAbleToScrollToElementThatIsOutOfViewInNestedScrollingFrames()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.PageWithNestedScrollingFrames);

            var by = By.CssSelector("input[name='scroll_checkbox']");
            var frames = new[] { "scrolling_frame", "nested_scrolling_frame" };

            frames.ForEach(fName => WebDriver.SwitchTo().Frame(fName));

            FluentActions.Invoking(ScrollingActions)
                .Should()
                .NotThrow();
            return;
            void ScrollingActions()
            {
                var checkbox = FrameworkTestsView.FindWebElement<Checkbox>(by);

                checkbox.ScrollIntoView().MoveToElement();
                Sa.ShouldBeVisibleInViewport(checkbox, $"because the element located by \"{by.Criteria}\" should be visible in the viewport");
            }
        } finally
        {
            FrameworkTestsView.SwitchBackToDefaultContent<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Should be able to scroll to element that is out of view in nested/scrolling frames")]
    public void ShouldBeAbleToScrollToListItemInUnOrderedList()
    {
        var by = By.CssSelector("li#desired");
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll2)
            .FindWebElement<ListItem>(by);

        FluentActions.Invoking(ScrollingActions)
            .Should()
            .NotThrow();
        return;

        void ScrollingActions()
        {
            element.ScrollIntoView().MoveToElement();
            Sa.ShouldBeVisibleInViewport(element, $"because the element located by \"{by.Criteria}\" should be visible in the viewport");
        }
    }

    [TestMethod, Description("Should be able to click on elements hidden by double overflow")]
    public void ShouldBeAbleToScrollToPartiallyHiddenElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithPartiallyHiddenElement)
            .RetrieveWebPageTitle(out var expected)
            .GetWebElement<Button>(out var button, By.CssSelector("div > #btn"));

        FluentActions.Invoking(() => SeleniumBaseInstance.DoPageTransition(ClickAction))
            .Should()
            .NotThrow();

        var actual = FrameworkTestsView
            .GetWebPageTitle;

        Sa.ShouldNotBeEquivalentTo(actual, expected);
        return;
        void ClickAction() => button.MoveToAndClick();
    }

    [TestMethod, Description("Should be able to scroll to a radio button")]
    public void ShouldBeAbleToScrollToRadioButton()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll4)
            .FindWebElement<RadioButton>(By.CssSelector("input#radio"));

        element.Select();
        Sa.ShouldBeTrue(element.Selected, "Element was expected to be selected");
    }

    [TestMethod, Description("Should not scroll if already scrolled and element is in view")]
    public void ShouldNotScrollIfAlreadyScrolledAndElementIsAlreadyInView()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll3)
            .FindWebElement<Button>(By.CssSelector("#button2"))
            .Click();

        var expected = WebDriver.GetScrollTop();

        FrameworkTestsView
            .FindWebElement<Button>(By.CssSelector("#button1"))
            .Click();

        var actual = WebDriver.WrappedDriver.GetScrollTop();

        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Should not scroll if already scrolled and element is in view")]
    public void ShouldNotScrollIfAlreadyScrolledAndElementIsInView()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll3)
            .FindWebElement<Button>(By.CssSelector("#button2"))
            .Click();

        var expected = WebDriver.GetScrollTop();

        FrameworkTestsView
            .FindWebElement<Button>(By.CssSelector("#button1"))
            .Click();

        var actual = WebDriver.GetScrollTop();

        Sa.ShouldBe(actual, expected);
    }

    [TestMethod, Description("Should not scroll overflow elements which are already visible")]
    public void ShouldNotScrollOverflowElementsWhichAreVisible()
    {
        var by = By.CssSelector("#desired");
        var listItem = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll2)
            .GetWebElement<UnOrderedList>(out var parent, By.TagName("ul"))
            .FindWebElement<ListItem>(by, parent);
        var expected = listItem.ClickOnListItem().Location;

        FluentActions.Invoking(() => parent.ExecuteJavascriptOnElement("return arguments[0].scrollTop;"))
            .Should()
            .NotThrow();

        var actual = listItem.Location;

        Sa.ShouldBe(actual.Y, expected.Y, $"because the list item located by \"{by.Criteria}\" should not have scrolled");
    }

    [TestMethod, Description("Should not scroll when getting element size")]
    public void ShouldNotScrollWhenGettingElementSize()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Scroll3);

        var expected = WebDriver.GetScrollTop();
        var actual = WebDriver.GetScrollTop();

        Sa.ShouldBe(actual, expected, "the page should not scroll after getting the element's size");
    }
}