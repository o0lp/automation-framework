using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.ActionsTests;

[TestClass]
public sealed class KeyboardInteractionsTests : SeleniumBaseTest
{
    [TestMethod, Description("Should allow for basic keyboard input")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Regression, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowBasicKeyboardInput()
    {
        var expected = Randomization.GetRandomString(8).ToLower();
        var keyReporter = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<TextBox>(By.CssSelector("input#keyReporter"));

        keyReporter.ScrollIntoView();
        keyReporter.SendKeys(expected);

        var actual = keyReporter.TextBoxValue;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value was \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should be able to generate keyboard shortcuts")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowGeneratingKeyboardShortcuts()
    {
        var colors = new[]
        {
            Color.Green,
            Color.LightBlue,
            Color.Silver
        };

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.KeyboardShortcut)
            .GetWebElement<ElementBase>(out var body, By.XPath("//body"))
            .VerifyBackgroundColor(Sa, body, Color.White);

        foreach (var color in colors)
        {
            if (color.Equals(Color.Green))
            {
                FrameworkTestsView.SendKeyboardShortcut(body, Keys.Shift, "1");
            }

            if (color.Equals(Color.LightBlue))
            {
                FrameworkTestsView.SendKeyboardShortcut(body, Keys.Alt, "1");
            } else
            {
                new Actions(WebDriver).KeyDown(Keys.Shift).KeyDown(Keys.Alt).SendKeys("1").KeyUp(Keys.Shift).KeyUp(Keys.Alt).Build().Perform();
            }

            FrameworkTestsView
                .VerifyElementColorToBe(Sa, body, color);
        }
    }

    [TestMethod, Description("Should allow selection by character")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSelectionByCharacter()
    {
        var expected = RandomPhrases.GenerateLoremPhrase(3, 3, false, false);
        var n = Randomization.GetRandomInt(3, 5);
        var ndx = expected.Length - n;
        var textInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.TextInput)
            .FindWebElement<TextBox>(By.CssSelector("input#textInput"));

        textInput.SendKeys(expected);

        var actual = textInput.TextBoxValue;

        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value was \"{actual}\" and was expected to be \"{expected}\"");
        textInput.DeleteNCharactersFromTheLeft(n);
        actual = textInput.TextBoxValue;
        expected = expected[..ndx];
        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value was \"{actual}\" and was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should allow selection by word")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSelectionByWord()
    {
        try
        {
            var expected = RandomPhrases.GenerateLoremPhrase(2, 2, false, false);
            var textInput = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.TextInput)
                .FindWebElement<TextBox>(By.CssSelector("input#textInput"));

            textInput.SendKeys(expected);

            var actual = textInput.TextBoxValue;

            Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value was \"{actual}\" and was expected to be \"{expected}\"");
            textInput.DeleteTextFromTheLeft();
            actual = textInput.TextBoxValue;
            expected = $"{expected.Split().First()} ";
            Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value was \"{actual}\" and was expected to be \"{expected}\"");
        } finally
        {
            WebDriver.ResetInputState();
        }
    }

    [TestMethod, Description("Should allow select all")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSelectionSelectAll()
    {
        try
        {
            var expected = Randomization.GetRandomAlphaNumericString(8);
            var textInput = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.TextInput)
                .FindWebElement<TextBox>(By.CssSelector("input#textInput"));

            textInput.SendKeys(expected);

            var actual = textInput.TextBoxValue;

            Sa.ShouldBeEquivalentTo(actual, expected, $"the actual value was \"{actual}\" and was expected to be \"{expected}\"");
            textInput.DeleteAll();
            actual = textInput.TextBoxValue;
            Sa.ShouldBeNullOrEmpty(actual, "because the actual value was expected to be null or empty");
        } finally
        {
            SeleniumBaseInstance.WebDriver.ResetInputState();
        }
    }

    [TestMethod, Description("Should allow for basic keyboard input")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSendingKeyDownOnly()
    {
        try
        {
            const string expected = "keydown";
            var keysEventInput = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
                .FindWebElement<TextBox>(By.CssSelector("input#theworks"));

            keysEventInput.ScrollIntoView();
            keysEventInput.PressKey(Keys.Shift);

            var actual = FrameworkTestsView
                .FindWebElement<TextBox>(By.CssSelector("#result"))
                .TextBoxValue;

            keysEventInput.PressKey(Keys.Shift);
            Sa.ShouldBeTrue(actual.EndsWith(expected), $"the actual text \"{actual}\" was expected to end with \"{expected}\"");
        } finally
        {
            SeleniumBaseInstance.WebDriver.ResetInputState();
        }
    }

    [TestMethod, Description("Should allow sending keys to active element")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSendingKeysToActiveElement()
    {
        var guidAsString = GeneralExtensions.GetNewGuidAsString();
        var sb = new StringBuilder();

        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.BodyTypingTest);
        guidAsString
            .ForEach(c =>
            {
                var value = c.ToString();

                SeleniumBaseInstance.WebDriver.SendKeysToActiveElement(value);
                sb.Append($"{value} ");
            });

        var actual = FrameworkTestsView
            .FindWebElement<Divider>(By.Id("body_result"))
            .Text;
        var expected = sb.ToString().TrimEnd();

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Should allow sending keys with left shift pressed")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSendingKeysWithLeftShiftPressed()
    {
        var keysEventInput = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .FindWebElement<TextBox>(By.CssSelector("input#theworks"));

        keysEventInput.ScrollIntoView();
        keysEventInput.Click();
        keysEventInput.PressKey(Keys.LeftShift);
        keysEventInput.SendKeys("ab");
        keysEventInput.ReleaseKey(Keys.LeftShift);

        var actual = FrameworkTestsView
            .FindWebElement<ElementBase>(By.CssSelector("p#resultParagraph"))
            .Text;
        var expected = "focus keydown keydown keypress keyup keydown keypress keyup keyup";

        Sa.ShouldContain(actual, expected, $"the actual text \"{actual}\" was expected to contain \"{expected}\"");
        actual = keysEventInput.TextBoxValue;
        expected = "AB";
        Sa.ShouldBeEquivalentTo(actual, expected, $"the actual text \"{actual}\" was expected to be \"{expected}\"");
    }

    [TestMethod, Description("Should allow sending key up")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSendingKeysWithShiftPressed()
    {
        try
        {
            var keysEventInput = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
                .FindWebElement<TextBox>(By.CssSelector("input#theworks"));

            keysEventInput.ScrollIntoView();
            keysEventInput.Click();
            keysEventInput.PressKey(Keys.Shift);
            keysEventInput.SendKeys("ab");
            keysEventInput.ReleaseKey(Keys.Shift);

            var actual = FrameworkTestsView
                .FindWebElement<ElementBase>(By.CssSelector("p#resultParagraph"))
                .Text;
            var expected = "focus keydown keydown keypress keyup keydown keypress keyup keyup";

            Sa.ShouldContain(actual, expected, $"the actual text \"{actual}\" was expected to contain \"{expected}\"");
            actual = keysEventInput.TextBoxValue;
            expected = "AB";
            Sa.ShouldBeEquivalentTo(actual, expected, $"the actual text \"{actual}\" was expected to be \"{expected}\"");
        } finally
        {
            SeleniumBaseInstance.WebDriver.ResetInputState();
        }
    }

    [TestMethod, Description("Should allow sending key up")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldAllowSendingKeyUp()
    {
        try
        {
            var keysEventInput = FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
                .GetWebElement<TextBox>(out var keyLogger, By.CssSelector("#result"))
                .FindWebElement<TextBox>(By.CssSelector("input#theworks"));

            keysEventInput.ScrollIntoView();
            keysEventInput.PressKey(Keys.Shift);

            var actual = keyLogger.TextBoxValue;
            var expected = "keydown";

            Sa.ShouldBeTrue(actual.EndsWith(expected), $"the actual text \"{actual}\" was expected to end with \"{expected}\"");
            keysEventInput.ReleaseKey(Keys.Shift);
            actual = keyLogger.TextBoxValue;
            expected = "keyup";
            Sa.ShouldBeTrue(actual.EndsWith(expected), $"the actual text \"{actual}\" was expected to end with \"{expected}\"");
        } finally
        {
            SeleniumBaseInstance.WebDriver.ResetInputState();
        }
    }

    [TestMethod, Description("Should throw null argument exception when trying to send null keys")]
    [TestCategory<TestTrait>(TestTrait.Actions, TestTrait.Framework, TestTrait.Keyboard, TestTrait.Selenium, TestTrait.PR)]
    public void ShouldThrowExceptionWhenSendingNullKeys()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.JavascriptPage)
            .GetWebElement<TextBox>(out var element, By.CssSelector("#keyReporter"))
            .VerifyTestActionsThrows<ArgumentNullException>(Sa, () => element.SendKeys(null));
    }
}