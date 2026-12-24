using OpenQA.Selenium.Interactions.Internal;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using ExpectedConditions = Upmc.Automation.Selenium.Extensions.ExpectedConditions;

namespace Upmc.Automation.Selenium.WebControls;

/// <summary>
/// web control base class
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBase"></param>
public abstract class WebControlBase(IWebElement mappedElement, SeleniumBase seleniumBase) : IWebControl, ILocatable, IWrapsElement
{
    /// <summary>
    /// extended timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts ExtendedTimeoutMs => SeleniumBaseInstance.ExtendedTimeout;
    /// <summary>
    /// fast timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts FastTimeoutMs => SeleniumBaseInstance.FastTimeout;
    /// <summary>
    /// intermediate timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts IntermediateTimeoutMs => SeleniumBaseInstance.IntermediateTimeout;
    /// <summary>
    /// long timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts LongTimeoutMs => SeleniumBaseInstance.LongTimeout;
    /// <summary>
    /// medium fast timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts MediumFastTimeMs => SeleniumBaseInstance.MediumFastTimeout;
    /// <summary>
    /// medium short timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts MediumShortTimeoutMs => SeleniumBaseInstance.MediumShortTimeout;
    /// <summary>
    /// medium timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts MediumTimeoutMs => SeleniumBaseInstance.MediumTimeout;
    /// <summary>
    /// page load timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts PageLoadTimeoutMs => SeleniumBaseInstance.PageLoadTimeout;
    /// <summary>
    /// quick timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts QuickTimeoutMs => SeleniumBaseInstance.QuickTimeout;
    /// <summary>
    /// short timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts ShortTimeoutMs => SeleniumBaseInstance.ShortTimeout;
    /// <summary>
    /// super fast timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts SuperFastTimeoutMs => SeleniumBaseInstance.SuperFastTimeout;
    /// <summary>
    /// super short timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts SuperShortTimeoutMs => SeleniumBaseInstance.SuperShortTimeout;
    /// <summary>
    /// ultra fast timeout in milliseconds
    /// </summary>
    protected ApplicationTimeouts UltraFastTimeoutMs => SeleniumBaseInstance.UltraFastTimeout;

    /// <summary>
    /// attributes of the element
    /// </summary>
    /// <param name="attributeName"></param>
    /// <returns></returns>
    public string Attribute(string attributeName) => MappedElement.GetAttribute(attributeName);

    /// <summary>
    /// attribute value of the element
    /// </summary>
    /// <param name="attributeName"></param>
    /// <returns></returns>
    public string AttributeValue(string attributeName) => MappedElement.GetAttribute(attributeName);

    /// <summary>
    /// Wrapper for current instance of the AutomationBase
    /// </summary>
    public SeleniumBase SeleniumBaseInstance => seleniumBase;

    /// <summary>
    /// Wrapper to quickly determine if CSS display property has set ab element as blocked
    /// </summary>
    public bool Blocked => Style.ContainsValue("display: block;");

    /// <summary>
    /// Returns the text of the td element
    /// </summary>
    public string CellValue => GeneralExtensions.RegExGenerator(@"(?:\r|\n|\t|▼)").Replace(Text, "");

