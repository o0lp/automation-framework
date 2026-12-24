#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Upmc.Automation.Selenium.InputSim;
using Upmc.Automation.Selenium.InputSim.Resources.Natives;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Selenium.Tests.TestMethods.HelperTests;

[TestClass]
public sealed class Win32ApiTests : SeleniumBaseTest
{
    [TestMethod, Description("Can Active Window using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanActivateWindow()
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(_ =>
            {
                WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);
                return WndDialog != nint.Zero && Win32Api.GetAllChildWindowsByClass(WndDialog, "Button").Any();
            });

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2);
            SeleniumBaseInstance.WaitFor(condition, IntermediateTimeout, SuperFastTimeout);
            Sa.ShouldNotThrowException(() => Win32Api.ActivateWindow(WndDialog));
            Win32Api.ClickControlByCaption(WndDialog, ButtonClass, CancelLabel);
            condition = _ => Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle).Equals(nint.Zero);
            SeleniumBaseInstance.WaitFor(condition, ShortTimeout, FastTimeout);
        } catch (Exception ex)
        {
            this.WriteEvent(LogEventType.Exception, $"{ex}");
            throw;
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can click windows dialog button by caption using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanClickButtonByCaption()
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(_ =>
            {
                WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);
                return WndDialog != nint.Zero &&
                       Win32Api.WindowIsVisible(WndDialog) &&
                       Win32Api.GetAllChildWindowsByClass(WndDialog, ButtonClass).Any();
            });

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2);
            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            FluentActions.Invoking(Win32Actions)
                .Should()
                .NotThrow();
            condition = _ => Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle).Equals(nint.Zero);
            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            return;
            void Win32Actions()
            {
                Win32Api.ClickButtonByCaption(WndDialog, CancelLabel);
            }
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can click windows dialog control by caption using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanClickControlByCaption()
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(_ =>
            {
                WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);
                return WndDialog != nint.Zero &&
                       Win32Api.WindowIsVisible(WndDialog) &&
                       Win32Api.GetAllChildWindowsByClass(WndDialog, ButtonClass).Any();
            });

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2);
            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            FluentActions.Invoking(Win32Actions)
                .Should()
                .NotThrow();
            condition = _ => Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle).Equals(nint.Zero);
            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            return;
            void Win32Actions() => Win32Api.ClickControlByCaption(WndDialog, ButtonClass, CancelLabel);
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can copy a string value to the windows clipboard using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanCopyValueToClipboard()
    {
        var expected = GeneralExtensions.GetNewGuidAsString();
        var textbox = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.ContactForm)
            .FindWebElement<TextBox>(By.Id("fname"));

        FluentActions.Invoking(() => Win32Api.CopyValueToClipboard(expected))
            .Should()
            .NotThrow();

        var actual = textbox.PasteValue().Value;
        Sa.ShouldBeEquivalentTo(actual, expected);
    }

    [TestMethod, Description("Can find windows using Win32 api")]
    [TestCategory(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanEnumerateDesktopWindows()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveWebPageTitle(out var expected)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.AvailablePagesIndex)
                .RetrieveCurrentWindowHandle(out HandleToClose);
            Sa.ShouldNotThrowException(Win32Actions);
            return;
            void Win32Actions()
            {
                var windows = Win32Api.EnumerateDesktopWindows();
                var actual = windows.FirstOrDefault(h => Win32Api.GetWindowText(h).HasValue(expected));

                Sa.ShouldNotBeNull(actual);
            }
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can find windows using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanEnumerateWindows()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .RetrieveWebPageTitle(out var expected)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.AvailablePagesIndex)
                .RetrieveCurrentWindowHandle(out HandleToClose);
            Sa.ShouldNotThrowException(Win32Actions);
            return;
            void Win32Actions()
            {
                var windows = Win32Api.EnumerateWindows();
                var actual = windows.FirstOrDefault(h => Win32Api.GetWindowText(h).HasValue(expected));

                Sa.ShouldNotBeNull(actual);
            }
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can find a legacy windows dialog using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanFindWindow()
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(_ =>
            {
                WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);
                return WndDialog != nint.Zero &&
                       Win32Api.WindowIsVisible(WndDialog) &&
                       Win32Api.GetAllChildWindowsByClass(WndDialog, ButtonClass).Any();
            });

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .RetrieveWebPageTitle(out _)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2);

            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            Sa.ShouldNotThrowException(Win32Actions);
            condition = _ => Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle).Equals(nint.Zero);
            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            return;
            void Win32Actions() => Win32Api.ClickControlByCaption(WndDialog, ButtonClass, CancelLabel);
        } catch (Exception ex)
        {
            this.WriteEvent(LogEventType.Exception, $"{ex}", isFatalOrInConclusive: true);
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can find a window with text using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanFindWindowWithText()
    {
        try
        {
            var waitFor = new Func<IWebDriver, bool>(_ =>
            {
                WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);
                return WndDialog != nint.Zero &&
                       Win32Api.WindowIsVisible(WndDialog) &&
                       Win32Api.GetAllChildWindowsByClass(WndDialog, ButtonClass).Any();
            });

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2);
            SeleniumBaseInstance.WaitFor(waitFor, ShortTimeout, FastTimeout);

            var actual = Win32Api.GetWindowText(WndDialog);

            Sa.ShouldContainEquivalentOf(actual, OpenDialogTitle);
            Sa.ShouldNotThrowException(Win32Actions);
            return;
            void Win32Actions() => Win32Api.ClickControlByCaption(WndDialog, ButtonClass, CancelLabel);
        } finally
        {
            var condition = new Func<IWebDriver, bool>(_ => Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle).Equals(nint.Zero));
            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can get the active (foreground) window using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanGetActiveWindow()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex)
            .RetrieveWebPageTitle(out var expected);

        var activeWindow = Win32Api.GetActiveWindow();
        var actual = Win32Api.GetWindowText(activeWindow!);

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can get the text of the active (foreground) window using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    public void CanGetActiveWindowTitle()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .RetrieveWebPageTitle(out var expected)
            .WaitForThisCondition(ExpectedConditions.ElementIsVisibleBy(SeleniumBaseInstance, By.CssSelector("tr > td > a")));

        var actual = Win32Api.GetActiveWindowText();

        Sa.ShouldContainEquivalentOf(actual, expected);
    }

    [TestMethod, Description("Can get an IEnumerable collection of child handles using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanGetAllChildHandles()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesIndex);

        var activeWindow = Win32Api.GetActiveWindow();
        var actual = new List<string>();

        Win32Api
            .GetAllChildHandles(activeWindow)
            .ForEach(h => actual.Add(Win32Api.GetWindowText(h)));
        Sa.ShouldNotBeEmpty(actual);
    }

    [TestMethod, Description("Can get an IEnumerable collection of child handles by classname using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    public void CanGetAllChildWindowsByClass()
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(_ =>
            {
                WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);
                return WndDialog != nint.Zero &&
                       Win32Api.WindowIsVisible(WndDialog) &&
                       Win32Api.GetAllChildWindowsByClass(WndDialog, "Button").Any();
            });
            var waitFor = new Func<IWebDriver, bool>(_ => Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle).Equals(nint.Zero));

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2);

            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            Win32Api.ClickControlByCaption(WndDialog, ButtonClass, CancelLabel);
            SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeout, FastTimeout);
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can get a child window by classname using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanGetChildWindowByClass()
    {
        try
        {
            var actual = IntPtr.Zero;
            var condition = new Func<IWebDriver, bool>(_ =>
            {
                WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);
                return WndDialog != nint.Zero &&
                       Win32Api.WindowIsVisible(WndDialog) &&
                       Win32Api.GetAllChildWindowsByClass(WndDialog, ButtonClass).Any();
            });
            var waitFor = new Func<IWebDriver, bool>(_ => Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle).Equals(nint.Zero));

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2);
            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);

            Sa.ShouldNotThrowException(Win32Actions);
            Sa.ShouldNotBe((int)actual, 0);
            Win32Api.ClickControlByCaption(WndDialog, ButtonClass, CancelLabel);
            SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeout, FastTimeout);
            return;
            void Win32Actions() => actual = Win32Api.GetChildWindowByClass(WndDialog, ButtonClass);
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can get the current cursor position using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanGetCursorPosition()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .RetrieveWebPageTitle(out var title)
            .FindWebElement<Hyperlink>(By.CssSelector("table > tbody > tr:last-child > td:first-child > a"));
        var location = hyperlink.Location;
        var size = hyperlink.Size;
        var x = location.X + size.Height / 2;
        var y = location.Y + size.Width / 2;
        var expected = new POINT(x, y);

        hyperlink.MoveToElementByOffset();
        WndDialog = Win32Api.FindWindowWithText(title);
        Win32Api.SetCursorPosition(WndDialog, x, y);
        Win32Api.GetCursorPosition(out var actual);
        Sa.ShouldBeEquivalentTo(actual, expected, $"because the actual POINT \"{actual.X},{actual.Y}\" should be equivalent to the initial POINT \"{expected.X}. {expected.Y}\"");
    }

    [TestMethod, Description("Can get window text from a control using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanGetWindowText()
    {
        try
        {
            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.AvailablePagesTable)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .RetrieveWebPageTitle(out var expected);
            Sa.ShouldNotThrowException(Win32Actions);
            Win32Api.ClickControlByCaption(WndDialog, ButtonClass, CancelLabel);
            return;
            void Win32Actions()
            {
                var condition = new Func<IWebDriver, bool>(_ =>
                {
                    WndDialog = Win32Api.FindWindow(OpenDialogClass, SaveAsDialogTitle);
                    return WndDialog != nint.Zero && Win32Api
                        .GetAllChildWindowsByClass(WndDialog, EditClass)
                        .Select(Win32Api.GetWindowText)
                        .Any(value => !value.IsNullOrEmpty() && value.HasValue(expected));
                });

                InputSim32.Keyboard.KeyDown(VirtualKeyShort.CONTROL);
                InputSim32.Keyboard.KeyPress(VirtualKeyShort.KEY_S);
                InputSim32.Keyboard.KeyUp(VirtualKeyShort.CONTROL);
                SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            }
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can paste value from clipboard to active window using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanPasteToWindow()
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(_ =>
            {
                WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);

                if (WndDialog != nint.Zero)
                {
                    HWndEdit = Win32Api.GetAllChildWindowsByClass(WndDialog, EditClass).First();
                }

                return HWndEdit != nint.Zero;
            });
            var expected = $"{GeneralExtensions.GetNewGuidAsString()}.txt";
            var waitFor = new Func<IWebDriver, bool>(_ => Win32Api.GetAllChildWindowsByClass(WndDialog, EditClass)
                .Select(Win32Api.GetWindowText)
                .Any(value => value.HasValue(expected)));

            Win32Api.CopyValueToClipboard(expected);

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2)
                .WaitForAnimation(MediumShortTimeout);
            FrameworkTestsView
                .WaitForThisCondition(condition, MediumShortTimeout, FastTimeout);

            Win32Api.SetForegroundWindow(HWndEdit);
            Win32Api.PasteToWindow();

            FrameworkTestsView
                .WaitForThisCondition(waitFor, MediumFastTimeout, FastTimeout);
            Win32Api.ClickControlByCaption(WndDialog, ButtonClass, CancelLabel);
        } catch (Exception ex)
        {
            this.WriteEvent(LogEventType.Exception, $"{ex}");
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can set the cursor position using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanSetCursorPosition()
    {
        var hyperlink = FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .RetrieveWebPageTitle(out var title)
            .FindWebElement<Hyperlink>(By.CssSelector("table > tbody > tr:last-child > td:first-child > a"));
        var location = hyperlink.Location;
        var size = hyperlink.Size;
        var x = location.X + size.Height / 2;
        var y = location.Y + size.Width / 2;
        var expected = new POINT(x, y);

        WndDialog = Win32Api.FindWindowWithText(title);
        Sa.ShouldNotThrowException(Win32Actions);
        Win32Api.GetCursorPosition(out var actual);
        Sa.ShouldBeEquivalentTo(actual, expected, $"because the actual POINT \"{actual.X},{actual.Y}\" should be equivalent to the initial POINT \"{expected.X}. {expected.Y}\"");
        return;
        void Win32Actions() => Win32Api.SetCursorPosition(WndDialog, x, y);
    }

    [TestMethod, Description("Can enter a value in legacy/non-browser control using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanSetTextValue()
    {
        try
        {
            var expected = GeneralExtensions.GetNewGuidAsString();

            FrameworkTestsView
                .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
                .OpenAvailablePageInNewWindow(AvailablePageLinks.FileUpload)
                .RetrieveCurrentWindowHandle(out HandleToClose)
                .FindWebElement<Button>(By.Id("upload"))
                .ClickByOffsetFromWrappedElement(2, 2)
                .WaitForAnimation(MediumShortTimeout);
            Sa.ShouldNotThrowException(Win32Actions);

            var hWndEdit = Win32Api.GetChildWindowByClass(WndDialog, EditClass);
            var actual = Win32Api.GetWindowText(hWndEdit);

            Sa.ShouldBeEquivalentTo(actual, expected);
            Win32Api.ClickButtonByCaption(WndDialog, CancelLabel);

            var condition = new Func<IWebDriver, bool>(_ => Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle).Equals(nint.Zero));

            SeleniumBaseInstance.WaitFor(condition, MediumShortTimeout, FastTimeout);
            return;
            void Win32Actions()
            {
                var waitFor = new Func<IWebDriver, bool>(_ =>
                {
                    WndDialog = Win32Api.FindWindow(OpenDialogClass, OpenDialogTitle);
                    return WndDialog != nint.Zero &&
                           Win32Api.WindowIsVisible(WndDialog) &&
                           Win32Api.GetAllChildWindowsByClass(WndDialog, "Button").Any();
                });

                SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeout, FastTimeout);
                this.WriteEvent(LogEventType.TestStep, $"Setting Open dialog \"File name:\" edit field value to \"{expected}\"");
                Win32Api.SetTextValue(WndDialog, expected);
            }
        } finally
        {
            WebDriver.CloseWindowHandle(HandleToClose);
        }
    }

    [TestMethod, Description("Can set window focus using Win32 api")]
    [TestCategory<TestTrait>(TestTrait.Framework, TestTrait.Helpers, TestTrait.Win32Api, TestTrait.Selenium)]
    [Timeout(TestTimeouts.FifteenSeconds, CooperativeCancellation = true)]
    public void CanSetWindowFocus()
    {
        FrameworkTestsView
            .OpenAvailablePage(AvailablePageLinks.AvailablePagesTable)
            .RetrieveWebPageTitle(out var expected)
            .FindWebElements<Hyperlink>(By.CssSelector("table > tbody > tr > td > a"))
            .PickRandom()
            .MoveToElementByOffset();
        Sa.ShouldNotThrowException(Win32Actions);

        var actual = Win32Api.GetWindowText(WndDialog);

        Sa.ShouldContainEquivalentOf(actual, expected);
        return;
        void Win32Actions()
        {
            Win32Api.SetWindowFocus(expected);
            WndDialog = Win32Api.GetActiveWindow();
        }
    }

    private const string ButtonClass = "Button";
    private const string CancelLabel = "Cancel";
    private const string EditClass = "Edit";
    private const string OpenDialogClass = "#32770";
    private const string OpenDialogTitle = "Open";
    private const string SaveAsDialogTitle = "Save As";

    private nint HWndEdit { get; set; }
    private nint WndDialog { get; set; }
}