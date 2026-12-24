namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// Provides expected condition delegates for use with Selenium WebDriver waits.
/// </summary>
public static class ExpectedConditions
{
    /// <summary>
    /// An expectation for checking the Alert State.
    /// </summary>
    /// <param name="state">A value indicating whether an alert should be displayed in order to meet this condition.</param>
    /// <returns><see langword="true"/> alert is in correct state present or not present; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> AlertState(bool state) => d =>
    {
        try
        {
            d.SwitchTo().Alert();
            return state.Equals(true);
        } catch (NoAlertPresentException)
        {
            return state.Equals(false);
        }
    };

    /// <summary>
    /// An expectation that when defined, Angular has finished loading.
    /// </summary>
    /// <returns><see cref="bool"/>(<see langword="true"/>)</returns>
    public static Func<IWebDriver, bool> AngularHasFinishedLoading() => d =>
    {
        var jsExec = d.GetJavascriptExecutor();
        var notDefined = jsExec.ExecuteAsyncScript(ClientSideScripts.TestForAngular)!.Equals(0);

        return notDefined || (bool)jsExec.ExecuteAsyncScript(ClientSideScripts.AngularHasFinished)!;
    };

    /// <summary>
    /// An expectation that a web element is both displayed and enabled.
    /// </summary>
    /// <remarks>The <see cref="P:OpenQA.Selenium.IWebElement.Enabled" /> property will generally
    /// returns <see langword="true" /> for everything except explicitly disabled input elements.</remarks>
    /// <param name="control">The web control to check.</param>
    /// <returns><see cref="bool"/></returns>
    /// <exception cref="T:OpenQA.Selenium.StaleElementReferenceException">Thrown when the target element is no longer valid in the document DOM.</exception>
    public static Func<IWebDriver, bool> ControlIsClickAble(WebControlBase control) => ElementIsClickAble(control.WrappedElement);

    /// <summary>
    /// An expectation for checking that an element is present on the DOM of a page. This does not necessarily mean that the element is visible.
    /// </summary>
    /// <param name="seleniumBase">The automation base instance.</param>
    /// <param name="by">The locator used to find the element.</param>
    /// <returns>The <see cref="IWebElement"/> once it is located.</returns>
    public static Func<IWebDriver, bool> ElementExists(
        SeleniumBase seleniumBase,
        By by) => d => d.GetWebElements(seleniumBase, by).Any();

    /// <summary>
    /// An expectation for checking that an element is present on the DOM of a page. This does not necessarily mean that the element is visible.
    /// </summary>
    /// <param name="seleniumBase">The automation base instance.</param>
    /// <param name="by">The locator used to find the element.</param>
    /// <param name="parent">The parent web control.</param>
    /// <returns>The <see cref="IWebElement"/> once it is located.</returns>
    public static Func<IWebDriver, bool> ElementExists(
        SeleniumBase seleniumBase,
        By by,
        IWebControl parent) => ElementExists(seleniumBase, by, parent.WrappedElement);

    /// <summary>
    /// An expectation for checking that an element is present on the DOM of a page. This does not necessarily mean that the element is visible.
    /// </summary>
    /// <param name="seleniumBase">The automation base instance.</param>
    /// <param name="by">The locator used to find the element.</param>
    /// <param name="parent">The parent web element.</param>
    /// <returns>The <see cref="IWebElement"/> once it is located.</returns>
    public static Func<IWebDriver, bool> ElementExists(
        SeleniumBase seleniumBase,
        By by,
        IWebElement parent) => _ => parent.GetWebElements(seleniumBase, by).Any();

    /// <summary>
    /// An expectation for checking an element is visible and enabled such that you can click it.
    /// </summary>
    /// <param name="element">The web control to check.</param>
    /// <returns>The <see cref="IWebElement"/> once it is clickable (visible and enabled).</returns>
    public static Func<IWebDriver, bool> ElementIsClickAble(WebControlBase element) => ElementIsClickAble(element.WrappedElement);