    /// <summary>
    /// Returns the child element of the current element as identified by type and locator
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="by"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    /// <exception cref="WebDriverException"></exception>
    public T ChildElement<T>(By by = null, int index = 0)
    {
        var typeName = typeof(T).Name;

        return typeName switch
        {
            nameof(Button) => GetChildWebControl<T>(by ?? By.TagName("button"), index),
            nameof(Checkbox) => GetChildWebControl<T>(by ?? By.CssSelector("input[type=checkbox]:not([type=hidden])"), index),
            nameof(Divider) => GetChildWebControl<T>(by, index),
            nameof(Hyperlink) => GetChildWebControl<T>(by ?? By.TagName("a"), index),
            nameof(MultiSelect) => GetChildWebControl<T>(by ?? By.CssSelector("select:not([type=hidden])"), index),
            nameof(NgRow) => GetChildWebControl<T>(by ?? By.CssSelector("tbody > tr:not([hidden])"), index),
            nameof(NgTable) => GetChildWebControl<T>(by ?? By.TagName("table"), index),
            nameof(RadioButton) => GetChildWebControl<T>(by ?? By.CssSelector("input[type=radio]"), index),
            nameof(SingleSelectList) => GetChildWebControl<T>(by ?? By.CssSelector("select:not([type=hidden])"), index),
            nameof(Span) => GetChildWebControl<T>(by ?? By.TagName("span"), index),
            nameof(Table) => GetChildWebControl<T>(by ?? By.TagName("table"), index),
            nameof(TextBox) => GetChildWebControl<T>(by ?? By.CssSelector("input:not([type=hidden]):nth-of-type(2)"), index),
            _ => by is null
                ? throw new WebDriverException($"Unable to locate child control of type '{typeName}' because the the element selector is null!")
                : GetChildWebControl<T>(by, index)
        };
    }

    /// <summary>
    /// Determines the existence of a child element of the current element
    /// </summary>
    /// <param name="by"></param>
    /// <returns></returns>
    public bool ChildElementExists(By by) => WrappedElement.GetWebElements(SeleniumBaseInstance, by).Count > 0;

    /// <summary>
    /// Returns the HTML class attribute used to point to the class name in a style sheet of the mapped element
    /// </summary>
    public string ClassAttribute => DomAttribute("class");

    /// <summary>
    /// Gets the coordinates identifying the location of this element
    /// </summary>
    public ICoordinates Coordinates => Locatable.Coordinates;

    /// <summary>
    /// Gets the value of a CSS property of this element.
    /// </summary>
    /// <param name="propertyName"></param>
    /// <returns><see cref="string"/></returns>
    public string CssValue(string propertyName) => WrappedElement.GetCssValue(propertyName);

    /// <summary>
    /// Returns a <see cref="bool">boolean</see>/> value indicating whether the current element is displayed.
    /// </summary>
    /// <remarks>The <see cref="P:OpenQA.Selenium.IWebElement.Displayed" /> property avoids the problem
    /// of having to parse an element's "style" attribute to determine
    /// visibility of an element.</remarks>
    /// <exception cref="T:OpenQA.Selenium.StaleElementReferenceException">Thrown when the target element is no longer valid in the document DOM.</exception>
    public bool Displayed => MappedElement.Displayed;

    /// <summary> Gets the value of a declared HTML attribute of this element. </summary>
    /// <param name="attributeName">The name of the HTML attribute to get the value of.</param>
    /// <returns>The HTML attribute's current value. Returns a <see langword="null" /> if the
    /// value is not set or the declared attribute does not exist.</returns>
    public string DomAttribute(string attributeName) => WrappedElement.GetDomAttribute(attributeName);

    /// <summary>
    /// Gets the value of a JavaScript property of this element.
    /// </summary>
    /// <param name="propertyName">The name of the JavaScript property to get the value of.</param>
    /// <returns> The JavaScript property's current value. Returns a <see langword="null" /> if the
    /// value is not set or the property does not exist. </returns>
    public string DomProperty(string propertyName) => WrappedElement.GetDomProperty(propertyName);

    /// <summary>
    /// Use Javascript to determine if an element is interactive
    /// </summary>
    /// <returns><see cref="bool"/></returns>
    public bool ElementIsInteractive() => ExecuteJavascriptOnElement<bool>(ClientSideScripts.ElementIsInteractive);

    /// <summary>
    /// Submit Javascript to check whether mapped element is visible in the viewport
    /// </summary>
    /// <returns><see cref="bool"/></returns>
    public bool ElementIsVisibleInViewport() => WebDriver.ExecuteJavascript<bool>(ClientSideScripts.VisibleInViewport, WrappedElement);

