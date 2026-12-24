#nullable enable
using System.Diagnostics;
using System.Drawing;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// web control extension methods
/// </summary>
public static class WebControlExtensions
{
    /// <summary>
    /// Executes two actions sequentially
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="first"></param>
    /// <param name="next"></param>
    /// <returns></returns>
    public static Action<T> AndThen<T>(this Action<T> first, Action<T> next) => e =>
    {
        first(e);
        next(e);
    };

    extension(IWebElement element)
    {
        /// <summary>
        /// Return current object as an instance of the specified interface
        /// </summary>
        /// <typeparam name="TInterface"></typeparam>
        /// <returns>current object as an instance of the specified interface</returns>
        /// <exception cref="NotSupportedException"></exception>
        public TInterface As<TInterface>() where TInterface : class
        {
            if (element is TInterface typed)
            {
                return typed;
            }

            throw new NotSupportedException($"The underlying element does not support this operation. It should implement {typeof(TInterface).FullName} interface");
        }

        /// <summary>
        /// Creates an instance of a IWebControl from an IWebElement interface
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="seleniumBase"></param>
        /// <returns>An <see cref="T:IWebControl">WebControl</see> interface</returns>
        public T CreateWebControl<T>(
            SeleniumBase seleniumBase) where T : IWebControl => (T)Activator.CreateInstance(typeof(T), element, seleniumBase)!;

        /// <summary>
        /// Use Javascript to determine if the required element is visible in the
        /// current viewport
        /// </summary>
        /// <param name="driver"></param>
        /// <returns>A <see cref="T:Boolean">boolean</see> value</returns>
        public bool ElementIsVisibleInViewport(EventFiringWebDriver driver)
        {
            const string script = "var elem = arguments[0], " +
                                  "box = elem.getBoundingClientRect(), " +
                                  "cx = box.left + box.width / 2,  " +
                                  "cy = box.top + box.height / 2,  " +
                                  "e = document.elementFromPoint(cx, cy); " +
                                  "for (; e; e = e.parentElement) " +
                                  "{ if (e === elem) return true;} return false;";
            return driver.ExecuteJavascript<bool>(script, element);
        }

        /// <summary>
        /// Avoids a StaleElementReferenceExceptions by refreshing/re-apply
        /// locator strategy to retrieve element again.
        /// </summary>
        /// <remarks><see href=":https://reflect.run/articles/how-to-deal-with-staleelementreferenceexception-in-selenium/">How to deal with StaleElementReferenceException</see>></remarks>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <param name="operation"></param>
        /// <param name="maxRetries"></param>
        /// <returns>A <see cref="T:Boolean">boolean</see> value</returns>
        public bool ExecuteOperationOnWebElement(
            SeleniumBase seleniumBase,
            By by,
            Action<IWebElement> operation,
            int maxRetries = 3)
        {
            var retries = 0;

            while (retries < maxRetries)
            {
                try
                {
                    // attempt to execute operation on target
                    operation(element);
                    return true;
                } catch (StaleElementReferenceException)
                {
                    // overwrite element reference/re-retrieving desired element
                    element = seleniumBase.WebDriver.FindElement(by);
                }

                retries++;
            }

            return false;
        }

        /// <summary>
        /// Pass in the shadow host which is the <see cref="T:OpenQA.Selenium.IWebElement">root element</see>
        /// immediately preceding the node containing the #shadow-root
        /// </summary>
        /// <exception cref="T:OpenQA.Selenium.NoSuchShadowRootException">Thrown when this element does not have a shadow root.</exception>
        /// <returns>An <see cref="T:OpenQA.Selenium.ISearchContext">ISearchContext</see>/> interface that represents the shadow root</returns>
        public ISearchContext FindShadowRoot() => element.GetShadowRoot();

        /// <summary>
        /// Determines whether an IWebElement interface is accessible - one that is both displayed and enabled
        /// </summary>
        /// <returns>A <see cref="T:Boolean">boolean</see> value</returns>
        public bool IsElementAccessible() => element is { Displayed: true, Enabled: true };

        /// <summary>
        /// move to element and click from offset using Actions class
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="divWidth"></param>
        /// <param name="divHeight"></param>
        /// <param name="action"></param>
        public void MoveToAndClickFromOffset(
            IWebDriver webDriver,
            int divWidth = 3,
            int divHeight = 3,
            Action? action = null)
        {
            var x = element.Size.Width / divWidth;
            var y = element.Size.Height / divHeight;

            new Actions(webDriver)
                .MoveToElement(element, x, y)
                .Click()
                .Build()
                .Perform();
            action?.Invoke();
        }

        /// <summary>
        /// Wait until an element is no longer attached to the DOM.
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilElementIsStale(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.StalenessOf(element).Invoke);
            seleniumBase.WaitFor(condition, timeout, pollingInterval);
        }

        /// <summary>
        /// Use Javascript to scroll the specified element into the visible area of the browser window:
        /// </summary>
        /// <param name="driver"></param>
        public void ScrollIntoView(
            EventFiringWebDriver driver) => driver.ExecuteJavascript("arguments[0].scrollIntoView(true);", element);

        /// <summary>
        /// Discover if there is an underlying element to be used.
        /// </summary>
        /// <returns></returns>
        public IWebElement Unwrap() => element.GetType() == typeof(IWrapsElement)
            ? ((IWrapsElement)element).WrappedElement
            : element;