    /// <summary>
    /// An expectation for checking an element is visible and enabled such that you can click it.
    /// </summary>
    /// <param name="element">The web element to check.</param>
    /// <returns><see langword="true"/> if clickable; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> ElementIsClickAble(IWebElement element) => _ =>
    {
        try
        {
            return element is { Displayed: true, Enabled: true };
        } catch (NoSuchElementException)
        {
            return false;
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// An expectation for checking that this element is both displayed and enabled, thus the element can be clicked.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns>The <see cref="IWebElement"/> once it is located and clickable (visible and enabled).</returns>
    /// <exception cref="NoSuchElementException"></exception>
    public static Func<IWebDriver, bool> ElementIsEnabled(By locator) => driver =>
    {
        var element = ElementIfVisible(driver.GetElement(locator));
        return true switch
        {
            { } when element is { Enabled: true } => true,
            _ => throw new NoSuchElementException($"No elements found matching the \"{locator.Criteria}\" locator!"),
        };
    };

    /// <summary>
    /// An expectation for checking if the given element is selected.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns><see langword="true"/> given element is selected.; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> ElementIsSelected(By locator) => ElementSelectionStateToBe(locator, true);

    /// <summary>
    /// An expectation for checking if the given element is selected.
    /// </summary>
    /// <param name="element">The web control to check.</param>
    /// <returns><see langword="true"/> given element is selected.; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> ElementIsSelected(IWebControl element) => ElementIsSelected(element.WrappedElement);

    /// <summary>
    /// An expectation for checking if the given element is selected.
    /// </summary>
    /// <param name="element">The web element to check.</param>
    /// <returns><see langword="true"/> given element is selected.; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> ElementIsSelected(IWebElement element) => ElementSelectionStateToBe(element, true);

    /// <summary>
    /// An expectation for checking that an element is present on the DOM of a page and visible. Visibility means that the element is not only displayed but also has a height and width that is greater than 0.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns>The <see cref="IWebElement"/> once it is located and visible.</returns>
    public static Func<IWebDriver, IWebElement> ElementIsVisible(By locator) => d =>
    {
        try
        {
            var element = d.FindElements(locator).FirstOrDefault();
            return element is not null ? ElementIfVisible(element) : null;
        } catch (NoSuchElementException)
        {
            return null;
        } catch (StaleElementReferenceException)
        {
            return null;
        }
    };

    /// <summary>
    /// An expectation for checking that an element is present on the DOM of a page and visible. Visibility means that the element is not only displayed but also has a height and width that is greater than 0.
    /// </summary>
    /// <param name="seleniumBase">The automation base instance.</param>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns>The <see cref="bool"/> once located and visible.</returns> 
    public static Func<IWebDriver, bool> ElementIsVisibleBy(
        SeleniumBase seleniumBase,
        By locator) => d =>
    {
        var elements = d.GetWebElements(seleniumBase, locator);
        return elements.Count > 0 && elements.First().Displayed;
    };

    /// <summary>
    /// An expectation for checking that a child element is present on the DOM of a page and visible. Visibility means that the element is not only displayed but also has a height and width that is greater than 0.
    /// </summary>
    /// <param name="seleniumBase">The automation base instance.</param>
    /// <param name="locator">The locator used to find the element.</param>
    /// <param name="parent">The parent web element.</param>
    /// <returns>The <see cref="bool"/> once located and visible.</returns>
    public static Func<IWebDriver, bool> ElementIsVisibleBy(
        SeleniumBase seleniumBase,
        By locator,
        IWebElement parent) => _ => parent.GetWebElements(seleniumBase, locator).Any(e => e.Displayed);

    /// <summary>
    /// An expectation for checking that a child element is present on the DOM of a page and visible. Visibility means that the element is not only displayed but also has a height and width that is greater than 0.
    /// </summary>
    /// <param name="seleniumBase">The automation base instance.</param>
    /// <param name="locator">The locator used to find the element.</param>
    /// <param name="parent">The parent web control.</param>
    /// <returns>The <see cref="bool"/> once located and visible.</returns>
    public static Func<IWebDriver, bool> ElementIsVisibleBy(
        SeleniumBase seleniumBase,
        By locator,
        WebControlBase parent) => ElementIsVisibleBy(seleniumBase, locator, parent.WrappedElement);

    /// <summary>
    /// An expectation for checking if the given element is in correct state.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <param name="selected">selected or not selected</param>
    /// <returns><see langword="true"/> given element is in correct state.; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> ElementSelectionStateToBe(
        By locator,
        bool selected) => d =>
    {
        try
        {
            return d.FindElements(locator).First().Selected.Equals(selected);
        } catch (NoSuchElementException)
        {
            return false;
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// An expectation for checking if the given element is in correct state.
    /// </summary>
    /// <param name="control">The web control to check.</param>
    /// <param name="selected">selected or not selected</param>
    /// <returns><see langword="true"/> given element is in correct state.; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> ElementSelectionStateToBe(IWebControl control, bool selected) => ElementSelectionStateToBe(control.WrappedElement, selected);

    /// <summary>
    /// An expectation for checking if the given element is in correct state.
    /// </summary>
    /// <param name="element">The web element to check.</param>
    /// <param name="selected">selected or not selected</param>
    /// <returns><see langword="true"/> given element is in correct state.; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> ElementSelectionStateToBe(
        IWebElement element,
        bool selected) => _ => element.Selected.Equals(selected);

    /// <summary>
    /// An expectation for checking an element is both visible and enabled such that it can be clicked.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns>The <see cref="IWebElement"/> once it is located and clickable (visible and enabled).</returns>
    public static Func<IWebDriver, IWebElement> ElementToBeClickAble(By locator) => driver =>
    {
        try
        {
            var element = ElementIfVisible(driver.GetElements(locator).First());
            return true switch
            {
                { } when element is { Displayed: true, Enabled: true } => element,
                _ => null
            };
        } catch (NoSuchElementException)
        {
            return null;
        } catch (StaleElementReferenceException)
        {
            return null;
        }
    };

    /// <summary>
    /// An expectation for checking an element is visible and enabled such that you can click it.
    /// </summary>
    /// <param name="control">The web control to check.</param>
    /// <returns>The <see cref="IWebElement"/> once it is clickable (visible and enabled).</returns>
    public static Func<IWebDriver, IWebElement> ElementToBeClickAble(WebControlBase control) => ElementToBeClickAble(control.WrappedElement);

    /// <summary>
    /// An expectation for checking an element is visible and enabled such that you can click it.
    /// </summary>
    /// <param name="element">The web element to check.</param>
    /// <returns>The <see cref="IWebElement"/> once it is clickable (visible and enabled).</returns>
    public static Func<IWebDriver, IWebElement> ElementToBeClickAble(IWebElement element) => _ =>
    {
        try
        {
            return true switch
            {
                { } when element is { Displayed: true, Enabled: true } => element,
                _ => null
            };
        } catch (StaleElementReferenceException)
        {
            return null;
        }
    };

    /// <summary>
    /// An expectation for checking whether the given frame is available to switch to. If the frame is available it switches the given driver to the specified frame.
    /// </summary>
    /// <param name="locator">Locator for the Frame</param>
    /// <returns><see cref="IWebElement"/></returns>
    public static Func<IWebDriver, IWebDriver> FrameToBeAvailableAndSwitchToIt(By locator) => d =>
    {
        try
        {
            var frame = d.GetWebElement(locator);
            return d.SwitchTo().Frame(frame);
        } catch (NoSuchElementException)
        {
            return null;
        } catch (NoSuchFrameException)
        {
            return null;
        }
    };

    /// <summary>
    /// An expectation for checking whether the given frame is available to switch to. If the frame is available it switches the given driver to the specified frame.
    /// </summary>
    /// <param name="locator">Used to find the frame (id or name)</param>
    /// <returns><see cref="IWebDriver"/></returns>
    public static Func<IWebDriver, IWebDriver> FrameToBeAvailableAndSwitchToIt(string locator) => d =>
    {
        try
        {
            return d.SwitchTo().Frame(locator);
        } catch (NoSuchFrameException)
        {
            return null;
        }
    };

    /// <summary>
    /// An expectation for checking that an element is either invisible or not present on the DOM.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns><see langword="true"/> if the element is not displayed; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> InvisibilityOfElementLocated(By locator) => d =>
    {
        try
        {
            var elements = d.GetElements(locator);
            return !elements.IsNotEmpty() || !elements.Any(x => x.Displayed);
        } catch (NoSuchElementException)
        {
            // Returns true because the element is not present in DOM. The
            // try block checks if the element is present but is invisible.
            return true;
        } catch (StaleElementReferenceException)
        {
            // Returns true because stale element reference implies that element
            // is no longer visible.
            return true;
        }
    };

    /// <summary>
    /// An expectation for checking that an element with text is either invisible or not present on the DOM.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <param name="text">Text of the element</param>
    /// <returns><see langword="true"/> if the element is not displayed; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> InvisibilityOfElementWithText(By locator, string text) => d =>
    {
        try
        {
            var elementText = d
                .GetElements(locator)
                .FirstOrDefault(e => e.Text.Equals(text))?
                .Text;

            return true switch
            {
                { } when elementText.IsNullOrEmpty() => true,
                _ => elementText.DoesNotHaveValue(text)
            };
        } catch (NoSuchElementException)
        {
            // Returns true because the element with text is not present in DOM. The
            // try block checks if the element is present but is invisible.
            return true;
        } catch (StaleElementReferenceException)
        {
            // Returns true because stale element reference implies that element
            // is no longer visible.
            return true;
        }
    };

    /// <summary>
    /// An expectation for checking that all elements present on the web page that match the locator.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns>The list of <see cref="IWebElement"/> once it is located.</returns>
    public static Func<IWebDriver, IEnumerable<IWebElement>> PresenceOfAllElementsLocatedBy(By locator) => d =>
    {
        try
        {
            return [.. d.FindElements(locator).Where(e => e is { Displayed: true })];
        } catch (StaleElementReferenceException)
        {
            return null;
        }
    };

    /// <summary>
    /// Wait until an element located by [locator] is no longer attached to the DOM.
    /// </summary>
    /// <param name="seleniumBase">The automation base instance.</param>
    /// <param name="locator">The element.</param>
    /// <returns><see langword="false"/> is the element still attached to the DOM; otherwise, <see langword="true"/>.</returns>
    public static Func<IWebDriver, bool> StalenessOf(
        SeleniumBase seleniumBase,
        By locator) => d =>
    {
        try
        {
            var elements = d.GetWebElements(seleniumBase, locator);

            return elements.IsEmpty() || !elements.First().Displayed;
        } catch (NoSuchElementException)
        {
            return true;
        } catch (StaleElementReferenceException)
        {
            return true;
        }
    };

    /// <summary>
    /// Wait until an element is no longer attached to the DOM.
    /// </summary>
    /// <param name="element">The web control to check.</param>
    /// <returns><see langword="false"/> is the element is still attached to the DOM; otherwise, <see langword="true"/>.</returns>
    public static Func<IWebDriver, bool> StalenessOf(IWebControl element) => StalenessOf(element.WrappedElement);

    /// <summary>
    /// Wait until an element is no longer attached to the DOM.
    /// </summary>
    /// <param name="element">The web element to check.</param>
    /// <returns><see langword="false"/> is the element is still attached to the DOM; otherwise, <see langword="true"/>.</returns>
    public static Func<IWebDriver, bool> StalenessOf(IWebElement element) => _ =>
    {
        try
        {
            // Calling any method forces a staleness check
            return element is not { Enabled: true };
        } catch (StaleElementReferenceException)
        {
            return true;
        }
    };

    /// <summary>
    /// An expectation for checking if the given text is present in the specified element.
    /// </summary>
    /// <param name="element">The WebElement</param>
    /// <param name="text">Text to be present in the element</param>
    /// <returns><see langword="true"/> once the element contains the given text; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> TextToBePresentInElement(
        IWebControl element,
        string text) => TextToBePresentInElement(element.WrappedElement, text);

    /// <summary>
    /// An expectation for checking if the given text is present in the specified element.
    /// </summary>
    /// <param name="element">The WebElement</param>
    /// <param name="text">Text to be present in the element</param>
    /// <returns><see langword="true"/> once the element contains the given text; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> TextToBePresentInElement(
        IWebElement element,
        string text) => _ =>
    {
        try
        {
            return element.Text.HasValue(text);
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// An expectation for checking if the given text is present in the element that matches the given locator.
    /// </summary>
    /// <param name="seleniumBase">The automation base instance.</param>
    /// <param name="locator">The locator used to find the element.</param>
    /// <param name="value">Text to be present in the element</param>
    /// <returns><see langword="true"/> once the element contains the given text; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> TextToBePresentInElementLocatedBy(
        SeleniumBase seleniumBase,
        By locator,
        string value) => _ =>
    {
        try
        {
            return seleniumBase.GetElements<ElementBase>(locator).FirstOrDefault(e => e.Text.HasValue(value)) is not null;
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// An expectation for checking if the given text is present in the specified elements value attribute.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <param name="text">Text to be present in the element</param>
    /// <returns><see langword="true"/> once the element contains the given text; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> TextToBePresentInElementValue(
        By locator,
        string text) => driver =>
    {
        try
        {
            return driver
                .GetElements(locator)
                .FirstOrDefault(e => e.GetDomAttribute("value").HasValue(text)) is not null;
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// An expectation for checking if the given text is present in the specified elements value attribute.
    /// </summary>
    /// <param name="element">The WebElement</param>
    /// <param name="value">Text to be present in the element</param>
    /// <returns><see langword="true"/> once the element contains the given text; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> TextToBePresentInElementValue(
        IWebElement element,
        string value) => _ =>
    {
        try
        {
            return element.GetDomAttribute("value").HasValue(value);
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// An expectation for checking that the title of a page contains a case-insensitive substring.
    /// </summary>
    /// <param name="value">The fragment of title expected.</param>
    /// <returns><see langword="true"/> when the title matches; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> TitleContains(string value) => driver => driver.Title.Contains(value, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// An expectation for checking that the title of a page is a case-sensitive string.
    /// </summary>
    /// <param name="title">The expected title.</param>
    /// <returns><see langword="true"/> when the title matches; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> TitleIs(string title) => d => title.Equals(d.Title);

    /// <summary>
    /// An expectation for the URL of the current page to be a specific URL fragment.
    /// </summary>
    /// <param name="fraction">The fraction of the url that the page should be on.</param>
    /// <returns><see langword="true"/> when the URL contains the text; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> UrlContains(string fraction) => d => d.Url.ToLowerInvariant().HasValue(fraction.ToLowerInvariant());

    /// <summary>
    /// An expectation for the URL of the current page to match a regular expression.
    /// </summary>
    /// <param name="pattern">The regular expression that the URL should match.</param>
    /// <returns><see langword="true"/> if the URL matches the specified regular expression; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> UrlMatches(string pattern) => d => GeneralExtensions
        .RegExGenerator(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase)
        .IsMatch(d.Url);

    /// <summary>
    /// An expectation for the URL of the current page to be a specific URL.
    /// </summary>
    /// <param name="url">The URL that the page should be on.</param>
    /// <returns><see cref="bool"/><see langword="true"/> when the URL is what it should be; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> UrlToBe(string url) => driver => driver.Url.ToLowerInvariant().Equals(url.ToLowerInvariant());

    /// <summary>
    /// An expectation for checking that all the <paramref name="elements"/> in the collection are visible. Visibility means that the elements are displayed as well as having a height and width that is greater than 0.
    /// </summary>
    /// <remarks>
    /// Returns <see langword="true"/> if all elements are visible; otherwise, <see langword="false"/>
    /// </remarks>
    /// <param name="elements">List of WebElements.</param>
    /// <returns><see cref="bool"/><see langword="true"/> when the URL is what it should be; otherwise, <see langword="false"/>.</returns>
    public static Func<IWebDriver, bool> VisibilityOfAllElements(IList<IWebElement> elements) => _ =>
    {
        try
        {
            return elements.All(element => element.Displayed);
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// An expectation for checking that all elements present on the web page that match the specified locator are visible. Visibility means that the elements are displayed as well as having a height and width that is greater than 0.
    /// </summary>
    /// <remarks>
    /// Returns <see langword="true"/> if all elements are visible; otherwise, <see langword="false"/>
    /// </remarks>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns><see cref="bool"/></returns>
    public static Func<IWebDriver, bool> VisibilityOfAllElementsLocatedBy(By locator) => driver =>
    {
        try
        {
            return driver.GetElements(locator, e => e is { Displayed: true }).ToList().IsNotEmpty();
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// An expectation for checking that this web control is both displayed and enabled, thus the element can be clicked.
    /// </summary>
    /// <param name="locator">The locator used to find the element.</param>
    /// <returns><see cref="bool"/></returns>
    public static Func<SeleniumBase, bool> WebControlIsEnabled(By locator) => automationBase =>
    {
        try
        {
            var element = WebControlIfVisible(automationBase.GetElements<WebControlBase>(locator).FirstOrDefault());

            return element is { Displayed: true, Enabled: true };
        } catch (NoSuchElementException)
        {
            return false;
        } catch (StaleElementReferenceException)
        {
            return false;
        }
    };

    /// <summary>
    /// Gets a value indicating whether this element is displayed.
    /// </summary>
    /// <remarks>The <see cref="P:OpenQA.Selenium.IWebElement.Displayed" /> property avoids the problem.</remarks>
    /// <param name="element">The web element to check.</param>
    /// <returns>The element if visible; otherwise, null.</returns>
    static IWebElement ElementIfVisible(IWebElement element) => element.Displayed ? element : null;

    /// <summary>
    /// Gets a value indicating whether this web control element is displayed.
    /// </summary>
    /// <remarks>The <see cref="P:OpenQA.Selenium.IWebElement.Displayed" /> property avoids the problem.</remarks>
    /// <param name="element">The web control to check.</param>
    /// <returns>The web control if visible; otherwise, null.</returns>
    static WebControlBase WebControlIfVisible(WebControlBase element) => element.Displayed ? element : null;
}

