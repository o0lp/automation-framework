#nullable enable
namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// search context extension methods
/// </summary>
public static class SearchContextExtensions
{
    extension(ISearchContext context)
    {
        /// <summary>
        /// Executes a JavaScript using in the context of the currently selected frame or window.
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="script"></param>
        /// <exception><see cref="T:System.Exception">Exception</see></exception>
        /// <returns><see cref="T:object">Object</see></returns>
        public object ExecuteJavascriptOnSearchContext(
            IWebDriver driver,
            string script)
        {
            try
            {
                return driver.GetJavascriptExecutor().ExecuteScript(script, context)!;
            } catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Executes a JavaScript using in the context of the currently selected frame or window.
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="script"></param>
        /// <exception><see cref="T:System.Exception">Exception</see></exception>
        /// <returns>An <see cref="IWebElement">IWebElement</see> interface that represents an HTML element.</returns>
        public IWebElement ExecuteJavascriptOnSearchContext(EventFiringWebDriver driver, string script)
        {
            try
            {
                return ((IWebElement)((IJavaScriptExecutor)driver.WrappedDriver).ExecuteScript(script, context)!);
            } catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Locates the first accessible element using the specified <see cref="T:OpenQA.Selenium.By">By</see> locator mechanism.
        /// Note that an accessible element is one that is both displayed and enabled on the current page
        /// </summary>
        /// <param name="locator"></param>
        /// <exception>An <see cref="T:CannotFindAccessibleElementByException">CannotFindAccessibleElementByException</see> when the element is not accessible</exception>
        /// <returns>An <see cref="IWebElement">IWebElement</see> interface that represents an HTML element.</returns>
        public IWebElement FindFirstAccessibleElement(By locator)
        {
            var elements = context.FindElements(locator);
            var element = elements
                .FirstOrDefault(element =>
                {
                    try
                    {
                        return element.IsElementAccessible();
                    } catch (Exception)
                    {
                        return false;
                    }
                });
            return element ?? throw new CannotFindAccessibleElementByException(locator, context, elements);
        }

        /// <summary>
        /// Repeats conditional logic to find an element that is expected to be visible on the page
        /// using the specified <see cref="T:OpenQA.Selenium.By">By</see> locator mechanism, otherwise
        /// throws a WebDriverTimeout exception
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <param name="timeOutMs"></param>
        /// <param name="pollingIntervalMs"></param>
        /// <returns>An <see cref="IWebElement">IWebElement</see> interface that represents an HTML element.</returns>
        public IWebElement FindVisibleElement(
            SeleniumBase seleniumBase,
            By by,
            ApplicationTimeouts? timeOutMs = null,
            ApplicationTimeouts? pollingIntervalMs = null)
        {
            var timeout = timeOutMs ?? ApplicationTimeouts.Medium;
            var pollInterval = pollingIntervalMs ?? ApplicationTimeouts.Fast;

            by.WaitUntilVisible(seleniumBase, timeout, pollInterval);
            return context.FindElements(by).First(e => e.Displayed);
        }
        /// <summary>
        /// Finds an element as a child of the <see cref="T:OpenQA.Selenium.ISearchContext">context </see>
        /// using the specified locator mechanism <see cref="T:OpenQA.Selenium.By"/>, otherwise
        /// throws a NoSuchElementException exception
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="by"></param>
        /// <param name="seleniumBase"></param>
        /// <returns>An <see cref="IList{T}">IList</see> collection of elements of generic type T</returns>
        /// <exception>Throws a <see cref="T:OpenQA.Selenium.NoSuchElementException">NoSuchElementException</see>> when not found</exception>
        public T GetElement<T>(
            By by,
            SeleniumBase seleniumBase)
        {
            var element = context.GetElement(by);
            return (T)Activator.CreateInstance(typeof(T), element, seleniumBase)!;
        }

        /// <summary>
        /// Finds an element as a child of the <see cref="T:OpenQA.Selenium.ISearchContext">context </see>
        /// using the specified <see cref="T:OpenQA.Selenium.By">By</see> locator mechanism, otherwise
        /// throws a NoSuchElementException exception
        /// </summary>
        /// <param name="by"></param>
        /// <returns>An <see cref="IWebElement">IWebElement</see> interface that represents an HTML element.</returns>
        /// <exception>Throws a <see cref="T:NoSuchElementException">NoSuchElementException</see>> when not found</exception>
        public IWebElement GetElement(By by)
        {
            var element = context.GetElements(by).FirstOrDefault(e => e is { Displayed: true, Enabled: true });
            var message = $"Unable to find any IWebElements with the locator \"{by.Criteria}\"! Please ensure that the locator is valid and that the control will exist on the page.";

            return element ?? throw new NoSuchElementException(message);
        }

        /// <summary>
        /// Returns an IEnumerable collection of elements as children of the specified searchContext
        /// <see cref="T:OpenQA.Selenium.ISearchContext"/>  using the specified locator mechanism
        /// <see cref="T:OpenQA.Selenium.By"/>
        /// </summary>
        /// <param name="by"></param>
        /// <returns>An <see cref="IWebElement">IList</see> of <see cref="IWebElement">WebElements</see></returns>
        public IList<IWebElement> GetElements(
            By by) => [.. GetListOfElements(context, by, e => e is { Displayed: true, Enabled: true })];

        /// <summary>
        /// Returns an IList collection of child IWebElements of the specified <paramref name="context"/> 
        /// <see cref="T:OpenQA.Selenium.ISearchContext"/> using the specified locator mechanism <see cref="T:OpenQA.Selenium.By"/>
        /// </summary>
        /// <param name="by"></param>
        /// <param name="condition"></param>
        /// <returns>An <see cref="IWebElement">IWebElement</see> interface that represents an HTML element.</returns>
        public IList<IWebElement> GetElements(
            By by,
            Func<IWebElement, bool> condition) => [.. GetListOfElements(context, by, condition)];

        /// <summary>
        /// Returns an IEnumerable collection of elements of the specified type derived from
        /// <see cref="T:WebControlBase"/> as
        /// children of the specified searchContext <see cref="T:OpenQA.Selenium.ISearchContext"/> using the
        /// specified locator mechanism <see cref="T:OpenQA.Selenium.By"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="by"></param>
        /// <returns>An <see cref="IList{T}">IList</see> of all <see cref="WebControlBase">WebControlBase</see></returns>
        public IList<T> GetElements<T>(
            By by) where T : class, IWebControl =>
        [
            ..GetElements(context, by)
            .Select(AssertionExtensions.As<T>)
            .ToList()
        ];

        /// <summary>
        /// Returns an IList <see cref="T:System.Collections.Generic"/> of elements of the specified type derived from
        /// <see cref="T:WebControlBase"/> as
        /// children of the specified searchContext <see cref="T:OpenQA.Selenium.ISearchContext"/> using the
        /// specified locator mechanism <see cref="T:OpenQA.Selenium.By"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="by"></param>
        /// <param name="condition"></param>
        /// <returns>An <see cref="IList{T}">IList</see> of all <see cref="WebControlBase">WebControlBase</see></returns>
        public IList<T> GetElements<T>(
            By by,
            Func<IWebElement, bool> condition) where T : class, IWebControl => [.. GetListOfElements(context, by, condition).Select(AssertionExtensions.As<T>).ToList()];

        /// <summary>
        /// Returns an IList <see cref="T:System.Collections.Generic"/> of elements of the specified type derived from
        /// <see cref="T:WebControlBase"/> as
        /// children of the specified searchContext <see cref="T:OpenQA.Selenium.ISearchContext"/> using the
        /// specified locator mechanism <see cref="T:OpenQA.Selenium.By"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <param name="text"></param>
        /// <returns>An <see cref="IList{T}">IList</see> of elements of the base type <see cref="WebControlBase">WebControlBase</see></returns>
        public IList<T> GetElementsByText<T>(
            SeleniumBase seleniumBase,
            By by,
            string text) => [.. context
        .GetElements(by)
        .Where(e => e.Text.HasValue(text)).Select(e => (T)Activator.CreateInstance(typeof(T), e, seleniumBase)!)];

        /// <summary>
        /// Finds the parent element of the current context 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="seleniumBase"></param>
        /// <returns>An instance of an element of base type <see cref="T:WebControlBase">WebControlBase</see></returns>
        public T GetParentElement<T>(SeleniumBase seleniumBase)
        {
            var element = context.GetWebElements(seleniumBase, By.XPath("./parent::*")).First();
            return (T)Activator.CreateInstance(typeof(T), element, seleniumBase)!;
        }

        /// <summary>
        /// Returns the parent of an HTML element
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <returns>An <see cref="IWebElement">IWebElement</see> interface that represents an HTML element.</returns>
        public IWebElement GetParentWebElement(
            SeleniumBase seleniumBase) => context.GetWebElements(seleniumBase, By.XPath("./parent::*")).First();

        /// <summary>
        /// Returns an IEnumerable collection of all elementsIWebElements <see cref="IWebElement">IWebElement</see> within
        /// the current context using the given <see cref="T:OpenQA.Selenium.By">locator</see>/> mechanism.
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <returns>An <see cref="IEnumerable{T}">IEnumerable</see> collection of <see cref="IWebElement">IWebElement</see> interfaces</returns>
        public IEnumerable<IWebElement> GetVisibleElements(SeleniumBase seleniumBase, By by)
        {
            using (new ImplicitWaitManager(seleniumBase))
            {
                return [.. context
                .FindElements(by)
                .Where(e => e.Displayed)];
            }
        }

        /// <summary>
        /// Finds all visible elements by text
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <param name="text"></param>
        /// <returns>An <see cref="IEnumerable{T}">IEnumerable</see> collection of <see cref="IWebElement">IWebElement</see> interfaces</returns>
        public IList<IWebElement> GetVisibleElementsByText(SeleniumBase seleniumBase, By by, string text)
        {
            using (new ImplicitWaitManager(seleniumBase))
            {
                return [.. context
                .FindElements(by)
                .Where(e => e.Displayed && e.GetDomProperty("innerText")!.HasValue(text))];
            }
        }

        /// <summary>
        /// Finds the first or default <see cref="IWebElement">IWebElement</see> within the current context
        /// using the given <see cref="T:OpenQA.Selenium.By"/> locator mechanism.
        /// </summary>
        /// <param name="by"></param>
        /// <returns>A <see cref="IWebElement">IWebElement</see> interface that represents the required HTML element</returns>
        /// <exception cref="NoSuchElementException"></exception>
        public IWebElement GetWebElement(
            By by) => context.GetElements(by).FirstOrDefault() ?? throw new NoSuchElementException($"Searching for an element by \"{by.Criteria}\"");

        /// <summary>
        /// Finds the first or default <see cref="IWebElement">IWebElement</see> within the
        /// current context using the given <see cref="T:OpenQA.Selenium.By"/> locator mechanism, otherwise
        /// throws a NoSuchElementException exception.
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <returns>A <see cref="IWebElement">IWebElement</see> interface that represents the required HTML element</returns>
        /// /// <exception>Throws a <see cref="T:NoSuchElementException">NoSuchElementException</see>> when not found</exception>
        public IWebElement GetWebElement(SeleniumBase seleniumBase, By by)
        {
            using (new ImplicitWaitManager(seleniumBase))
            {
                var element = context.GetElements(by).FirstOrDefault();
                var message = $"Unable to find any IWebElements with the locator \"{by.Criteria}\"! Please ensure the locator is valid and that the control exists on the page.";

                return element ?? throw new NoSuchElementException(message);
            }
        }

        /// <summary>
        /// Repeats conditional logic to locate a required <see cref="IWebElement">IWebElement</see>
        /// once it is visible within the current context using the given <see cref="T:OpenQA.Selenium.By"/> locator mechanism
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <param name="timeOutMs"></param>
        /// <param name="pollingIntervalMs"></param>
        /// <returns>A <see cref="IWebElement">IWebElement</see> interface that represents the required HTML element</returns>
        public IWebElement GetWebElementOnceVisible(
            SeleniumBase seleniumBase,
            By by,
            ApplicationTimeouts timeOutMs = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollingIntervalMs = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(d => d.GetElements(by).IsNotEmpty());
            using var fluent = seleniumBase.FluentWaitBuilder(timeOutMs, pollingIntervalMs);
            fluent.Wait.Until(condition);
            return context.GetWebElement(seleniumBase, by);
        }

        /// <summary>
        /// Uses an <see cref="T:ImplicitWaitManager">ImplicitWait</see> to
        /// obtain a <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection"/> collection of the required
        /// <see cref="IWebElement">IWebElement</see> using the given
        /// <see cref="T:OpenQA.Selenium.By"/> locator mechanism
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <returns>An <see cref="IEnumerable{T}" /> collection of <see cref="IWebElement">IWebElement</see></returns>
        public IList<IWebElement> GetWebElements(SeleniumBase seleniumBase, By by)
        {
            using (new ImplicitWaitManager(seleniumBase))
            {
                return context.FindElements(by);
            }
        }

        /// <summary>
        /// Repeats conditional logic using a <see cref="T:FluentWait">FluentWait</see> to
        /// locate a required <see cref="IWebElement">IWebElement</see> once it is visible within the current context
        /// using the given <see cref="T:OpenQA.Selenium.By"/> locator mechanism
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <param name="timeOutMs"></param>
        /// <param name="pollingIntervalMs"></param>
        /// <returns>An <see cref="IEnumerable{T}" /> collection of <see cref="IWebElement">IWebElement</see></returns>
        public IEnumerable<IWebElement> GetWebElementsOnceEnabled(
            SeleniumBase seleniumBase,
            By by,
            ApplicationTimeouts timeOutMs = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollingIntervalMs = ApplicationTimeouts.Fast)
        {
            using var fluent = seleniumBase.FluentWaitBuilder(timeOutMs, pollingIntervalMs);
            var enabled = new Func<IWebDriver, bool>(_ => context.GetElements(by).Any(p => p.Enabled));

            fluent.Wait.Until(_ => enabled);
            return context.FindElements(by);
        }

        /// <summary>
        /// Repeats conditional logic using a <see cref="T:FluentWait">FluentWait</see> to
        /// locate a required <see cref="IWebElement">IWebElement</see> once it is visible within the current context
        /// using the given <see cref="T:OpenQA.Selenium.By"/> locator mechanism
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="by"></param>
        /// <param name="timeOutMs"></param>
        /// <param name="pollingIntervalMs"></param>
        /// <returns>An <see cref="IEnumerable{T}" /> collection of <see cref="IWebElement">IWebElement</see></returns>
        public IEnumerable<IWebElement> GetWebElementsOnceVisible(
            SeleniumBase seleniumBase,
            By by,
            ApplicationTimeouts timeOutMs = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollingIntervalMs = ApplicationTimeouts.Fast)
        {
            using var fluent = seleniumBase.FluentWaitBuilder(timeOutMs, pollingIntervalMs);
            var visible = new Func<IWebDriver, bool>(_ => context.GetElements(by).Any(p => p.Displayed));

            fluent.Wait.Until(_ => visible);
            return context.FindElements(by);
        }
    }

    private static List<IWebElement> GetListOfElements(
        ISearchContext searchContext,
        By by,
        Func<IWebElement, bool> condition) => [.. searchContext.FindElements(by).Where(condition).ToList()];
}