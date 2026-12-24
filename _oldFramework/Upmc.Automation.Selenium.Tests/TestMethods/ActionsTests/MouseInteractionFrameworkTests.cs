using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.Tests.TestEnumerations;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ActionsTests;

[TestClass]
public sealed class MouseInteractionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Moving mouse back and forth past view port")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void CannotMoveMouseBackAndForthPastViewPort()
    {
        var expected = ExpectedResults.OutOfBoundsException.Description();

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.VeryLargeCanvas)
            .FindWebElement<Divider>(By.CssSelector("div#r1"))
            .MoveToAndClick();
        // Move to and click outside viewport
        Sa.ShouldThrowException<MoveTargetOutOfBoundsException>(TestActions, expected);
        return;
        void TestActions() => SeleniumBaseInstance.MoveByOffsetAndClick(2390, -50);
    }

    [TestMethod, Description("Mouse should be able to hover over an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void HoverPersists()
    {
        // Move to a different element to make sure the mouse is not over the
        // element with id 'item1' (from a previous test).
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Divider>(By.CssSelector("div#dynamo"))
            .MoveToElement();

        var condition = new Func<IWebDriver, bool>(_ => !FrameworkTestsView.FindWebElement<ListItem>(By.CssSelector("li#item1")).Text.IsNullOrEmpty());
        var element = FrameworkTestsView
            .FindWebElement<ListItem>(By.CssSelector("li#menu1"));

        element.ExecuteJavascriptOnElement("arguments[0].style.background = 'green'");
        element.MouseOverAndPause(MediumQuickTimeout);
        SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, QuickTimeout);

        var listItem = FrameworkTestsView
            .FindWebElement<ListItem>(By.CssSelector("li#item1"));

        var actual = listItem.Text;
        var expected = ExpectedResults.Item1.Description();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Should allow context click")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Regression)]
    public void ShouldAllowContextClick()
    {
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<TextBox>(By.CssSelector("input#doubleClickField"));

        textBox.ContextClick();

        var actual = textBox.TextBoxValue;
        var expected = ExpectedResults.ContextClicked.Description();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Should allow back click of the mouse")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowBackClick()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .RetrieveWebPageTitle(out var initial)
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .FindWebElement<Hyperlink>(By.Id("click"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.WeArriveHere.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        SeleniumBaseInstance.DoPageTransition(MouseClickAction);

        actual = FrameworkTestsView.GetWebPageTitle;
        expected = initial;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        return;
        void MouseClickAction() => SeleniumBaseInstance.BackMouseClick();
    }

    [TestMethod, Description("Should allow double click")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowDoubleClick()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .FindWebElement<Hyperlink>(By.CssSelector("#clickable"))
            .DoubleClick();

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector("#click-status"))
            .Text;
        var expected = ExpectedResults.MouseDoubleClickEvent.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Should allow double click then navigate")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowDoubleClickThenNavigate()
    {
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<TextBox>(By.CssSelector("input#doubleClickField"));

        textBox.DoubleClick();

        var actual = textBox.TextBoxValue;
        var expected = ExpectedResults.DoubleClicked.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
        Sa.ShouldNotThrowException(TestActions);
        return;
        void TestActions() => FrameworkTestsView.OpenAvailablePage(AvailablePageLinks.DroppableItems);
    }

    [TestMethod, Description("Should allow dragging element with mouse moves it to another list")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowDragAndDrop()
    {
        var draggableBy = By.CssSelector("div > #draggable");
        var droppableBy = By.CssSelector("div > #droppable");

        FrameworkTestsView
            .OpenSeleniumHqView(AvailablePageLinks.DroppableItems)
            .GetWebElement<Divider>(out var source, draggableBy)
            .GetWebElement<Divider>(out var target, droppableBy);

        source.DragTo(target);

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector("p"), target)
            .Text;
        var expected = ExpectedResults.Dropped.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"found text \"{actual}, and expected to find \"{expected}\"");
    }

    [TestMethod, Description("Should allow dragging an element with the mouse and dropping it on another element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowDraggingElementWithMouseToAnotherList()
    {
        var actual = FrameworkTestsView
            .OpenSeleniumHqView(AvailablePageLinks.DraggableLists)
            .PerformDragAndDropWithMouse(Sa)
            .FindWebElements<ListItem>(By.CssSelector("ul#sortable1 > li"))
            .Count;

        Sa.ShouldBe(actual, 6);
    }

    [TestMethod, Description("Should allow forward click of mouse")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowForwardClick()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .OpenAvailablePageInNewTab(AvailablePageLinks.MouseInteraction)
            .FindWebElement<Hyperlink>(By.CssSelector("a#click"))
            .ClickOnLink(true);
        WebDriver.Navigate().Back();

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.BasicMouseInterfaceTest.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        SeleniumBaseInstance.DoPageTransition(MouseClickAction);

        actual = FrameworkTestsView.GetWebPageTitle;
        expected = ExpectedResults.WeArriveHere.Description();
        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        SeleniumBaseInstance.CloseTab(true);
        return;
        void MouseClickAction() => SeleniumBaseInstance.ForwardMouseClick();
    }

    [TestMethod, Description("Should allow mouse to hover over element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowHovers()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .FindWebElement<Hyperlink>(By.CssSelector("#hover"))
            .MouseOver();

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector("#move-status"))
            .Text;
        var expected = ExpectedResults.MouseHoveredEvent.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Should allow move and click")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowMoveAndClick()
    {
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<TextBox>(By.CssSelector("input#clickField"));

        Sa.ShouldNotThrowException(() => textBox.MoveToAndClick());

        var actual = textBox.TextBoxValue;
        var expected = ExpectedResults.Clicked.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should be able to move to an click on a button")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse)]
    public void ShouldBeAbleToMoveToAndClickOnElement()
    {
        var bodyBy = By.CssSelector("body");
        var buttonBy = By.CssSelector("input[type=submit]:last-child");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .GetWebElementWhenVisible<Button>(out var button, buttonBy)
            .GetWebElement<ElementBase>(out var body, bodyBy)
            .RetrieveWebPageTitle(out var expected)
            .VerifyTestActionsDoesNotThrow(Sa, TestActions)
            .RetrieveWebPageTitle(out var actual);
        Sa.ShouldNotBeEquivalentTo(actual, expected);
        return;
        void TestActions()
        {
            body.MoveToElement();
            button.MoveToAndClick();
            buttonBy.WaitUntilNoLongerExists(this);
        }
    }

    [TestMethod, Description("ClickActions, hold, and release mouse")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Regression)]
    public void ShouldClickAndHoldMouse()
    {
        const string expected = "a";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<TextBox>(out var clickable, By.CssSelector("#clickable"));
        Sa.ShouldNotThrowException(ClickAndHoldActions);

        var actual = clickable.Value;

        Sa.ShouldBe(actual[..1], expected.ToUpper());
        Sa.ShouldBe(actual.Substring(1, 1), expected);
        return;
        void ClickAndHoldActions()
        {
            clickable.ClickAndHold(MediumQuickTimeout);
            clickable.PressKey(Keys.Shift);
            clickable.SendKeys(expected);
            clickable.ResetState();
            clickable.SendKeys(expected);
        }
    }

    [TestMethod, Description("Should allow click and release of mouse")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Regression)]
    public void ShouldClickAndReleaseMouse()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .FindWebElement<Hyperlink>(By.CssSelector("a#click"));

        SeleniumBaseInstance.DoPageTransition(ClickAction);

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.WeArriveHere.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        return;
        void ClickAction() => hyperlink.ClickAndRelease();
    }

    [TestMethod, Description("Should click on element in an iFrame")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldClickElementInIFrame()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.Clicks)
                .SwitchToFrame("source")
                .FindWebElement<Hyperlink>(By.CssSelector("a#otherframe"))
                .MoveToAndClick();

            var actual = FrameworkTestsView
                .SwitchToNextFrame("target")
                .FindWebElement<Span>(By.CssSelector("#span"))
                .Text;
            var expected = ExpectedResults.AnInlineElement.Description();

            Sa.ShouldBeEquivalentTo(actual, expected, $"element text is \"{actual}\" and was expected to be \"{expected}\"");
        } finally
        {
            WebDriver.SwitchTo().DefaultContent();
        }
    }

    [TestMethod, Description("ClickActions mouse and pause")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldClickMouseAndPause()
    {
        var clickable = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .FindWebElement<TextBox>(By.CssSelector("#clickable"));
        var start = DateTime.Now;
        var length = Randomization.GetRandomInt(5, 11);
        var value = Randomization.GetRandomString(length);

        clickable.MouseOverAndPause(MediumQuickTimeout);
        clickable.ClickAndHold(MediumQuickTimeout);
        clickable.SendKeys(value);

        var actual = (DateTime.Now - start).Microseconds;
        var expected = MediumFastTimeout.TimeoutToInt();

        Sa.ShouldBeLessThan(actual, expected);
    }

    [TestMethod, Description("Should allow dragging to element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldDragByOffset()
    {
        var expected = ExpectedResults.MouseDroppedEvent.Description();
        var finish = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<Divider>(out var draggable, By.CssSelector("div#draggable"))
            .FindWebElement<Divider>(By.CssSelector("div#droppable"))
            .Location;
        var start = draggable.Location;

        draggable.DragByOffset(finish.X - start.X, finish.Y - start.Y);

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector("#drop-status"))
            .Text;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should allow dragging to element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldDragToElement()
    {
        FrameworkTestsView
           .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
           .GetWebElement<Divider>(out var droppable, By.CssSelector("div#droppable"))
           .FindWebElement<Divider>(By.CssSelector("div#draggable"))
           .DragTo(droppable);

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector("#drop-status"))
            .Text;
        var expected = ExpectedResults.MouseDroppedEvent.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Dragging element with mouse fires events")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldFireEventsWhenDraggingElementWithMouse()
    {
        var actual = FrameworkTestsView
            .OpenSeleniumHqView(AvailablePageLinks.DraggableLists)
            .PerformDragAndDropWithMouse(Sa)
            .FindWebElement<ElementBase>(By.CssSelector("p#dragging_reports"))
            .TextContent;
        var expected = $"{ExpectedResults.NothingHappened.Description()}\\. (?:DragOut *)+DropIn RightItem 3";
        var result = $"the actual value \"{actual}\" was expected to contain \"DropIn RightItem 3\"";

        Sa.ShouldMatchSpecifiedPattern(actual, expected, result);
    }

    [TestMethod, Description("Moving to and clicking on a button should fire a mouse down event")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldFireMouseDownEventWhenClicking()
    {
        // In certain cases, if a prior action leaves the mouse cursor
        // immediately over the wrong element, then the mousemove event
        // may not get fired, because the mouse does not actually move.
        // This can be prevented by forcing the mouse to move to the origin.
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .GetWebElement<Button>(out var button, By.Id("plainButton"))
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.MouseDownEvent.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
        return;
        void TestActions() => button.MoveToAndClick();
    }

    [TestMethod, Description("Moving to and clicking on a button should fire a mouse move event")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldFireMouseMoveEventWhenClicking()
    {
        // In certain cases, if a prior action leaves the mouse cursor
        // immediately over the wrong element, then the mousemove event
        // may not get fired, because the mouse does not actually move.
        // This can be prevented by forcing the mouse to move to the origin.
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .GetWebElement<ElementBase>(out var body, By.CssSelector("body"))
            .FindWebElement<Button>(By.Id("plainButton"))
            .MoveToAndClick();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.MouseMoveEvent.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Moving to a button should fire a mouse over event")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldFireMouseOverEventWhenClicking()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .GetWebElement<ElementBase>(out var body, By.CssSelector("body"))
            .FindWebElement<Button>(By.Id("plainButton"))
            .MoveToAndClick();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.MouseOverEvent.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Clicking on a button should fire a mouse up event")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldFireMouseUpEventWhenClicking()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Button>(By.Id("plainButton"))
            .Click();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.MouseUpEvent.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Should mouse over and out of an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMouseOverAndOutOfAnElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Mouseover)
            .GetWebElement<Divider>(out var divGreen, By.CssSelector("div#greenbox"))
            .GetWebElement<Divider>(out var divRed, By.CssSelector("div#redbox"));

        var actions = new List<List<string>>
        {
            new() { "rgb(0, 128, 0)", "rgba(0, 128, 0, 1)" },
            new() { "rgb(255, 0, 0)", "rgba(255, 0, 0, 1)" },
            new() { "rgb(0, 128, 0)", "rgba(0, 128, 0, 1)" }
        };
        var greenSize = divGreen.Size;
        var redSize = divRed.Size;

        foreach (var (expected, index) in actions.WithIndex())
        {
            switch (index)
            {
                case 0:
                    divGreen.MoveToElement(1 - greenSize.Width / 2, 1 - greenSize.Height / 2);
                    break;
                case 1:
                    divRed.MoveToElement();
                    break;
                default:
                    divRed.MoveToElement(redSize.Width / 2 + 2, redSize.Height / 2 + 2);
                    break;
            }

            var actual = divRed.CssValue("background-color");
            var test = $"the background-color value is \"{actual}\" and was expected to be either \"{expected[0]}\" or \"{expected[1]}\"";

            Sa.ShouldContainEquivalentOf(expected, actual, test);
        }
    }

    [TestMethod, Description("Should allow move by offset from center of element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveByOffsetFromCenterOfElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<Divider>(out var divider, By.CssSelector("div#mouse-tracker"))
            .VerifyTestActionsDoesNotThrow(Sa, () => divider.MoveToElement(8, 0));

        var result = FrameworkTestsView
            .FindWebElement<Span>(By.CssSelector("span#relative-location"))
            .Text
            .Split(", ");
        var actual = Math.Abs(int.Parse(result.First()) - 108) < 2;

        Sa.ShouldBeTrue(actual, "expected to be able to move by offset from center of element");
    }

    [TestMethod, Description("Should allow move by offset from current pointer location")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveByOffsetFromCurrentPointerLocation()
    {
        var link = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<ElementBase>(out var h1, By.CssSelector("h2:first-child"))
            .FindWebElement<Hyperlink>(By.CssSelector("a#click"));
        var initial = h1.Location;
        var final = link.Location;

        SeleniumBaseInstance.MoveToPointInViewport(initial.X, initial.Y);
        SeleniumBaseInstance.MoveByOffset(final.X, final.Y);

        var results = FrameworkTestsView
            .FindWebElement<Span>(By.Id("absolute-location"))
            .Text
            .Split(", ");

        foreach (var (item, index) in results.WithIndex())
        {
            var actual = item.ToInt();
            var expected = index switch
            {
                0 => Math.Abs(initial.X + final.X),
                _ => Math.Abs(initial.Y + final.Y)
            };

            Sa.ShouldBe(actual, expected, $"because the actual value {actual} was expected to be {expected}");
        }
    }

    [TestMethod, Description("Should allow move by offset from point in viewport")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveByOffsetFromViewport()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction);
        SeleniumBaseInstance.MoveToPointInViewport(8, 0);

        var result = FrameworkTestsView
            .FindWebElement<Span>(By.CssSelector("span#absolute-location"))
            .Text
            .Split(", ");
        var actual = Math.Abs(int.Parse(result[0]) - 8) < 2;

        Sa.ShouldBeTrue(actual, "expected to be able to move by offset from center of element");
    }

    [TestMethod, Description("Should move by offset over and out of an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveByOffsetOverAndOutOfAnElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Mouseover)
            .GetWebElement<Divider>(out var divGreen, By.CssSelector("div#greenbox"))
            .GetWebElement<Divider>(out var divRed, By.CssSelector("div#redbox"));

        var colors = new[] { Color.Green, Color.Red, Color.Green };
        var gbPosition = divGreen.Location;
        var rbPosition = divRed.Location;
        var gbSize = divGreen.Size;
        var shiftX = rbPosition.X - gbPosition.X;
        var shiftY = rbPosition.Y - gbPosition.Y;
        var xOffset = 2 - gbSize.Width / 2;
        var yOffset = 2 - gbSize.Height / 2;

        foreach (var (color, index) in colors.WithIndex())
        {
            switch (index)
            {
                case 0:
                    divGreen.MoveToElement(xOffset, yOffset);
                    break;
                case 1:
                    divGreen.MoveToElementByOffsetOfOffset(xOffset, yOffset, shiftX, shiftY);
                    break;
                default:
                    new Actions(WebDriver).MoveToElement(divGreen.WrappedElement, xOffset, yOffset).MoveByOffset(shiftX, shiftY).MoveByOffset(-shiftX, -shiftY).Perform();
                    break;
            }

            FrameworkTestsView
                .VerifyElementColorToBe(Sa, divRed, color, errMessage: $"element color was not {nameof(color)}");
        }
    }

    [TestMethod, Description("Should move mouse by relative offset")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveByRelativeOffset()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MousePositionTracker)
            .FindWebElement<Divider>(By.CssSelector("div#mousetracker"))
            .MoveToElement();
        FrameworkTestsView
            .GetWebElement<ElementBase>(out var header, By.CssSelector("h2#status"))
            .VerifyMatchingCoordinates(Sa, header, 50, 200);
        SeleniumBaseInstance.MoveByOffset(10, 20);
        FrameworkTestsView
            .VerifyMatchingCoordinates(Sa, header, 60, 220);
    }

    [TestMethod, Description("Should move mouse to location relative to body of page")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveRelativeToBody()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MousePositionTracker)
            .MoveTo(50, 100)
            .GetWebElement<ElementBase>(out var header, By.CssSelector("#status"))
            .VerifyMatchingCoordinates(Sa, header, 40, 20);
    }

    [TestMethod, Description("Move into an image enclosed in a link")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveToAnImageEnclosedInALink()
    {
        var image = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LinkedImage)
            .FindWebElement<Hyperlink>(By.CssSelector("#linkWithEnclosedImage"));

        SeleniumBaseInstance.DoPageTransition(ClickAction);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.WeArriveHere.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual title is \"{actual}, the expected title is \"{expected}\"");
        return;
        void ClickAction()
        {
            image.MouseOverAndPause(ApplicationTimeouts.MediumQuick);
            image.JScriptClick();
        }
    }

    [TestMethod, Description("Should move to location")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveToLocation()
    {
        const int xOffset = 100;
        const int yOffset = 300;

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElementFromScript<Span>(out var span, "return document.querySelector(\"span#absolute-location\");")
            .MoveTo(xOffset, yOffset);

        var location = span.Text.Split(',');

        foreach (var (actual, index) in location.WithIndex())
        {
            var expected = index is 0 ? xOffset : yOffset;

            Sa.ShouldBe(actual.ToInt(), expected);
        }
    }

    [TestMethod, Description("Should move mouse to element using relative offset")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveToRelativeElementOffset()
    {
        var trackerDiv = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MousePositionTracker)
            .FindWebElement<Divider>(By.CssSelector("div#mousetracker"));
        var size = trackerDiv.Size;
        var width = 95 - size.Width / 2;
        var height = 195 - size.Height / 2;

        trackerDiv.MoveToElement(width, height);
        FrameworkTestsView
            .GetWebElement<ElementBase>(out var header, By.CssSelector("#status"))
            .VerifyMatchingCoordinates(Sa, header, 95, 195);
    }

    [TestMethod, Description("Should move mouse to element using zero relative offset")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldMoveToRelativeZeroElementOffset()
    {
        var trackerDiv = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MousePositionTracker)
            .FindWebElement<Divider>(By.CssSelector("div#mousetracker"));
        var size = trackerDiv.Size;
        var width = -size.Width / 2;
        var height = -size.Height / 2;

        trackerDiv.MoveToElement(width, height);
        FrameworkTestsView
            .GetWebElement<ElementBase>(out var header, By.CssSelector("#status"))
            .VerifyMatchingCoordinates(Sa, header, 0, 0);
    }

    [TestMethod, Description("Should not move to a hidden locator")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotMoveToHiddenElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Hidden)
            .VerifyTestActionsThrows<ElementNotInteractableException>(Sa, TestActions);
        return;
        void TestActions()
        {
            FrameworkTestsView
                .FindWebElement<Divider>(By.CssSelector("div#parent > #child")).MoveToElement();
        }
    }

    [TestMethod, Description("Should not move to a null locator")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldNotMoveToANullElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .VerifyTestActionsThrows<ArgumentException>(Sa, TestActions);
        return;
        void TestActions() => new Actions(WebDriver).MoveToElement(null!).Perform();
    }

    [TestMethod, Description("Should preserve mouse position in an actions chain")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldPreserveMousePositionInAnActionsChain()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .GetWebElement<TextBox>(out var textBox, By.CssSelector("input#clickField"))
            .VerifyTestActionsDoesNotThrow(Sa, TestActions);
        return;
        void TestActions() => textBox.MoveToElement().Click();
    }

    [TestMethod, Description("Should set device name of active pointer")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Mouse, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldSetActivePointer()
    {
        var actionProvider = new Actions(WebDriver);
        var expected = ExpectedResults.TestMouse.Description();

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SimpleTest);
        actionProvider.SetActivePointer(PointerKind.Mouse, expected);

        var actual = actionProvider.GetActivePointer().DeviceName;

        Sa.ShouldBeEquivalentTo(actual, expected, $"actual device name of active pointer is \"{actual}\", was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should throw an OutOfBounds exception when trying to click a button by offset that is outside the viewport")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowOutOfBoundsException()
    {
        const string expected = $"because moving to a location that is out of bounds of the viewport should throw a {nameof(MoveTargetOutOfBoundsException)}!";
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .GetWebElement<ElementBase>(out var body, By.CssSelector("body"))
            .FindWebElement<Button>(By.CssSelector("input#submitButton"));
        var size = body.Size;
        var xOffset = size.Width + 100;
        var yOffset = size.Height / 2;

        FrameworkTestsView
            .VerifyTestActionsThrows<MoveTargetOutOfBoundsException>(Sa, TestActions, expected);
        return;
        void TestActions() => button.MoveToAndClickByOffset(xOffset, yOffset);
    }
}