        /// <summary>
        /// Briefly delays execution by encapsulating calls to WaitForCustomTaskAsync extension method
        /// </summary>
        /// <param name="waitDurationMs"></param>
        public void WaitForAnimation(
            ApplicationTimeouts waitDurationMs = ApplicationTimeouts.Quick)
        {
            var time = Stopwatch.StartNew();
            var y = -1;

            while (y != element.Location.Y)
            {
                using var _ = ApplicationTimeouts.SuperFast.WaitForCustomTaskAsync().ConfigureAwait(false).AsTaskResultAsync();
                if (time.ElapsedMilliseconds >= waitDurationMs.TimeoutToInt())
                {
                    y = element.Location.Y;
                }
            }
        }
    }

    extension(IList<IWebElement> elements)
    {
        /// <summary>
        /// Creates a collection of IWebControl from a list of IWebElements
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="seleniumBase"></param>
        /// <returns>An <see cref="IList{T}">IList</see> of elements</returns>
        public IList<T> CreateWebControls<T>(SeleniumBase seleniumBase) => [.. elements
            .Select(e => (T)Activator.CreateInstance(typeof(T), e, seleniumBase)!)];
    }

    extension(IWebControl element)
    {
        /// <summary>
        /// Determines whether an element of type IWebControl is accessible - one that is both displayed and enabled
        /// </summary>
        /// <returns>A <see cref="T:Boolean">boolean</see> value</returns>
        public bool IsElementAccessible() => element is { Displayed: true, Enabled: true };

        /// <summary>
        /// Pass in the shadow host which is the root element immediately preceding the
        /// node containing the #shadow-root
        /// </summary>
        /// <exception cref="T:OpenQA.Selenium.NoSuchShadowRootException">Thrown when this element does not have a shadow root.</exception>
        /// <returns>An <see cref="T:OpenQA.Selenium.ISearchContext">ISearchContext</see>/> interface that represents the shadow root</returns>
        public ISearchContext FindShadowRoot() =>
            element.ExecuteJavaScriptOnShadowHost("return arguments[0].shadowRoot;") ?? throw new NoSuchShadowRootException();

        /// <summary>
        /// Briefly delays execution by encapsulating calls to WaitForCustomTaskAsync extension method
        /// </summary>
        /// <param name="timeoutMs"></param>
        public void WaitForOpenAnimation(
            ApplicationTimeouts timeoutMs = ApplicationTimeouts.MediumQuick)
        {
            var wrappedElement = element.WrappedElement;
            var time = Stopwatch.StartNew();
            var timeout = timeoutMs.TimeoutToInt();
            var y = -1;

            while (time.ElapsedMilliseconds <= timeout)
            {
                if (y == wrappedElement.Location.Y)
                {
                    break;
                }

                ApplicationTimeouts.SuperFast.WaitForCustomTaskAsync().AsTaskResultAsync();
                y = wrappedElement.Location.Y;
            }
        }

        /// <summary>
        /// Wait until an element is no longer attached to the DOM.
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="pollingInterval"></param>
        public void WaitForStaleElement(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeoutMs = ApplicationTimeouts.MediumLong,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            using var fluent = seleniumBase.FluentWaitBuilder(timeoutMs, pollingInterval);

            fluent.Wait.Until(_ =>
            {
                try
                {
                    return element.Enabled;
                } catch (StaleElementReferenceException)
                {
                    return true;
                }
            });
        }

        /// <summary>
        /// Wait until an element is no longer attached to the DOM.
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilStale(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.MediumLong,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.StalenessOf(element).Invoke);
            seleniumBase.WaitFor(condition, timeout, pollingInterval);
        }
    }

    extension(SelectElement selectElement)
    {
        /// <summary>
        /// Use Actions class to select multiple options by index
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="indexList"></param>
        /// <param name="action"></param>
        public void MultiSelectByIndex(
            IWebDriver webDriver,
            List<int> indexList,
            Action? action = null)
        {
            var options = selectElement.Options;
            var actionBuilder = new Actions(webDriver)
                .KeyDown(Keys.Control);

            indexList.ForEach(idx =>
            {
                var option = options[idx];

                if (option.Selected)
                {
                    return;
                }

                actionBuilder.Click(option);
            });
            actionBuilder.KeyUp(Keys.Control)
                .Build()
                .Perform();
            action?.Invoke();
        }

        /// <summary>
        /// /// Use Actions class to Select multiple items by text
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="valuesToSelect"></param>
        /// <param name="action"></param>
        public void MultiSelectItemsByText(
            IWebDriver webDriver,
            IList<string> valuesToSelect,
            Action? action = null)
        {
            var innerActions = new Actions(webDriver).KeyDown(Keys.Control);

            valuesToSelect.ForEach(value => selectElement.SelectByText(value));
            innerActions
                .KeyUp(Keys.Control)
                .Build()
                .Perform();
            action?.Invoke();
        }

        /// <summary>
        /// Use Actions class to Select multiple items by value
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="valuesToSelect"></param>
        /// <param name="action"></param>
        public void MultiSelectItemsByValue(
            IWebDriver webDriver,
            IEnumerable<string> valuesToSelect,
            Action? action = null)
        {
            var ac = new Actions(webDriver).KeyDown(Keys.Control);

            valuesToSelect.ToList().ForEach(selectElement.SelectByValue);
            ac.KeyUp(Keys.Control)
                .Build()
                .Perform();
            action?.Invoke();
        }
    }

    extension(Point location)
    {
        /// <summary>
        /// Briefly delays execution by encapsulating calls to WaitForCustomTaskAsync extension method
        /// </summary>
        /// <param name="waitDurationMs"></param>
        public void WaitForAnimation(
            ApplicationTimeouts waitDurationMs = ApplicationTimeouts.Quick)
        {
            var time = Stopwatch.StartNew();
            var y = -1;

            while (y != location.Y)
            {
                ApplicationTimeouts.SuperFast.WaitForCustomTaskAsync().AsTaskResultAsync();
                if (time.ElapsedMilliseconds >= waitDurationMs.TimeoutToInt())
                {
                    y = location.Y;
                }
            }
        }
    }
}