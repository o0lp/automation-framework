#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.ObjectModel;
using Upmc.Automation.Selenium.Tests.TestEnumerations;
using static Bogus.DataSets.Name;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ElementsTests;

[TestClass]
public sealed class WebControlActionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Can action click on a Hyperlink")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanActionClickElement()
    {
        var by = By.CssSelector("p > a[name='windowOne']");
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ActualXhtmlPage)
            .FindWebElement<Hyperlink>(By.TagName("a"));

        Sa.ShouldNotThrowException(ClickAction);
        Sa.ShouldBeVisible(by);
        return;
        void ClickAction()
        {
            hyperlink.ActionClick(WaitAction);
        }
        void WaitAction() => by.WaitUntilVisible(SeleniumBaseInstance);
    }

    [TestMethod, Description("Can action click on a Hyperlink")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanAnalogClickElement()
    {
        var by = By.CssSelector("p > a[name='windowOne']");
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ActualXhtmlPage)
            .FindWebElement<Hyperlink>(By.TagName("a"));

        Sa.ShouldNotThrowException(ClickActions);
        Sa.ShouldBeVisible(by);
        return;
        void ClickActions() => hyperlink.AnalogClick(true);
    }

    [TestMethod, Description("Can clear the contents of an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClearElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LoginForm)
            .GetWebElement<PasswordInput>(out var password, By.Id("password"))
            .FindWebElement<WebIcon>(By.CssSelector("i.fas.fa-eye"))
            .ClickWebIcon()
            .WaitForAnimation(FastTimeout);
        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldBeNullOrEmpty(password.TextBoxValue);
        return;
        void TestActions() => password.Clear();
    }

    [TestMethod, Description("Can clear the value of an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClearValue()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LoginForm)
            .GetWebElement<PasswordInput>(out var password, By.Id("password"))
            .FindWebElement<WebIcon>(By.CssSelector("i.fas.fa-eye"))
            .ClickWebIcon()
            .WaitForAnimation(FastTimeout);
        Sa.ShouldNotThrowException(TestActions);
        Sa.ShouldBeNullOrEmpty(password.TextBoxValue);
        return;
        void TestActions() => password.ClearValue();
    }

    [TestMethod, Description("Can click and hold with the mouse")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickAndHoldMouse()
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

    [TestMethod, Description("Can click and release of mouse")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickAndRelease()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .FindWebElement<Hyperlink>(By.CssSelector("a#click"));

        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.DoPageTransition(ClickAndReleaseAction));

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.WeArriveHere.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        return;
        void ClickAndReleaseAction() => hyperlink.ClickAndRelease();
    }

    [TestMethod, Description("Can click in the middle of the element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickElementAndWaitForAnimation()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Button>(By.Id("plainButton"))
            .ClickAndWaitForAnimation(false, QuickTimeout);

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.Click.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Can click an element by offset from the wrapped element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickElementByOffsetFromWrappedElement()
    {
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Button>(By.Id("plainButton"));
        var size = button.Size;
        var xOffset = size.Width / 2;
        var yOffset = size.Height / 2;

        button.ClickByOffsetFromWrappedElement(xOffset, yOffset);

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.Click.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Can click in the middle of the element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickElementInTheMiddle()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Button>(By.Id("plainButton"))
            .ClickInTheMiddle();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.Click.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Using JScriptClick to click on an element should fire a click event")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickElementWithAnalogueClick()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Button>(By.Id("plainButton"))
            .ExecuteJScriptClick();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.Click.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Using JScriptClick to click on an element should fire a click event")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickElementWithJScriptClick()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Button>(By.Id("plainButton"))
            .JScriptClick();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("result"))
            .Text;
        var expected = ExpectedResults.Click.Description();

        Sa.ShouldContainEquivalentOf(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Can click on an element enclosed in a hyperlink")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnAnElementEnclosedInALink()
    {
        var actual = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("a#link-with-enclosed-span"))
            .GetWebElement<Span>(out var span, By.TagName("span"), hyperlink)
            .DoPageTransitionAfterAction(ClickAction)
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the web page title is \"{actual}\", and was expected to be \"{expected}\"");
        return;
        void ClickAction() => span.Click();
    }

    [TestMethod, Description("Can click on an element with top set to a negative number")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnAnElementWithTopSetToANegativeNumber()
    {
        var value = GeneralExtensions.GetNewGuidAsString();

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.StyledPage)
            .FindWebElement<TextBox>(By.CssSelector("input[name='searchBox']"))
            .SetTextBoxValue(value);
        FrameworkTestsView
            .FindWebElement<TextBox>(By.CssSelector("form > input[name='btn']"))
            .Click();

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.CssSelector("div#log"))
            .Text;
        var expected = ExpectedResults.Click.Description();

        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can click on an image enclosed in a link")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnAnImageEnclosedInALink()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .GetWebElement<Hyperlink>(out var link, By.CssSelector("#link-with-enclosed-image"))
            .FindWebElement<ElementBase>(By.TagName("img"), link);

        SeleniumBaseInstance.DoPageTransition(ClickAction);

        var actual = FrameworkTestsView
            .GetWebPageTitle;
        var expected = ExpectedResults.XhtmlTestPage.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the web page title is \"{actual}\", and was expected to be \"{expected}\"");
        return;
        void ClickAction() => element.Click();
    }

    [TestMethod, Description("Can click on an image map area")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnAnImageMapArea()
    {
        var steps = new Dictionary<ExpectedResults, string>
        {
            { ExpectedResults.TargetPage1, "#rectG" },
            { ExpectedResults.TargetPage2, "#circleO" },
            { ExpectedResults.TargetPage3, "#polyLE" }
        };

        foreach (var (result, locator) in steps)
        {
            var actual = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.ClickGoogleMap)
                .GetWebElement<ElementBase>(out var element, By.CssSelector(locator))
                .DoPageTransitionAfterAction(ClickAction)
                .GetWebPageTitle;
            var expected = result.Description();

            Sa.ShouldBeEquivalentTo(actual, expected, $"the web page title is \"{actual}\", and was expected to be \"{expected}\"");
            continue;
            void ClickAction() => element.Click();
        }
    }

    [TestMethod, Description("Can click on a cell (<td>) contained in an HTML table")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnCell()
    {
        var elements = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Tables)
            .GetWebElement<Table>(out var table, By.Id("table_4"))
            .GetWebElement<TextArea>(out var textArea, By.CssSelector("textarea#output"))
            .FindWebElements<ElementBase>(By.TagName("td"), table);
        var element = elements.PickRandom();
        var expected = elements.IndexOf(element).ToString();
        var waitFor = new Func<IWebDriver, bool>(_ => textArea.Value.Length > 0);

        Sa.ShouldNotThrowException(ClickOnCellAction);

        var actual = textArea.Value.Split(Environment.NewLine).First();

        Sa.ShouldContainEquivalentOf(actual, expected);
        return;
        void ClickOnCellAction()
        {
            table.ScrollIntoView();
            element.ClickOnCell(WaitFor);
        }
        void WaitFor() => SeleniumBaseInstance.WaitFor(waitFor);
    }

    [TestMethod, Description("Can click on element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnElement()
    {
        var element = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.FormPage)
            .RetrieveWebPageTitle(out var expected)
            .FindWebElement<ElementBase>(By.CssSelector("input#submitButton"));

        Sa.ShouldNotThrowException(() => element.ClickOnElement(true));

        var actual = FrameworkTestsView.GetWebPageTitle;

        Sa.ShouldNotBeEquivalentTo(actual, expected, $"the actual page tile is \"{actual}\"; the page tile was expected to be\"{expected}\"");
    }

    [TestMethod, Description("Can click on a submit element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanClickOnSubmitElement()
    {
        var findsBy = By.CssSelector("div.w3-container.w3-large.w3-border");
        var gender = EnumHelpers.RandomEnum<Gender>();
        var rng = new RandomNames();
        var emailAddress = Randomization.GenerateRandomEmailAddress(gender);
        var phoneNumber = Randomization.GetFaker().Phone.PhoneNumber("###-##-####");
        var values = rng.GetRandomFullName(gender).Split(" ");
        var firstName = values.First();
        var lastName = values.Last();
        var value = GeneralExtensions.GetNewGuidAsString();
        var waitFor = new Func<IWebDriver, bool>(ExpectedConditions.ElementIsVisibleBy(SeleniumBaseInstance, findsBy));
        var submit = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .GetWebElement<TextBox>(out var fName, By.Id("fname"))
            .GetWebElement<TextBox>(out var lName, By.Id("lname"))
            .GetWebElement<TextBox>(out var email, By.Id("email"))
            .GetWebElement<TextBox>(out var phone, By.Id("phone"))
            .GetWebElement<SingleSelectList>(out var country, By.Id("country"))
            .GetWebElement<TextArea>(out var subject, By.Id("subject"))
            .FindWebElement<ElementBase>(By.CssSelector("form > input[type=submit]"));

        fName.SetValue(firstName);
        lName.SetValue(lastName);
        email.SetValue(emailAddress);
        phone.SetValue(phoneNumber);
        country.SelectByText("USA");
        subject.SetTextAreaValue(value);
        Sa.ShouldNotThrowException(() => submit.ClickOnSubmitElement(WaitFor));

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.CssSelector("div.w3-container.w3-large.w3-border"))
            .Text;
        var expected = $"firstname={firstName}&lastname={lastName}&phone={phoneNumber}&country=usa&subject={value}";

        Sa.ShouldContainEquivalentOf(actual, expected);
        return;
        void WaitFor() => SeleniumBaseInstance.WaitFor(waitFor);
    }

    [TestMethod, Description("Can simulate a context click on an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanContextClick()
    {
        const string expected = "context-clicked";
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<ElementBase>(out var status, By.Id("click-status"))
            .GetWebElement<Divider>(out var divider, By.Id("mouse-tracker"))
            .FindWebElement<TextBox>(By.Id("clickable"));

        Sa.ShouldNotThrowException(() => textBox.ContextClick(ContextActions));

        var actual = status.Text;

        Sa.ShouldContainEquivalentOf(actual, expected);
        return;
        void ContextActions() => divider.MoveToAndClick();
    }

    [TestMethod, Description("Can simulate control+enter on an element")]
    [TestCategory<TestTrait>(TestTrait.Elements, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanControlEnter()
    {
        var initial = string.Empty;

        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out initial)
                .RetrieveListOfWindowHandles(out var expected)
                .GetWebElement<Hyperlink>(out var hyperlink, By.CssSelector("a[href$='actualXhtmlPage.xhtml']"));
            Sa.ShouldNotThrowException(ControlActions);

            var actual = FrameworkTestsView.GetListOfWindowHandles;

            Sa.ShouldBeGreaterThan(actual.Count, expected.Count);
            return;
            void ControlActions()
            {
                hyperlink.ActionsWrapper.SendKeys(Keys.Tab).Build().Perform();
                hyperlink.ControlEnter(WaitFor);
            }
            void WaitFor()
            {
                var condition = new Func<IWebDriver, bool>(d => d.WindowHandles.Except([initial]).FirstOrDefault() is not null);
                SeleniumBaseInstance.WaitFor(condition);
            }
        } finally
        {
            var handleToClose = FrameworkTestsView.GetListOfWindowHandles.Except([initial]).FirstOrDefault();
            if (handleToClose is not null)
            {
                WebDriver.CloseWindowHandle(handleToClose);
            }
        }
    }

    [TestMethod, Description("Can copy to the clipboard")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanCopyToClipBoard()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextInput)
            .FindWebElement<TextBox>(By.Id("textInput"));
        textBox.SetValue(expected);
        ClipboardTestProbe.Attach(WebDriver, textBox.WrappedElement, expected, "copy");

        textBox.CopyToClipBoard();
        textBox.Clear();
        textBox.PasteValueFromClipboard();

        ClipboardTestProbe.AssertRoundTrip(WebDriver, textBox.TextBoxValue, expected, "copy");
    }

    [TestMethod, Description("Can delete all text from the start")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanDeleteAllTextFromStart()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextInput)
            .GetWebElement<TextBox>(out var textArea, By.Id("textInput"));
        Sa.ShouldNotThrowException(DeleteAllActions);
        Sa.ShouldBeNullOrEmpty(textArea.TextBoxValue);
        return;
        void DeleteAllActions()
        {
            var expected = GeneralExtensions.GetNewGuidAsString();

            textArea.SetValue(expected);
            textArea.DeleteAllTextFromStart();
        }
    }

    [TestMethod, Description("Can double click on a web element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanDoubleClick()
    {
        const string expected = "double-clicked";
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<ElementBase>(out var status, By.Id("click-status"))
            .FindWebElement<TextBox>(By.Id("clickable"));

        Sa.ShouldNotThrowException(() => textBox.DoubleClick());

        var actual = status.Text;

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can double click on a web element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanDoubleClickOnElement()
    {
        const string expected = "double-clicked";
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<ElementBase>(out var status, By.Id("click-status"))
            .FindWebElement<TextBox>(By.Id("clickable"));

        Sa.ShouldNotThrowException(() => textBox.DoubleClickOnElement(ValidationActions));
        return;
        void ValidationActions()
        {
            var actual = status.Text;
            Sa.ShouldContainEquivalentOf(actual, expected);
        }
    }

    [TestMethod, Description("Can drag by offset")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanDragByOffset()
    {
        var expected = ExpectedResults.MouseDroppedEvent.Description();
        var finish = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<Divider>(out var draggable, By.CssSelector("div#draggable"))
            .FindWebElement<Divider>(By.CssSelector("div#droppable"))
            .Location;
        var start = draggable.Location;

        Sa.ShouldNotThrowException(() => draggable.DragByOffset(finish.X - start.X, finish.Y - start.Y));

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector("#drop-status"))
            .Text;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can drag element to an element located by")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanDragToLocator()
    {
        var expected = ExpectedResults.MouseDroppedEvent.Description();
        var finishBy = By.CssSelector("div#droppable");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<Divider>(out var draggable, By.CssSelector("div#draggable"));
        Sa.ShouldNotThrowException(() => draggable.DragTo(finishBy, Validations));
        return;
        void Validations()
        {
            var actual = FrameworkTestsView
                .FindWebElement<ElementBase>(By.CssSelector("#drop-status"))
                .Text;

            Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        }
    }

    [TestMethod, Description("Can drag element to the target element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanDragToElement()
    {
        var expected = ExpectedResults.MouseDroppedEvent.Description();
        var target = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<Divider>(out var draggable, By.CssSelector("div#draggable"))
            .FindWebElement<Divider>(By.CssSelector("div#droppable"));

        Sa.ShouldNotThrowException(() => draggable.DragTo(target, Validations));
        return;
        void Validations()
        {
            var actual = FrameworkTestsView
                .FindWebElement<ElementBase>(By.CssSelector("#drop-status"))
                .Text;

            Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
        }
    }

    [TestMethod, Description("Can execute click on element using Javascript")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanExecuteJScriptClick()
    {
        var by = By.Id("checkBox1");
        var checkbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.DemoPage)
            .FindWebElement<Checkbox>(by);

        Sa.ShouldNotThrowException(() => checkbox.ExecuteJScriptClick(Validations));
        return;
        void Validations() => Sa.ShouldBeTrue(checkbox.Checked, $"because the checked state of the checkbox located by \"{by.Criteria}\" is {checkbox.Checked} and should be true (checked!");
    }

    [TestMethod, Description("Can trigger onclick event for current element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanFireOnClickEvent()
    {
        var demoBy = By.CssSelector("p#demo");
        var button = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.OnClickEvent)
            .FindWebElement<Button>(By.CssSelector("button.btn"));

        Sa.ShouldNotThrowException(OnClickAction);
        return;
        void OnClickAction()
        {
            button.FireOnClickEvent();
            var actual = FrameworkTestsView.FindWebElementWhenVisible<ElementBase>(demoBy).Text;
            Sa.ShouldNotBeNullOrEmpty(actual);
        }
    }

    [TestMethod, Description("Can focus the current element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanFocusOnControl()
    {
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElement<TextBox>(By.Id("lname"));
        var isFocused = false;

        Sa.ShouldNotThrowException(() =>
        {
            textBox.FocusOnControl();
            isFocused = textBox.ExecuteJavascriptOnElement<bool>("return document.activeElement === arguments[0];");
        });

        Sa.ShouldBeTrue(isFocused, "the requested text box should have focus");
    }

    [TestMethod, Description("Can get child elements by HTML tag name")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanGetChildByTag()
    {
        ReadOnlyCollection<IWebElement>? actual = null;
        var parent = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.OrderedLists)
            .FindWebElement<OrderedList>(By.TagName("ol"));
        Sa.ShouldNotThrowException(() => actual = parent.GetChildByTag("li"));
        Sa.ShouldNotBeEmpty(actual!, $"because the actual collection of child elements located by \"{By.TagName("li")}\" should not be empty!");
    }

    [TestMethod, Description("Can highlight/unhighlight elements")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanHighlightOrUnHighlightElement()
    {
        const string expected = "background: yellow; border: 2px solid red;";
        var tableRow = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Tables)
            .FindWebElements<TableRow>(By.CssSelector("#table_1 > tbody > tr"))
            .PickRandom();

        for (var i = 0; i < 2; i++)
        {
            var highlight = i.IsEven();

            Sa.ShouldNotThrowException(() => tableRow.HighlightOrUnHighlightElement(highlight));
            var actual = tableRow.Style;

            if (highlight)
            {
                Sa.ShouldContainEquivalentOf(actual, expected);
            } else
            {
                Sa.ShouldNotContainEquivalentOf(actual, expected);
            }
        }
    }

    [TestMethod, Description("Can mouse over an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMouseOver()
    {
        var expected = ExpectedResults.MouseHoveredEvent.Description();
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .FindWebElement<Hyperlink>(By.Id("hover"));

        Sa.ShouldNotThrowException(() => hyperlink.MouseOver());

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector("#move-status"))
            .Text;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" should be equivalent to \"{expected}\"");
    }

    [TestMethod, Description("Can hover and pause over an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMouseOverAndPause()
    {
        // Move to a different element to make sure the mouse is not over the
        // element with id 'item1' (from a previous test).
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<Divider>(By.CssSelector("div#dynamo"))
            .MoveToElement();

        var element = FrameworkTestsView
            .FindWebElement<ListItem>(By.CssSelector("li#menu1"));

        element.ExecuteJavascriptOnElement("arguments[0].style.background = 'green'");
        Sa.ShouldNotThrowException(MouseOverActions)

            ;
        return;
        void MouseOverActions()
        {
            element.MouseOverAndPause(MediumQuickTimeout, WaitForAction);

            var actual = FrameworkTestsView.FindWebElement<ListItem>(By.CssSelector("li#item1")).Text;
            var expected = ExpectedResults.Item1.Description();

            Sa.ShouldBeEquivalentTo(actual, expected);
        }
        void WaitForAction()
        {
            var condition = new Func<IWebDriver, bool>(_ => FrameworkTestsView.FindWebElement<ListItem>(By.CssSelector("li#item1")).Text != string.Empty);
            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, QuickTimeout);
        }
    }

    [TestMethod, Description("Can move to and click on an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToAndClick()
    {
        var textBox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<TextBox>(By.CssSelector("input#clickField"));

        Sa.ShouldNotThrowException(() => textBox.MoveToAndClick());

        var actual = textBox.TextBoxValue;
        var expected = ExpectedResults.Clicked.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Can move to and click and element by offset")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToAndClickByOffset()
    {
        var expected = ExpectedResults.XhtmlTestPage.Description();
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Clicks)
            .RetrieveWebPageTitle(out var initial)
            .FindWebElement<Hyperlink>(By.CssSelector("a#normal"));

        Sa.ShouldNotThrowException(ClickActions);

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

    [TestMethod, Description("Can move to an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToElement()
    {
        const string expected = "Clicked Successfully!";
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.PageWithDoubleOverflowAuto)
            .RetrieveWebPageTitle(out var initial)
            .FindWebElement<Hyperlink>(By.CssSelector("a#link"));

        Sa.ShouldNotThrowException(MoveToActions);

        var actual = FrameworkTestsView.GetWebPageTitle;
        Sa.ShouldBeEquivalentTo(actual, expected, $"the page title is \"{actual}, it was expected to be \"{expected}\"");
        return;
        void MoveToActions()
        {
            var condition = new Func<IWebDriver, bool>(_ => !WebDriver.Title.Equals(initial));

            hyperlink.MoveToElement().JScriptClick();
            SeleniumBaseInstance.WaitFor(condition, ShortTimeout, FastTimeout);
        }
    }

    [TestMethod, Description("Can move by offset from center of element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToElementByOffset()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ScrollToOutOfBoundsOverflow)
            .GetWebElement<TableCell>(out var cell, By.CssSelector("tr:nth-child(100) > td > a"));
        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.DoPageTransition(MoveToElementByOffsetActions));

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.AvailablePagesTable.Description();

        Sa.ShouldBeEquivalentTo(actual, expected);
        return;
        void MoveToElementByOffsetActions() => cell.MoveToElementByOffset().JScriptClick();
    }

    [TestMethod, Description("Should move by offset over and out of an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToElementByOffsetOfOffset()
    {
        var color = Color.Red;
        var divRed = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.Mouseover)
            .GetWebElement<Divider>(out var divGreen, By.CssSelector("div#greenbox"))
            .FindWebElement<Divider>(By.CssSelector("div#redbox"));
        var gbPosition = divGreen.Location;
        var rbPosition = divRed.Location;
        var gbSize = divGreen.Size;
        var shiftX = rbPosition.X - gbPosition.X;
        var shiftY = rbPosition.Y - gbPosition.Y;
        var xOffset = 2 - gbSize.Width / 2;
        var yOffset = 2 - gbSize.Height / 2;

        Sa.ShouldNotThrowException(MoveByOffsetActions)

            ;
        FrameworkTestsView
            .VerifyElementColorToBe(Sa, divRed, color, errMessage: $"element color was not {nameof(color)}");
        return;
        void MoveByOffsetActions() => divGreen.MoveToElementByOffsetOfOffset(xOffset, yOffset, shiftX, shiftY);
    }

    [TestMethod, Description("Can move by offset from center of element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToElementByOffsetFromCenterOfElement()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<Divider>(out var divider, By.CssSelector("div#mouse-tracker"));
        Sa.ShouldNotThrowException(() => divider.MoveToElement(8, 0));

        var result = FrameworkTestsView
            .FindWebElement<Span>(By.CssSelector("span#relative-location"))
            .Text
            .Split(", ");
        var actual = Math.Abs(int.Parse(result.First()) - 108) < 2;

        Sa.ShouldBeTrue(actual, "expected to be able to move by offset from center of element");
    }

    [TestMethod, Description("Can move to end")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToEnd()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .GetWebElement<ElementBase>(out var body, By.TagName("body"))
            .FindWebElements<Hyperlink>(By.TagName("a"))
            .Last();

        Sa.ShouldNotThrowException(MoveToEndActions);
        SeleniumBaseInstance.WaitFor(_ => hyperlink.ElementIsVisibleInViewport());
        Sa.ShouldBeVisibleInViewport(hyperlink);
        return;
        void MoveToEndActions() => body.MoveToEnd();
    }

    [TestMethod, Description("Can move to location")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanMoveToLocation()
    {
        var by = By.CssSelector("#move-status");
        var hoverable = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.MouseInteraction)
            .GetWebElement<TextBox>(out var clickable, By.CssSelector("#clickable"))
            .FindWebElement<Button>(By.CssSelector("#hover"));

        WebDriver.ExecuteScript("arguments[0].scrollIntoView({block: 'center', inline: 'center'});", hoverable.WrappedElement);
        var x = Convert.ToInt32(WebDriver.ExecuteScript("const r = arguments[0].getBoundingClientRect(); return Math.floor((r.left + r.right) / 2);", hoverable.WrappedElement));
        var y = Convert.ToInt32(WebDriver.ExecuteScript("const r = arguments[0].getBoundingClientRect(); return Math.floor((r.top + r.bottom) / 2);", hoverable.WrappedElement));
        var expected = ExpectedResults.MouseHoveredEvent.Description();

        clickable.MoveToLocation(x, y);
        SeleniumBaseInstance.WaitFor(_ => WebDriver.FindElement(by).Text == expected, MediumShortTimeout, UltraFastTimeout);
        Assert.AreEqual(expected, WebDriver.FindElement(by).Text, $"Hover event was not received at viewport coordinates ({x}, {y}).");
    }

    [TestMethod, Description("Can call NativeClick method to click on an element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanNativeClick()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .FindWebElement<Hyperlink>(By.CssSelector("tr:first-child > td:first-child > a"));

        Sa.ShouldNotThrowException(NativeClickActions)

            ;

        var actual = FrameworkTestsView.GetWebPageTitle;
        var expected = ExpectedResults.ActualXhtmlPage.Description();

        Sa.ShouldBeEquivalentTo(actual, expected);
        return;
        void NativeClickActions() => hyperlink.ClickLink(true);
    }

    [TestMethod, Description("Can page down")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanPageDown()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .GetWebElement<UnOrderedList>(out var unOrderedList, By.TagName("ul"))
            .FindWebElements<Hyperlink>(By.TagName("a"))
            .Last();

        Sa.ShouldNotThrowException(PageDownActions)

            ;
        return;
        void PageDownActions()
        {
            var waitFor = new Func<IWebDriver, bool>(_ => hyperlink.ElementIsVisibleInViewport());

            unOrderedList.PageDown();
            SeleniumBaseInstance.WaitFor(waitFor, SuperShortTimeout, UltraFastTimeout);
        }
    }

    [TestMethod, Description("Can move to the home position")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanPageHome()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LongContentPage)
            .GetWebElement<ElementBase>(out var header, By.CssSelector("body > h1"))
            .FindHiddenWebElement<Hyperlink>(By.CssSelector("#link4"))
            .ScrollIntoView();
        Sa.ShouldNotThrowException(PageHomeActions)

            ;
        return;
        void PageHomeActions()
        {
            header.PageHome();
            SeleniumBaseInstance.WaitFor(_ => header.ElementIsVisibleInViewport(), ApplicationTimeouts.SuperShort, UltraFastTimeout);
        }
    }

    [TestMethod, Description("Can move to the home position")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanPageHomeInTextArea()
    {
        var textArea = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .FindWebElement<TextArea>(By.CssSelector("#story"));
        var expected = $"{GeneralExtensions.GetNewGuidAsString()}\n{GeneralExtensions.GetNewGuidAsString()}";
        textArea.SetTextAreaValue(expected);
        WebDriver.ExecuteScript("arguments[0].focus(); arguments[0].setSelectionRange(arguments[0].value.length, arguments[0].value.length);", textArea.WrappedElement);

        textArea.PageHome();

        var selectionStart = Convert.ToInt32(WebDriver.ExecuteScript("return arguments[0].selectionStart;", textArea.WrappedElement));
        var selectionEnd = Convert.ToInt32(WebDriver.ExecuteScript("return arguments[0].selectionEnd;", textArea.WrappedElement));
        Assert.AreEqual(0, selectionStart, "PageHome should move the caret to the beginning of the textarea.");
        Assert.AreEqual(0, selectionEnd, "PageHome should not leave a selection in the textarea.");
    }

    [TestMethod, Description("Can paste value from the clipboard into a content editable control")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanPasteValueFromClipboard()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textArea = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .FindWebElement<TextArea>(By.CssSelector("#story"));
        textArea.SetTextAreaValue(expected);
        ClipboardTestProbe.Attach(WebDriver, textArea.WrappedElement, expected, "copy");

        textArea.CopyToClipBoard();
        textArea.ClearTextAreaValue();
        textArea.PasteValueFromClipboard();

        ClipboardTestProbe.AssertRoundTrip(WebDriver, textArea.Value, expected, "copy");
    }

    [TestMethod, Description("Can press specified key")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanPressKey()
    {
        try
        {
            const string expected = "keydown";
            var keysEventInput = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
                .FindWebElement<TextBox>(By.CssSelector("input#theworks"));

            Sa.ShouldNotThrowException(PressKeyActions)

                ;
            return;
            void PressKeyActions()
            {
                keysEventInput.ScrollIntoView();
                keysEventInput.PressKey(Keys.Shift);

                var actual = FrameworkTestsView
                    .FindWebElement<TextBox>(By.CssSelector("#result"))
                    .TextBoxValue;

                keysEventInput.PressKey(Keys.Shift);
                Sa.ShouldBeTrue(actual.EndsWith(expected), $"the actual text \"{actual}\" was expected to end with \"{expected}\"");
            }
        } finally
        {
            SeleniumBaseInstance.WebDriver.ResetInputState();
        }
    }

    [TestMethod, Description("Can press left arrow key")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanPressLeftArrowKey()
    {
        var horizontalSlider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.HorizontalSlider)
            .GetWebElement<Span>(out var rangeSpan, By.CssSelector("span#range"))
            .FindWebElement<Button>(By.CssSelector("div.sliderContainer > input"));
        var width = horizontalSlider.Size.Width;
        var xOffset = (int)(width * 0.5);

        Sa.ShouldNotThrowException(TestActions)

            ;
        return;
        void TestActions()
        {
            horizontalSlider.MoveToAndClickByOffset(xOffset, 0);

            var expected = decimal.Parse(rangeSpan.Text);

            for (var i = 0; i < 4; i++)
            {
                horizontalSlider.PressLeftArrowKey();
            }

            var actual = decimal.Parse(rangeSpan.Text);
            Sa.ShouldBeLessThan(actual, expected);
        }
    }

    [TestMethod, Description("Can press right arrow key")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanPressRightArrowKey()
    {
        var horizontalSlider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.HorizontalSlider)
            .GetWebElement<Span>(out var rangeSpan, By.CssSelector("span#range"))
            .FindWebElement<Button>(By.CssSelector("div.sliderContainer > input"));
        var width = horizontalSlider.Size.Width;
        var xOffset = (-width / 2);

        Sa.ShouldNotThrowException(TestActions)

            ;
        return;
        void TestActions()
        {
            var expected = decimal.Parse(rangeSpan.Text);

            // click on the left most increment to start things off
            horizontalSlider.MoveToAndClickByOffset(xOffset, 0);

            for (var i = 0; i < 4; i++)
            {
                horizontalSlider.PressRightArrowKey();
            }

            var actual = decimal.Parse(rangeSpan.Text);

            Sa.ShouldBeGreaterThan(actual, expected);
        }
    }

    [TestMethod, Description("Can release the specified key")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanReleaseKey()
    {
        const string expected = "focus keydown keydown keypress keyup keydown keypress keyup keyup";

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .GetWebElement<ElementBase>(out var result, By.CssSelector("p#resultParagraph"))
            .GetWebElement<TextBox>(out var textBox, By.CssSelector("input#theworks"));
        Sa.ShouldNotThrowException(ReleaseKeyActions)

            ;
        return;
        void ReleaseKeyActions()
        {
            textBox.ScrollIntoView();
            textBox.Click();
            textBox.PressKey(Keys.LeftShift);
            textBox.SendKeys("ab");
            textBox.ReleaseKey(Keys.LeftShift);
            Sa.ShouldContain(result.Text, expected);
        }
    }

    [TestMethod, Description("Can scroll to the left-most position")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanScrollIntoView()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.PageWithScrollingFrameOutOfView)
                .GetWebElement<ElementBase>(out var frame, By.CssSelector("iframe[name='scrolling_frame']"));
            Sa.ShouldNotThrowException(ScrollActions)

                ;
            return;
            void ScrollActions()
            {
                var checkboxBy = By.Name("scroll_checkbox");

                frame.ScrollIntoView();
                FrameworkTestsView
                    .SwitchToFrame(frame)
                    .FindWebElement<Checkbox>(checkboxBy)
                    .ScrollIntoView(waitUntilVisibleInViewport: false)
                    .WaitForAnimation(FastTimeout);
                Sa.ShouldBeVisible(checkboxBy);
            }
        } finally
        {
            FrameworkTestsView.SwitchBackToDefaultContent<FrameworkTestsView>();
        }
    }

    [TestMethod, Description("Can scroll to the left-most position")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanScrollLeft()
    {
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.HorizontalScrollableMenu)
            .FindWebElement<Divider>(By.CssSelector("div.scrollmenu"));
        var navLinkBy = By.CssSelector("a[href*='#home']");

        Sa.ShouldNotThrowException(ScrollActions)

            ;
        return;
        void ScrollActions()
        {
            divider.ScrollRight().WaitForAnimation(SuperFastTimeout);
            divider.ScrollLeft();
            Sa.ShouldBeVisible(navLinkBy);
        }
    }

    [TestMethod, Description("Can scroll to the right-most position")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanScrollRight()
    {
        var divider = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.HorizontalScrollableMenu)
            .FindWebElement<Divider>(By.CssSelector("div.scrollmenu"));
        var navLinkBy = By.CssSelector("a[href*='#work']");

        Sa.ShouldNotThrowException(ScrollActions)

            ;
        return;
        void ScrollActions()
        {
            divider.ScrollRight();
            Sa.ShouldBeVisible(navLinkBy);
        }
    }

    [TestMethod, Description("Can scroll to the right-most edge of the page")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanScrollToEdgeOfPage()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.HorizontalScrollableMenu)
            .GetWebElement<Divider>(out var divider, By.CssSelector("body > div.scrollmenu"))
            .FindHiddenWebElement<Hyperlink>(By.CssSelector("a[href='#work']"));

        FluentActions
            .Invoking(ScrollingActions)

            ;
        return;
        void ScrollingActions()
        {
            divider.ScrollToEdgeOfPage();
            Sa.ShouldBeTrue(hyperlink.Displayed);
        }
    }

    [TestMethod, Description("Can scroll to the end of the page")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanScrollToEndOfPage()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindWebElements<Hyperlink>(By.TagName("a"))
            .Last();

        Sa.ShouldNotThrowException(ScrollToEndOfPageActions)

            ;
        return;
        void ScrollToEndOfPageActions()
        {
            hyperlink.ScrollToEndOfPage();
            Sa.ShouldBeTrue(hyperlink.Displayed);
        }
    }

    [TestMethod, Description("Can scroll to the top of the page")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanScrollToTopOfPage()
    {
        var by = By.CssSelector("ul > li:first-child > a");

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .FindHiddenWebElement<Hyperlink>(By.CssSelector("ul > li:last-child > a"))
            .ScrollIntoView(waitUntilVisibleInViewport: false);
        FluentActions
            .Invoking(ScrollingActions)

            ;
        return;
        void ScrollingActions()
        {
            FrameworkTestsView
                .FindWebElement<Hyperlink>(by)
                .ScrollToTopOfPage();
            by.WaitUntilVisible(SeleniumBaseInstance, SuperShortTimeout, UltraFastTimeout);
            Sa.ShouldBeVisible(by);
        }
    }

    [TestMethod, Description("Can select all items on a page")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanSelectAll()
    {
        var header = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextArea)
            .FindWebElement<ElementBase>(By.TagName("h1"));
        var expected = header.Text;

        header.SelectAll(moveToHome: false);

        var selected = (string)WebDriver.ExecuteScript("return window.getSelection().toString();");
        Assert.IsTrue(selected.Contains(expected, StringComparison.Ordinal), "The selected page text did not contain the header.");
    }

    [TestMethod, Description("Can send escape key to window")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanSendEscapeKeyToWindow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ModalOptions)
            .GetWebElement<Button>(out var button, AvailablePageLinks.ModalOptions.Locator);
        FluentActions
            .Invoking(SendKeyActions)

            ;
        return;
        void SendKeyActions()
        {
            var by = By.CssSelector("#myModal > div > div.modal-content");

            button.Click();
            by.WaitUntilVisible(SeleniumBaseInstance, SuperShortTimeout, UltraFastTimeout);
            WebDriver.SendKeysToActiveElement(Keys.Tab);
            WebDriver.SendKeysToActiveElement(Keys.Tab);
            button.SendEscapeKeyToWindow();

            by.WaitUntilNoLongerVisible(SeleniumBaseInstance, SuperShortTimeout, UltraFastTimeout);
        }
    }

    [TestMethod, Description("Can call SetValueAction method to set text element values")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Regression, TestTrait.WebControlActions, TestTrait.Selenium, TestTrait.PR)]
    public void CanSetValueAction()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElements<TextBox>(By.CssSelector("form > input[type=text]"))
            .PickRandom();

        Sa.ShouldNotThrowException(SetValueActions)

            ;
        return;
        void SetValueActions()
        {
            var actual = textbox.SetTextBoxValue(expected).Value;
            Sa.ShouldBeEquivalentTo(actual!, expected);
        }
    }

    [TestMethod, Description("Can hold down the shift key while clicking element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanShiftClick()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickEventPage)
            .GetWebElement<Divider>(out var toClick, By.CssSelector("div#eventish"));
        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.DoPageTransition(ClickAction))

            ;

        var actual = FrameworkTestsView.FindWebElement<Span>(By.CssSelector("span#shiftKey")).Text;
        var expected = ExpectedResults.IsTrue.Description();

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value \"{actual}\" was expected to be\"{expected}\"");
        return;
        void ClickAction() => toClick.ShiftClick();
    }

    [TestMethod, Description("Can shift click on hyperlink to open linked page in a new window")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanShiftClickToOpenNewWindow()
    {
        var expected = string.Empty;

        try
        {
            var hyperlink = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out expected)
                .RetrieveListOfWindowHandles(out _)
                .FindWebElement<Hyperlink>(By.CssSelector($"a[href*='{AvailablePageLinks.XhtmlTest.RelativePath}']"));

            Sa.ShouldNotThrowException(ShiftClickActions)

                ;
            return;
            void ShiftClickActions()
            {
                hyperlink.ShiftClickToOpenNewWindow();

                var actual = FrameworkTestsView.GetListOfWindowHandles.Except([expected]).FirstOrDefault();
                Sa.ShouldNotBeNull(actual!);
            }
        } finally
        {
            var handleToClose = FrameworkTestsView.GetListOfWindowHandles.Except([expected]).FirstOrDefault();
            if (handleToClose is not null)
            {
                WebDriver.CloseWindowHandle(handleToClose);
            }
        }
    }

    [TestMethod, Description("Can shift click on hyperlink to open linked page in a new window")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanSmoothlyScrollIntoView()
    {
        var siblingDividers = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.LargeAndDeepDom)
            .FindWebElements<Divider>(By.CssSelector("div[class*='large-12 tier']"));

        Sa.ShouldNotThrowException(SmoothScrollingActions);
        return;
        void SmoothScrollingActions()
        {
            siblingDividers
                .Take(10)
                .ForEach(div =>
                {
                    div.HighlightOrUnHighlightElement();
                    div.SmoothlyScrollIntoView();
                    div.HighlightOrUnHighlightElement(false);
                });
        }
    }

    [TestMethod, Description("Can trigger a mouse click event")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.CombinedInput, TestTrait.Framework, TestTrait.Selenium, TestTrait.PR)]
    public void CanTriggerMouseClickEvent()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ClickEventPage)
            .GetWebElement<Divider>(out var toClick, By.CssSelector("div#eventish"));
        Sa.ShouldNotThrowException(() => SeleniumBaseInstance.DoPageTransition(ClickAction, timeout: SuperShortTimeout, pollInterval: UltraFastTimeout));
        Sa.ShouldBeVisible(By.CssSelector("#result > ul > li"));
        return;
        void ClickAction() => toClick.TriggerMouseClickEvent();
    }
}