using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.Tests.TestEnumerations;

// ReSharper disable UnusedMember.Global

namespace Upmc.Automation.Selenium.Tests.TestMethods.ActionsTests;

[TestClass]
public sealed class CombinedInputActionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can click on hyperlinks")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnLinks()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .FindWebElement<Hyperlink>(By.CssSelector("a#normal"))
            .ClickOnLink(true);

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Can click on hyperlinks by offset")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnLinksWithAnOffset()
    {
        var expected = ExpectedResults.XhtmlTestPage.Description();
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .RetrieveWebPageTitle(out var initial)
            .FindWebElement<Hyperlink>(By.CssSelector("a#normal"));

        FluentActions.Invoking(ClickActions)
            .Should()
            .NotThrow();

        var actual = FrameworkTestsView.GetWebPageTitle;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
        return;
        void ClickActions()
        {
            var condition = new Func<IWebDriver, bool>(_ => !FrameworkTestsView.GetWebPageTitle.Equals(initial));

            hyperlink.MoveToAndClickByOffset(2, 2);
            SeleniumBaseInstance.WaitFor(condition);
        }
    }

    [TestMethod, Description("Can click on sucker fish style menu")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnSuckerFishStyleMenu()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .GetWebElementFromScript<ListItem>(out var element, "return document.querySelector(\"ul > li#menu1\")")
            .GetWebElementFromScript<ListItem>(out var target, "return document.querySelector(\"ul > li#item1\")")
            .FindWebElement<Divider>(By.CssSelector("div#dynamo"))
            .MoveToElement();

        var actual = target.Text;

        Sa.ShouldBeNullOrEmpty(actual);
        element.ExecuteJavascriptOnElement("arguments[0].style.background = 'green'");
        element.MouseOverAndPause(ShortTimeout); // Intentionally wait to make sure hover persists.

        actual = FrameworkTestsView
            .DoPageTransitionAfterAction(ClickAction)
            .FindWebElement<Divider>(By.CssSelector("div#result"))
            .Text
            .Trim();

        Sa.ShouldBeEquivalentTo(actual, "item 1", "the result element was expected to contain the text \"item 1\"");
        return;
        void ClickAction() => target.Click();
    }

    [TestMethod, Description("Can move mouse to an element in an iframe and click on it")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveMouseToAnElementInAnIframeAndClick()
    {
        try
        {
            var hyperlink = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.ClickInIframe)
                .GetWebElement<ElementBase>(out var frame, By.CssSelector("iframe#ifr"))
                .SwitchToFrame(frame)
                .FindWebElement<Hyperlink>(By.CssSelector("a#link"));

            var initial = FrameworkTestsView.GetWebPageTitle;
            var condition = new Func<IWebDriver, bool>(_ => !FrameworkTestsView.GetWebPageTitle.Equals(initial));

            hyperlink.ClickOnLink();
            SeleniumBaseInstance.WaitFor(condition);

            var actual = FrameworkTestsView.GetWebPageTitle;
            var expected = ExpectedResults.SubmittedSuccessfully.Description();

            Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
        } finally
        {
            FrameworkTestsView
                .SwitchBackToDefaultContent<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Should allow chord control for cut and paste operations")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowChordControlForCutAndPaste()
    {
        var expected = RandomPhrases.GenerateLoremPhrase(2, 2);
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<TextBox>(By.CssSelector("input#keyReporter"));

        textBox.ScrollIntoView();
        textBox.EnterValue(expected);
        Assert.AreEqual(expected, textBox.TextBoxValue, "The test input was not populated before cutting.");
        ClipboardTestProbe.Attach(WebDriver, textBox.WrappedElement, expected, "cut");

        textBox.DeleteAll();
        Assert.AreEqual(string.Empty, textBox.TextBoxValue, "Cut did not clear the selected text.");
        textBox.PasteValue();
        textBox.SendKeys(Keys.Null);

        ClipboardTestProbe.AssertRoundTrip(WebDriver, textBox.TextBoxValue, expected, "cut");
    }

    [TestMethod, Description("Should allow control clicking on a custom multi select list")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowControlClickOnCustomMultiSelectList()
    {
        var orderedList = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.SelectableItemsPage)
            .GetWebElement<Divider>(out var reportingElement, By.CssSelector("#infodiv"))
            .FindWebElement<OrderedList>(By.CssSelector("div > ol#selectable"));
        var listItems = orderedList.EnumerateListItems().ToList();
        var actual = reportingElement.Text;
        var expected = ExpectedResults.NoInfo.Description();
        var selections = new List<string>
        {
            listItems[1].Text,
            listItems[3].Text,
            listItems[5].Text
        };

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
        orderedList.SelectNonContiguousItems(selections);
        actual = reportingElement.Text;
        expected = string.Empty;
        listItems
            .ForEach(li =>
            {
                if (selections.Any(s => s.HasValue(li.Text)))
                {
                    expected += $"#{li.DomAttribute("id")} ";
                }
            });

        expected = expected.Trim();
        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
        orderedList.Select(listItems.ElementAt(6).Text); // Now click on another element, make sure that's the only one selected.
        actual = reportingElement.Text;
        expected = $"#{listItems.ElementAt(6).DomAttribute("id")}";
        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Should allow control click action on a multiple select list")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowControlClickOnMultiSelectList()
    {
        var multiSelect = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .GetWebElement<Button>(out var showButton, By.CssSelector("input[name='showselected']"))
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"));
        var items = multiSelect.GetSelectElementOptions.ToList();
        var selections = new List<string> { items.First().Text, items.ElementAt(3).Text };

        multiSelect.SelectNonContiguousItems(selections);
        showButton.Click();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.CssSelector("div#result"))
            .Text;
        var expected = string.Join(" ", selections);

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Should allow holding down shift key while clicking element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowHoldingDownShiftKeyWhileClicking()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickEventPage)
            .GetWebElement<Divider>(out var toClick, By.CssSelector("div#eventish"));
        FluentActions.Invoking(() => SeleniumBaseInstance.DoPageTransition(ClickAction))
            .Should()
            .NotThrow();

        var actual = FrameworkTestsView.FindWebElement<Span>(By.CssSelector("span#shiftKey")).Text;
        var expected = ExpectedResults.IsTrue.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
        return;
        void ClickAction() => toClick.ShiftClick();
    }

    [TestMethod, Description("Should allow mouse movement when navigating to another page")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowMouseMovementWhenNavigatingToAnotherPage()
    {
        /*
         * When the representation of the mouse in the driver
         * retains the wrong state, mouse movement will end
         * up at the wrong coordinates.
         */
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("#normal"))
            .DoPageTransitionAfterAction(FirstClickAction)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector("#linkId"))
            .DoPageTransitionAfterAction(SecondClickAction)
            .GetWebPageTitle;
        var expected = ExpectedResults.WeArriveHere.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual page tile is \"{actual}\"; the page tile was expected to be\"{expected}\"");
        return;
        void FirstClickAction() => hyperlink.ClickOnLink(true);
        void SecondClickAction() => link.MoveToAndClickByOffset(2, 2);
    }

    [TestMethod, Description("Should allow opening link in a new window")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowOpeningLinkInANewWindow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LinkedImage)
            .RetrieveWebPageTitle(out var initial)
            .FindWebElement<Hyperlink>(By.CssSelector("#link"))
            .OpenLinkInNewWindow();

        var actual = FrameworkTestsView.GetWebPageTitle;

        Sa.ShouldBe(WebDriver.WindowHandles.Count, 2, "Should have opened a new window.");
        Sa.ShouldNotBeEquivalentTo(actual, initial, "Should have navigated away.");
    }

    [TestMethod, Description("Should allow plain click actions on a multiple select list")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowPlainClickOnMultiSelectList()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .GetWebElement<Button>(out var showButton, By.CssSelector("input[name='showselected']"))
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"));
        var options = select.GetSelectElementOptions.ToList().Select(opt => opt.Text).ToList();
        var selections = new[]
        {
            options[1],
            options[2],
            options[3],
            options.Last()
        };
        var expected = selections.Last();

        selections.ForEach(sel => select.Select(sel));
        showButton.Click();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.CssSelector("div#result"))
            .Text;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Should allow shift click actions on a multiple select list")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowShiftClickOnMultiSelectList()
    {
        var select = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormSelectionPage)
            .GetWebElement<Button>(out var showButton, By.CssSelector("input[name='showselected']"))
            .FindWebElement<MultiSelect>(By.CssSelector("form > select#multi"));
        var options = select.GetSelectElementOptions.ToList();
        var selections = Enumerable.TakeLast(options, 3).ToList();
        var toSelect = selections.Select(opt => opt.Text).ToList();
        var expected = string.Join(" ", selections.Select(opt => opt.Value)).Trim();

        select.SelectContiguousItems(toSelect);
        showButton.Click();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.CssSelector("div#result"))
            .Text;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
    }

    [TestMethod, Description("Should be able to select multiple items by value")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSettingActivePointerWithKeyBoardActions()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.LoginForm)
                .GetWebElement<TextBox>(out var username, By.CssSelector("#username"))
                .GetWebElement<PasswordInput>(out var password, By.CssSelector("#password"))
                .GetWebElement<Hyperlink>(out var submit, By.CssSelector("#login-form-submit"));
            username.SendKeys("username");
            password.EnterNewPasswordValue("password");
            FluentActions.Invoking(Operation)
                .Should()
                .NotThrow("because the operation was not expected to cause an exception");

            var alert = SeleniumBaseInstance.GetVisibleAlert();
            var actual = alert!.Text;
            var expected = ExpectedResults.YouHaveSuccessfullyLoggedIn.Description();

            Sa.ShouldContain(actual!, expected, $"the actual value \"{actual}\" was expected to contain \"{expected}\"");
            alert.Accept();
            return;
            void Operation()
            {
                new Actions(WebDriver)
                    .SetActivePointer(PointerKind.Mouse, "test")
                    .MoveToElement(submit.WrappedElement)
                    .Click(submit.WrappedElement)
                    .Build()
                    .Perform();
            }
        } finally
        {
            if (SeleniumBaseInstance.AlertIsVisible())
            {
                SeleniumBaseInstance.CloseBrowserAlert();
            }
        }
    }

    [TestMethod, Description("Should use last mouse position when clicking after move to element with an offset")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldUseLastMousePositionWhenClickAfterMoveToElementByOffset()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickEventPage)
            .GetWebElement<Divider>(out var element, By.CssSelector("#eventish"));
        SeleniumBaseInstance.DoPageTransition(ClickAction);
        FrameworkTestsView
            .GetWebElement<Span>(out var spanPageX, By.CssSelector("span#pageX"))
            .GetWebElement<Span>(out var spanPageY, By.CssSelector("span#pageY"));

        var location = element.Location;
        var x = Convert.ToInt32(Math.Round(Convert.ToDouble(spanPageX.Text)));
        var y = Convert.ToInt32(Math.Round(Convert.ToDouble(spanPageY.Text)));
        var expectedX = location.X + 20;
        var expectedY = location.Y + 10;
        var expected = $"{x},{y}";

        FrameworkTestsView
            .VerifyFuzzyPositionMatching(Sa, expectedX, expectedY, expected);
        return;
        void ClickAction()
        {
            var size = element.Size;
            var xOffset = 20 - size.Width / 2;
            var yOffset = 10 - size.Height / 2;

            element.ClickByOffsetFromWrappedElement(xOffset, yOffset);
        }
    }
}