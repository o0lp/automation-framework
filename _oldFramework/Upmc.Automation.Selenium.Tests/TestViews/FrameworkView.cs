#nullable enable
using Upmc.Automation.Selenium.Tests.TestEnumerations;

namespace Upmc.Automation.Selenium.Tests.TestViews;

/// <summary>
/// Provides a view for framework-level UI automation tests, including web element interactions, navigation, and assertions.
/// </summary>
public class FrameworkTestsView(SeleniumBase seleniumBase) : FrameworkTestsBaseView(seleniumBase)
{
    /// <summary>
    /// Closes the browser alert and returns the current view.
    /// </summary>
    public FrameworkTestsView CloseBrowserAlert(
        ApplicationTimeouts timeout = ApplicationTimeouts.SuperShort,
        ApplicationTimeouts delay = ApplicationTimeouts.UltraFast) => CloseBrowserAlert<FrameworkTestsView>(timeout, delay);

    /// <summary>
    /// Closes the current browser tab if more than one tab is open.
    /// </summary>
    public FrameworkTestsView CloseCurrentTab()
    {
        if (GetListOfWindowHandles.Count is 1)
        {
            return this;
        }

        SeleniumBaseInstance.WebDriver.CloseTab();
        return this;
    }

    /// <summary>
    /// Creates a web control of the specified type from the given web element.
    /// </summary>
    public T CreateWebControl<T>(IWebElement element) where T : IWebControl => GetWebControl<T>(element);

    /// <summary>
    /// Performs a page transition after the specified action and returns the current view.
    /// </summary>
    public FrameworkTestsView DoPageTransitionAfterAction(
        Action action,
        bool waitForPageToLoad = false,
        ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.Quick)
    {
        SeleniumBaseInstance.DoPageTransition(action, waitForPageToLoad, timeout, pollInterval);
        return this;
    }

    /// <summary>
    /// Finds and clicks a web element by the specified locator.
    /// </summary>
    public FrameworkTestsView FindAndClickWebElement(By by, bool locate = false)
    {
        if (locate)
        {
            LocateAndClickWebElement(by);
        } else
        {
            ClickWebElement(by);
        }

        return this;
    }

    /// <summary>
    /// Finds a child web element of the specified type from the given parent and locator.
    /// </summary>
    public T FindChildWebElement<T>(
        WebControlBase parent,
        By by) where T : WebControlBase => parent.GetChildWebControl<T>(by);

    /// <summary>
    /// Finds a hidden web element of the specified type by the given locator and optional parent.
    /// </summary>
    public T FindHiddenWebElement<T>(
        By by,
        IWebElement? parent = null) where T : IWebControl => GetWebControl<T>(by, parent, failIfNotFound: false);

    /// <summary>
    /// Finds a web element of the specified type by the given locator and optional parent.
    /// </summary>
    public T FindWebElement<T>(
        By by,
        WebControlBase? parent = null,
        bool failIfNotFound = true) where T : WebControlBase => parent is null
        ? GetWebControl<T>(by, failIfNotFound: failIfNotFound)
        : GetWebControl<T>(by, parent, failIfNotFound: failIfNotFound);

    /// <summary>
    /// Finds a web element of the specified type using a JavaScript script.
    /// </summary>
    public T FindWebElementFromScript<T>(string script) where T : WebControlBase => SeleniumBaseInstance.ExecuteJavascript<T>(script);

    /// <summary>
    /// Finds a list of web elements of the specified type by the given locator and optional parent.
    /// </summary>
    public IList<T> FindWebElements<T>(
        By by,
        WebControlBase? parent = null) where T : WebControlBase => parent is not null
        ? GetWebControls<T>(by, parent)
        : GetWebControls<T>(by);

    /// <summary>
    /// Finds a web element of the specified type when it becomes visible, by the given locator and optional parent.
    /// </summary>
    public T FindWebElementWhenVisible<T>(
        By by,
        WebControlBase? parent = null,
        ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
        ApplicationTimeouts pollingInterval = ApplicationTimeouts.UltraFast) where T : WebControlBase => parent is not null
        ? GetWebControlWhenVisible<T>(by, parent, timeout, pollingInterval)
        : GetWebControlWhenVisible<T>(by, timeout, pollingInterval);