    /// <summary>
    /// Returns a <see cref="bool">boolean</see>/> value indicating whether the current element is enabled.
    /// </summary>
    /// <remarks>The <see cref="P:OpenQA.Selenium.IWebElement.Enabled" /> property will generally
    /// return <see langword="true" /> for everything except explicitly disabled input elements.</remarks>
    /// <exception cref="T:OpenQA.Selenium.StaleElementReferenceException">Thrown when the target element is no longer valid in the document DOM.</exception>
    public bool Enabled => MappedElement.Enabled;

    /// <summary>
    /// Executes JavaScript in the context of the currently selected frame or window.
    /// </summary>
    /// <param name="script"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public object ExecuteJavascriptOnElement(string script)
    {
        try
        {
            return WebDriver.ExecuteJavascript(script, WrappedElement);
        } catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    /// <summary>
    /// Executes JavaScript in the context of the currently selected frame or window.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="script"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public T ExecuteJavascriptOnElement<T>(string script)
    {
        try
        {
            return ExecuteJavascript<T>(script, WrappedElement);
        } catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    /// <summary>
    /// Executes JavaScript in the context of the currently selected shadow root.
    /// </summary>
    /// <param name="script"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchShadowRootException">Exception that is thrown when a shadow root is not found.</exception>
    public ISearchContext ExecuteJavaScriptOnShadowHost(string script)
    {
        var result = (ISearchContext)WebDriver.GetJavascriptExecutor().ExecuteScript(script, WrappedElement);
        return result ?? throw new NoSuchShadowRootException();
    }

    /// <summary>
    /// Returns a DOMRect object providing information about the size of the current element and its position relative to the viewport
    /// </summary>
    /// <returns></returns>
    public Dictionary<string, object> GetBoundingClientRect()
    {
        const string script = "return arguments[0].getBoundingClientRect();";
        return ExecuteJavascriptOnElement<Dictionary<string, object>>(script);
    }

    /// <summary>
    /// Finds a child element located by <see cref="By"/> of the specified type within the current context
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="by"></param>
    /// <param name="index"></param>
    /// <param name="waitUntilEnabled"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public T GetChildWebControl<T>(
        By by,
        int index = 0,
        bool waitUntilEnabled = false)
    {
        var type = typeof(T);
        var elements = waitUntilEnabled
            ? [.. WrappedElement.GetWebElementsOnceEnabled(SeleniumBaseInstance, by)]
            : WrappedElement.GetWebElements(SeleniumBaseInstance, by);
        var err = $"No child control of type '{type}' was found in the cell";

        if (elements.IsEmpty() || elements.ElementAtOrDefault(index) is null)
        {
            throw new NoSuchElementException(err);
        }

        return (T)Activator.CreateInstance(type, elements.ElementAt(index), SeleniumBaseInstance);
    }

    /// <summary>
    /// Finds all child elements located by <see cref="By"/> of the specified type within the current context
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="by"></param>
    /// <param name="waitUntilEnabled"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public IEnumerable<T> GetChildWebControls<T>(By by, bool waitUntilEnabled = false)
    {
        var type = typeof(T);
        var elements = waitUntilEnabled
            ? [.. MappedElement.GetWebElementsOnceEnabled(SeleniumBaseInstance, by)]
            : MappedElement.GetWebElements(SeleniumBaseInstance, by);

        if (elements.IsEmpty())
        {
            throw new NoSuchElementException($"No child control of type '{type}' was found in the cell");
        }

        return elements.CreateWebControls<T>(SeleniumBaseInstance);
    }

    /// <summary>
    /// Returns the parent element from the current context
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T GetParentElement<T>() => GetWebControl<T>(By.XPath(".."), this);

    /// <summary>
    /// First gets the computed CSS properties and values of the current element, then
    /// calls the getComputedStyle() method which returns a CSSStyleDeclaration object
    /// ( collection of CSS property-value pairs ) from the getPropertyValue method is
    /// called in order to obtain/return the value of the specified property.
    /// </summary>
    /// <param name="cssLocator"></param>
    /// <param name="pseudoElement"></param>
    /// <param name="property"></param>
    /// <returns><see cref="string"/></returns>
    public string GetPropertyValueFromPseudoElement(
        string cssLocator,
        string pseudoElement,
        string property)
    {
        var js = $"return window.getComputedStyle(document.querySelector('{cssLocator}'),'::{pseudoElement}').getPropertyValue('{property}');";
        return WebDriver.ExecuteJavascript<string>(js);
    }

    /// <summary>
    /// Finds the current instance of the required element within the current context
    /// using the given mechanism.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="by"></param>
    /// <param name="parent"></param>
    /// <param name="failOnNotFound"></param>
    /// <returns></returns>
    /// <exception cref="NoSuchElementException"></exception>
    protected T GetWebControl<T>(
        By by,
        WebControlBase parent = null,
        bool failOnNotFound = true) => GetControl<T>(by, parent!.WrappedElement, failOnNotFound);

    /// <summary>
    /// Finds all instances of an element within the current context using the given mechanism.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="by"></param>
    /// <param name="parent"></param>
    /// <param name="failOnNotFound"></param>
    /// <returns></returns>
    protected IEnumerable<T> GetWebControls<T>(
        By by,
        WebControlBase parent = null,
        bool failOnNotFound = true) => [.. GetControls<T>(by, parent?.WrappedElement, failOnNotFound)];

    /// <summary>
    /// Finds the required instance of an element once visible within the current context using the given mechanism.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="by"></param>
    /// <param name="parentElement"></param>
    /// <param name="timeout"></param>
    /// <param name="pollingInterval"></param>
    /// <param name="message"></param>
    /// <returns></returns>
    protected T GetWebControlWhenVisible<T>(
        By by,
        WebControlBase parentElement = null,
        ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
        ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast,
        string message = "the element was not displayed within the expected interval!")
    {
        var visible = new Func<IWebDriver, bool>(_ => by.ElementIsVisible(SeleniumBaseInstance));

        SeleniumBaseInstance.WaitFor(visible, timeout, pollingInterval, message);
        return GetWebControls<T>(by, parentElement).First();
    }

    /// <summary>
    /// Returns a <see cref="bool">boolean</see>/> true/false value whether
    /// an element has the required css class attribute
    /// </summary>
    /// <param name="cssClass"></param>
    /// <returns></returns>
    public bool HasCssClassValue(string cssClass)
    {
        var classAttribute = ClassAttribute;
        return classAttribute != null && classAttribute.HasValue(cssClass);
    }

    /// <summary>
    /// Gets the attribute value used to specify a unique id for the current element
    /// </summary>
    public string Id => DomAttribute("id")!;

    /// <summary>
    /// Returns the HTML content of an element
    /// </summary>
    public string InnerHtml => DomProperty("innerHTML");

    /// <summary>
    /// Returns the inner text of an element
    /// </summary>
    public string InnerText => DomProperty("innerText");

    /// <summary>
    /// Simulates a mouse click on an element by firing the element's click event ( Assumes element is not disabled )
    /// </summary>
    /// <param name="action"></param>
    /// <returns></returns>
    public WebControlBase JScriptClick(Action action = null)
    {
        ExecuteJavascriptOnElement("arguments[0].click();");
        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Gets a <see cref="T:System.Drawing.Point" /> object containing the coordinates of the upper-left corner
    /// of this element relative to the upper-left corner of the page.
    /// </summary>
    /// <exception cref="T:OpenQA.Selenium.StaleElementReferenceException">Thrown when the target element is no longer valid in the document DOM.</exception>
    public Point Location => WrappedElement.Location;

    /// <summary>
    /// Gets the location of an element's position within the HTML DOM.
    /// </summary>
    public Point LocationInDom => Coordinates.LocationInDom;

    /// <summary>
    /// Gets the location of an element relative to the origin of the view port.
    /// </summary>
    public Point LocationInViewport => Coordinates.LocationInViewport;

    /// <summary>
    /// Gets the location of an element on the screen, scrolling it into view
    /// if it is not currently on the screen.
    /// </summary>
    public Point LocationOnScreenOnceScrolledIntoView => Locatable.LocationOnScreenOnceScrolledIntoView;

    /// <summary>
    /// Defines a reference to the base element interface through which the user controls elements on the page.
    /// </summary>
    public IWebElement MappedElement => mappedElement;

    /// <summary>
    /// Defines a reference to the parent element interface
    /// </summary>
    public IWebElement ParentElement => MappedElement.GetParentWebElement(SeleniumBaseInstance);

    /// <summary>
    /// Resets the input state of the action executor.
    /// </summary>
    public void ResetState() => WebDriver.ResetInputState();

    /// <summary>
    /// Retries the specified <paramref name="retryAction"/> for the specified number of retry attempts
    /// </summary>
    /// <param name="retryAction"></param>
    protected void Retry(Action retryAction)
    {
        var retryStrategy = new FixedInterval(5, TimeSpan.FromMilliseconds(SuperFastTimeoutMs.TimeoutToInt()));
        var retryPolicy = new RetryPolicy<WebControlSetOrSelectRetryPolicy>(retryStrategy);
        retryPolicy.ExecuteAction(retryAction);
    }

    /// <summary>
    /// Returns a <see cref="bool">boolean</see>/> value indicating whether the current element is selected.
    /// </summary>
    /// <remarks>This operation only applies to input elements such as checkboxes,
    /// options in a select element and radio buttons.</remarks>
    /// <exception cref="T:OpenQA.Selenium.StaleElementReferenceException">Thrown when the target element is no longer valid in the document DOM.</exception>
    public bool Selected => MappedElement.Selected;

    /// <summary>
    /// Provides a convenient method for manipulating selections of options in an HTML select element.
    /// </summary>
    public SelectElement SelectElement => new(WrappedElement);

    /// <summary>
    /// Sends the specified sequence of keyboard keystrokes to the browser.
    /// </summary>
    /// <param name="value"></param>
    /// <returns><see cref="WebControlBase"/></returns>
    public WebControlBase SendKeyboardShortcut(string value)
    {
        new Actions(WebDriver)
            .KeyDown(Keys.Alt)
            .SendKeys(value)
            .KeyUp(Keys.Alt)
            .Build()
            .Perform();
        return this;
    }

    /// <summary>
    /// Sends the specified string value to the browser.
    /// </summary>
    /// <param name="value"></param>
    /// <returns><see cref="WebControlBase"/></returns>
    public WebControlBase SendKeys(string value)
    {
        MappedElement.SendKeys(value);
        return this;
    }

    /// <summary>
    /// Sends the specified string value to the browser one character at a time.
    /// </summary>
    /// <param name="text"></param>
    /// <param name="clearText"></param>
    /// <param name="action"></param>
    /// <returns></returns>
    public WebControlBase SendKeysToElementOneAtATime(
        string text,
        bool clearText = false,
        Action action = null)
    {
        if (clearText)
        {
            WrappedElement.Clear();
        }

        foreach (var t in text)
        {
            SendKeys(t.ToString());
            WaitForAnimation(ApplicationTimeouts.UltraFast);
        }

        action?.Invoke();
        return this;
    }

    /// <summary>
    /// Uses Javascript to set the value of an element by script
    /// </summary>
    /// <param name="value"></param>
    /// <param name="triggerOnBlurEvent"></param>
    /// <param name="action"></param>
    /// <returns></returns>
    protected WebControlBase SetValueByScript(
        string value,
        bool triggerOnBlurEvent = true,
        Action action = null)
    {
        ExecuteJavascriptOnElement($"arguments[0].value ='{value}';");

        if (triggerOnBlurEvent)
        {
            TriggerBlurEvent();
        }

        action?.Invoke();
        return this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    protected static bool ShouldExitWithoutSettingControl(string value)
    {
        return value.IsNullOrEmpty();
    }

    /// <summary>
    /// Gets a <see cref="P:OpenQA.Selenium.IWebElement.Size" /> object containing the height and width of this element.
    /// </summary>
    /// <exception cref="T:OpenQA.Selenium.StaleElementReferenceException">Thrown when the target element is no longer valid in the document DOM.</exception>
    public Size Size => WrappedElement.Size;

    /// <summary>
    /// Returns the HTML style attribute used to add styles, such as color, font, size, etc., for the current an element.
    /// </summary>
    public string Style => DomAttribute("style");

    /// <summary>
    /// Returns the <see cref="string">tag name</see>/> for the current element
    /// </summary>
    /// <remarks>
    /// The <see cref="P:OpenQA.Selenium.IWebElement.TagName" /> property returns the tag name of the
    /// element, not the value of the name attribute. For example, it will return
    /// "input" for an element specified by the HTML markup &lt;input name="foo" /&gt;.
    /// </remarks>
    /// <exception cref="T:OpenQA.Selenium.StaleElementReferenceException">Thrown when the target element is no longer valid in the document DOM.</exception>
    public string TagName => MappedElement.TagName;

    /// <summary>
    /// Returns the visible (i.e. not hidden by CSS) text of this element, including sub-elements.
    /// </summary>
    public string Text => MappedElement.Text;

    /// <summary>
    /// Returns the text content of an element
    /// </summary>
    public string TextContent => DomProperty("textContent");

    /// <summary>
    /// Fires the blur event. The event does not bubble, but the related focusout event that follows does bubble.
    /// </summary>
    protected void TriggerBlurEvent()
    {
        const string script = "arguments[0].focus(); arguments[0].blur(); return true";
        ExecuteJavascriptOnElement(script);
    }

    /// <summary>
    /// Returns the value of the value attribute of an element with a text field.
    /// </summary>
    public string Value => DomProperty("value");

    /// <summary>
    /// Returns the value attribute which specifies the initial value of the element
    /// </summary>
    public string ValueAttribute => DomAttribute("value");

    /// <summary>
    /// Programmatically delays execution while avoiding calls to Thread.Sleep
    /// </summary>
    /// <param name="timeOutMs"></param>
    /// <returns></returns>
    public WebControlBase WaitForAnimation(ApplicationTimeouts? timeOutMs = null)
    {
        const int delay = 125;
        var time = Stopwatch.StartNew();
        var waitDurationMs = timeOutMs ?? SuperFastTimeoutMs;
        var y = -1;

        while (time.ElapsedMilliseconds <= waitDurationMs.TimeoutToInt())
        {
            if (y.Equals(Location.Y))
            {
                break;
            }

            delay.MatchApplicationTimeout().WaitForCustomTaskAsync().AsTaskResultAsync();
            y = Location.Y;
        }

        return this;
    }

    /// <summary>
    /// Programmatically delays execution until the specified condition is met
    /// </summary>
    /// <param name="value"></param>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    /// <returns></returns>
    protected IWebControl WaitForNewValue(
        string value,
        ApplicationTimeouts timeout = ApplicationTimeouts.Short,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.UltraFast)
    {
        var condition = new Func<IWebDriver, bool>(_ => Value.ToLower().Trim().Equals(value.ToLower()));
        var msg = $"the current value is \"{Value}\" when the action timed out trying to set the value to \"{value}\"! ";

        SeleniumBaseInstance.WaitFor(condition, timeout, pollInterval, msg);
        return this;
    }

    /// <summary>
    /// Programmatically delays execution until an element is visible and enabled such that you can click it.
    /// </summary>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    /// <returns></returns>
    protected WebControlBase WaitUntilClickAble(
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.UltraFast)
    {
        SeleniumBaseInstance.WaitUntil(ExpectedConditions.ElementIsClickAble(MappedElement), timeout, pollInterval);
        return this;
    }

    /// <summary>
    /// Programmatically delays execution until an element is no longer enabled.
    /// </summary>
    /// <returns></returns>
    public WebControlBase WaitUntilDisabled(
        ApplicationTimeouts timeout = ApplicationTimeouts.MediumFast,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
    {
        SeleniumBaseInstance.WaitFor(() => !Enabled, timeout, pollInterval);
        return this;
    }

    /// <summary>
    /// Programmatically delays execution until an element is both present in the DOM nad visible on the page.
    /// </summary>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    /// <param name="message"></param>
    /// <returns></returns>
    public WebControlBase WaitUntilDisplayed(
        ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast,
        string message = "The element was not displayed/visible within the expected time span!")
    {
        SeleniumBaseInstance.WaitFor(() => Displayed, timeout, pollInterval, message);
        return this;
    }

    /// <summary>
    /// Wrapper for current WebDriver instance which supports registering for events
    /// </summary>
    public EventFiringWebDriver WebDriver => seleniumBase.WebDriver;

    /// <summary>
    /// Defines the interface through which an underlying element methods and properties can be used.
    /// </summary>
    public IWebElement WrappedElement => MappedElement.Unwrap();

    private T ExecuteJavascript<T>(string script, params object[] obj)
    {
        try
        {
            var result = WebDriver.ExecuteJavascript(script, obj);

            switch (result)
            {
                case null: return default;
                case T result1: return result1;
            }

            if (!typeof(T).IsEnum && result is IEnumerable)
            {
                return ((ReadOnlyCollection<T>)result).First();
            }

            throw new InvalidCastException();
        } catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private T GetControl<T>(
        By by,
        IWebElement parent = null,
        bool failOnNotFound = true)
    {
        var elements = parent != null
            ? parent.GetWebElements(SeleniumBaseInstance, by: by)
            : WebDriver.GetWebElements(SeleniumBaseInstance, by);

        return true switch
        {
            { } when elements.IsEmpty() => failOnNotFound
                ? throw new NoSuchElementException($"Could not find any web elements of the type '{typeof(T).Name}' with the locator '{by.Criteria}'! Verify that the control exists on the page.")
                : (T)Activator.CreateInstance(typeof(T), null),
            _ => (T)Activator.CreateInstance(typeof(T), elements.First(), SeleniumBaseInstance)
        };
    }

    private IEnumerable<T> GetControls<T>(
        By by,
        IWebElement parentElement = null,
        bool failOnNotFound = true)
    {
        var elements = parentElement != null
            ? parentElement.GetWebElements(SeleniumBaseInstance, by)
            : WebDriver.GetWebElements(SeleniumBaseInstance, by);

        return true switch
        {
            { } when elements.IsEmpty() => failOnNotFound
                ? throw new NoSuchElementException($"Could not find any web elements of the type '{typeof(T).Name}' with the locator '{by.Criteria}'! Verify that the control exists on the page.")
                : new List<T>(),
            _ => elements.Select(e => (T)Activator.CreateInstance(typeof(T), e, SeleniumBaseInstance))
        };
    }

    private ILocatable Locatable
    {
        get
        {
            ILocatable target = null;
            var wrapper = MappedElement as IWrapsElement;

            while (wrapper is not null)
            {
                target = wrapper.WrappedElement as ILocatable;
                wrapper = wrapper.WrappedElement as IWrapsElement;
            }

            target ??= MappedElement as ILocatable;
            if (target is null)
            {
                throw new ArgumentException("The IWebElement object must implement or wrap an element that implements ILocatable.", nameof(MappedElement));
            }

            return target;
        }
    }
}