    /// <summary>
    /// Gets the current URL of the web page.
    /// </summary>
    public string GetCurrentUrl => SeleniumBaseInstance.WebDriver.Url;

    /// <summary>
    /// Gets the current window handle of the browser.
    /// </summary>
    public string GetCurrentWindowHandle => SeleniumBaseInstance.WebDriver.CurrentWindowHandle;

    /// <summary>
    /// Gets the data from a data table grid as a list of objects of the specified type.
    /// </summary>
    public IEnumerable<T> GetDataTableGridData<T>(DataTableGrid table) => table.GetDataTableGridData().ToListOfObjects<T>();

    /// <summary>
    /// Gets the value of a CSS property from a pseudo-element.
    /// </summary>
    public string GetPseudoElementPropertyValue(
        string locator,
        string pseudoElement,
        string property,
        WebControlBase? parent = null) => GetPropertyValueFromPseudoElement(locator, pseudoElement, property, parent);

    /// <summary>
    /// Gets a random web element of the specified type from the given locator and optional parent.
    /// </summary>
    public FrameworkTestsView GetRandomWebElement<T>(
        out T element,
        By by,
        WebControlBase? parent = null) where T : WebControlBase
    {
        element = (parent is not null
            ? GetWebControls<T>(by, parent)
            : GetWebControls<T>(by)).PickRandom();
        return this;
    }

    /// <summary>
    /// Gets a web element of the specified type from a JavaScript script.
    /// </summary>
    public FrameworkTestsView GetWebElementFromScript<T>(
        out T element,
        string script) where T : WebControlBase
    {
        element = SeleniumBaseInstance.ExecuteJavascript<T>(script);
        return this;
    }

    /// <summary>
    /// Gets a web element of the specified type by the given locator and optional parent.
    /// </summary>
    public FrameworkTestsView GetWebElement<T>(
        out T element,
        By by,
        WebControlBase? parent = null) where T : WebControlBase
    {
        element = parent is not null
            ? GetWebControl<T>(by, parent)
            : GetWebControl<T>(by);
        return this;
    }

    /// <summary>
    /// Gets a list of web elements of the specified type by the given locator and optional parent.
    /// </summary>
    public FrameworkTestsView GetWebElements<T>(
        out IList<T> element,
        By by,
        WebControlBase? parent = null) where T : WebControlBase
    {
        element = parent is not null
            ? GetWebControls<T>(by, parent)
            : GetWebControls<T>(by);
        return this;
    }

    /// <summary>
    /// Gets a web element of the specified type when it becomes visible, by the given locator and optional parent.
    /// </summary>
    public FrameworkTestsView GetWebElementWhenVisible<T>(
        out T element,
        By by,
        WebControlBase? parent = null) where T : WebControlBase
    {
        element = parent is not null
            ? GetWebControlWhenVisible<T>(by, parent)
            : GetWebControlWhenVisible<T>(by);
        return this;
    }

    /// <summary>
    /// Moves the mouse to the specified offset location.
    /// </summary>
    public FrameworkTestsView MoveTo(int offsetX, int offsetY)
    {
        SeleniumBaseInstance.MoveToLocation(offsetX, offsetY);
        return this;
    }

    /// <summary>
    /// Navigates to the specified URL and waits for the specified element to be visible.
    /// </summary>
    public FrameworkTestsView NavigateToUrl(
        string url,
        By by,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumShort,
        ApplicationTimeouts interval = ApplicationTimeouts.UltraFast)
    {
        NavigateToPage<FrameworkTestsView>(url);
        SeleniumBaseInstance.WaitFor(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by), timeout, interval);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Navigated to \"{url}\"");
        return CreatePage<FrameworkTestsView>();
    }

    /// <summary>
    /// Opens the specified available page in the current window.
    /// </summary>
    public FrameworkTestsView OpenAvailablePage(AvailablePageLinks link)
    {
        var by = link.Locator ?? throw new NotImplementedException($"A locator has not been implemented for the \"{link.RelativePath}\" page!");
        var directory = link.GetAvailablePageHtmlSourceFilePath();
        var uri = new Uri($"file://{directory}");

        SeleniumBaseInstance.NavigateToUri(uri);
        SeleniumBaseInstance.WaitFor(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by), MediumShortTimeout, UltraFastTimeout);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Navigated to \"{link.RelativePath}\"");
        return CreatePage<FrameworkTestsView>();
    }

    /// <summary>
    /// Opens the specified available page in a new browser tab.
    /// </summary>
    public FrameworkTestsView OpenAvailablePageInNewTab(AvailablePageLinks link)
    {
        var by = link.Locator ?? throw new NotImplementedException($"A locator has not been implemented for the \"{link.RelativePath}\" page!");
        var directory = link.GetAvailablePageHtmlSourceFilePath();
        var url = new Uri($"file://{directory}").AbsoluteUri;

        OpenLinkInNewTab(url);
        SeleniumBaseInstance.WaitFor(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by), MediumShortTimeout, UltraFastTimeout);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Opened \"{link.RelativePath}\" in a new tab");
        return this;
    }

    /// <summary>
    /// Opens the specified available page in a new browser window.
    /// </summary>
    public FrameworkTestsView OpenAvailablePageInNewWindow(AvailablePageLinks link)
    {
        var by = link.Locator ?? throw new NotImplementedException($"A locator has not been implemented for the \"{link.RelativePath}\" page!");
        var hyperlink = FindWebElement<Hyperlink>(By.CssSelector($"a[href*='{link.RelativePath}"));
        var waitFor = new Func<IWebDriver, bool>(_ => GetWebControls<ElementBase>(by).IsNotEmpty());

        SeleniumBaseInstance.WebDriver.SetBrowserWindowSize(false);
        hyperlink.OpenLinkInNewWindow();
        SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeout, UltraFastTimeout);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Opened link \"{link.RelativePath}\" in a new window");
        return this;
    }

    /// <summary>
    /// Opens the specified available page link by clicking on it.
    /// </summary>
    public FrameworkTestsView OpenAvailablePageLink(AvailablePageLinks link)
    {
        var by = By.CssSelector($"a[href*='{link.RelativePath}']");

        GetWebControl<Hyperlink>(by).ClickOnLink(true);
        SeleniumBaseInstance.WaitFor(ExpectedConditions.VisibilityOfAllElementsLocatedBy(link.Locator), MediumShortTimeout, UltraFastTimeout);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Opened link \"{link.RelativePath}\"");
        return CreatePage<FrameworkTestsView>();
    }

    /// <summary>
    /// Performs a drag and drop operation with the mouse and verifies the result.
    /// </summary>
    public FrameworkTestsView PerformDragAndDropWithMouse(SoftAssertions sa)
    {
        var toDrag = FindWebElement<ListItem>(By.CssSelector("li#rightitem-3"));
        var dragInto = FindWebElement<UnOrderedList>(By.CssSelector("ul#sortable1"));
        var leftItem = FindWebElement<ListItem>(By.CssSelector("li#leftitem-4"));
        var holdItem = new Actions(SeleniumBaseInstance.WebDriver).ClickAndHold(toDrag.WrappedElement).Build();
        var moveToSpecificItem = new Actions(SeleniumBaseInstance.WebDriver).MoveToElement(leftItem.WrappedElement).Build();
        var moveToOtherList = new Actions(SeleniumBaseInstance.WebDriver).MoveToElement(dragInto.WrappedElement).Build();
        var drop = new Actions(SeleniumBaseInstance.WebDriver).Release(dragInto.WrappedElement).Build();

        holdItem.Perform();
        moveToSpecificItem.Perform();
        moveToOtherList.Perform();

        var actual = FindWebElement<ElementBase>(By.CssSelector("#dragging_reports"))
            .InnerText;
        var expected = $"{ExpectedResults.NothingHappened.Description()}\\. (?:DragOut *)+";
        var result = $"the actual value \"{actual}\" was expected to contain \"DragOut\"";

        sa.ShouldMatchSpecifiedPattern(actual, expected, result);
        drop.Perform();
        return this;
    }

    /// <summary>
    /// Retrieves the current URL of the web page.
    /// </summary>
    public FrameworkTestsView RetrieveCurrentUrl(out string url)
    {
        url = GetWebPageUrl;
        return this;
    }

    /// <summary>
    /// Retrieves the current window handle of the browser.
    /// </summary>
    public FrameworkTestsView RetrieveCurrentWindowHandle(out string handle)
    {
        handle = SeleniumBaseInstance.WebDriver.CurrentWindowHandle;
        return this;
    }

    /// <summary>
    /// Retrieves the list of window handles for the browser.
    /// </summary>
    public FrameworkTestsView RetrieveListOfWindowHandles(out ICollection<string> handles)
    {
        handles = SeleniumBaseInstance.WebDriver.WindowHandles;
        return this;
    }

    /// <summary>
    /// Retrieves the title of the current web page.
    /// </summary>
    public FrameworkTestsView RetrieveWebPageTitle(out string title)
    {
        title = SeleniumBaseInstance.WebDriver.Title;
        return this;
    }

    /// <summary>
    /// Sends a keyboard shortcut to the specified web control element.
    /// </summary>
    public FrameworkTestsView SendKeyboardShortcut(WebControlBase element, string key, string value)
    {
        if (key.Equals(Keys.Alt))
        {
            element.SendKeyboardShortcut(value);
        }

        return this;
    }

    /// <summary>
    /// Switches to the specified frame by name.
    /// </summary>
    public FrameworkTestsView SwitchToFrame(string name)
    {
        SeleniumBaseInstance.WebDriver.SwitchTo().Frame(name);
        return this;
    }

    /// <summary>
    /// Switches to the specified frame by web control.
    /// </summary>
    public FrameworkTestsView SwitchToFrame(WebControlBase frame)
    {
        SeleniumBaseInstance.WebDriver.SwitchTo().Frame(frame.WrappedElement);
        return this;
    }

    /// <summary>
    /// Switches to the next frame by name.
    /// </summary>
    public FrameworkTestsView SwitchToNextFrame(string name)
    {
        SeleniumBaseInstance.WebDriver.SwitchTo().DefaultContent().SwitchTo().Frame(name);
        return this;
    }

    /// <summary>
    /// Triggers a JavaScript alert with the specified value or a random phrase.
    /// </summary>
    public void TriggerJavascriptAlert(string? value = null)
    {
        value ??= RandomPhrases.GenerateLoremPhrase();
        SeleniumBaseInstance.WebDriver.ExecuteScript($"alert('{value}');");
    }

    /// <summary>
    /// Verifies that the specified action does not throw an exception.
    /// </summary>
    public FrameworkTestsView VerifyTestActionsDoesNotThrow(SoftAssertions sa, Action action, string? assertion = null)
    {
        sa.ShouldNotThrowException(action, assertion);
        return this;
    }

    /// <summary>
    /// Verifies that the specified action throws an exception of the specified type.
    /// </summary>
    public FrameworkTestsView VerifyTestActionsThrows<TException>(
        SoftAssertions sa,
        Action action,
        string? assertion = null) where TException : Exception
    {
        sa.ShouldThrowException<TException>(action, assertion);
        return this;
    }

    /// <summary>
    /// Verifies the background color of the specified web control element.
    /// </summary>
    public FrameworkTestsView VerifyBackgroundColor(SoftAssertions sa, WebControlBase el, Color color)
    {
        var hexValue = $"#{color.R:x2}{color.G:x2}{color.B:x2}";
        var rgbValue = $"rgb({color.R}, {color.G}, {color.B})";
        var rgbaValue = $"rgba({color.R}, {color.G}, {color.B}, 1)";
        var actual = el.CssValue("background-color");
        var expected = new List<string> { hexValue, rgbValue, rgbaValue };

        sa.ShouldContainEquivalentOf(expected, actual);
        return this;
    }

    /// <summary>
    /// Verifies that the color of the specified element matches the expected color within a timeout.
    /// </summary>
    public FrameworkTestsView VerifyElementColorToBe(
        SoftAssertions sa,
        WebControlBase element,
        Color color,
        ApplicationTimeouts frequency = ApplicationTimeouts.Fast,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        string errMessage = "element color {0} was not located before the timeout")
    {
        try
        {
            var delay = frequency.TimeoutToInt();
            var maxTimeout = timeout.TimeoutToInt();

            TaskEx.WaitFor(Task, delay, maxTimeout).AsTaskResultAsync();
        } catch (Exception)
        {
            sa.AssertTestException(errMessage.FormatWith(nameof(color)), true);
        }
        return this;
        bool Task()
        {
            var rgb = $"rgb({color.R}, {color.G}, {color.B})";
            var rgba = $"rgba({color.R}, {color.G}, {color.B}, 1)";
            var value = element.CssValue("background-color");

            return value.Equals(rgb) || value.Equals(rgba);
        }
    }

    /// <summary>
    /// Verifies that the specified coordinates match the expected values within a tolerance.
    /// </summary>
    public FrameworkTestsView VerifyFuzzyPositionMatching(
        SoftAssertions sa,
        int expectedX,
        int expectedY,
        string locationTuple,
        ApplicationTimeouts frequency = ApplicationTimeouts.Fast,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        string errMessage = "Coordinate matching was not within tolerance")
    {
        try
        {
            var delay = frequency.TimeoutToInt();
            var maxTimeout = timeout.TimeoutToInt();

            TaskEx.WaitFor(Task, delay, maxTimeout).AsTaskResultAsync();
        } catch (Exception)
        {
            sa.AssertTestException(errMessage, true);
        }
        return this;
        bool Task()
        {
            const int allowedDeviation = 5;
            var splitString = locationTuple.Split(',');
            var gotX = int.Parse(splitString[0].Trim());
            var gotY = int.Parse(splitString[1].Trim());

            // Everything within 5 pixels range is OK
            return Math.Abs(expectedX - gotX) < allowedDeviation && Math.Abs(expectedY - gotY) < allowedDeviation;
        }
    }

    /// <summary>
    /// Verifies that the coordinates of the specified element match the expected values within a tolerance.
    /// </summary>
    public FrameworkTestsView VerifyMatchingCoordinates(
        SoftAssertions sa,
        WebControlActions element,
        int x,
        int y,
        ApplicationTimeouts frequency = ApplicationTimeouts.Fast,
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        string errMessage = "Coordinate matching was not within tolerance")
    {
        try
        {
            var delay = frequency.TimeoutToInt();
            var maxTimeout = timeout.TimeoutToInt();

            TaskEx.WaitFor(Task, delay, maxTimeout).AsTaskResultAsync();
        } catch (Exception)
        {
            sa.AssertTestException(errMessage, true);
        }
        return this;
        bool Task()
        {
            const int allowedDeviation = 5;
            var splitString = element.Text.Split(',');
            int gotX = Convert.ToInt16(Math.Round(Convert.ToDouble(splitString[0].Trim(), CultureInfo.InvariantCulture)));
            int gotY = Convert.ToInt16(Math.Round(Convert.ToDouble(splitString[1].Trim(), CultureInfo.InvariantCulture)));
            return Math.Abs(x - gotX) < allowedDeviation && Math.Abs(y - gotY) < allowedDeviation;
        }
    }

    /// <summary>
    /// Waits for the specified condition to be true within the given timeout and interval.
    /// </summary>
    public FrameworkTestsView WaitForThisCondition(
        Func<IWebDriver, bool> condition,
        ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
        ApplicationTimeouts interval = ApplicationTimeouts.Short)
    {
        SeleniumBaseInstance.WaitFor(condition, timeout, interval);
        return this;
    }
}