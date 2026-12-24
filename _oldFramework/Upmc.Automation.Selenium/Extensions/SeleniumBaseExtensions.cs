#nullable enable
using System.Diagnostics;
using MouseButton = OpenQA.Selenium.Interactions.MouseButton;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// automation base extension methods
/// </summary>
public static class SeleniumBaseExtensions
{
    /// <param name="seleniumBase"></param>
    extension(SeleniumBase seleniumBase)
    {
        /// <summary>
        /// Attempts to switch to an active modal dialog for current driver instance.
        /// </summary>
        /// <returns>A <see cref="bool"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
        public bool AlertIsVisible()
        {
            try
            {
                return seleniumBase.WebDriver?.SwitchTo().Alert() is not null;
            } catch (NoAlertPresentException)
            {
                return false;
            } catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Use a series of Javascript queries to check that angular is defined
        /// </summary>
        public bool AngularIsUndefined() => seleniumBase.WebDriver.ExecuteJavascript<bool>("return !window.angular;");

        /// <summary>
        /// Uses ActionBuilder to back click with mouse
        /// </summary>
        public void BackMouseClick()
        {
            var driver = seleniumBase.WebDriver.WrappedDriver;
            var mouse = new PointerInputDevice(PointerKind.Mouse, "default mouse");
            var actionBuilder = new ActionBuilder()
                .AddAction(mouse.CreatePointerDown(MouseButton.Back))
                .AddAction(mouse.CreatePointerUp(MouseButton.Back));

            ((IActionExecutor)driver).PerformActions(actionBuilder.ToActionSequenceList());
        }

        /// <summary>
        /// Calls a JavaScript to alter the zoom level of the current browser instance
        /// </summary>
        /// <remarks>Pass the <paramref name="zoom"/> level as a percentage in string format</remarks>
        /// <param name="zoom"></param>
        public void ChangeBrowserZoom(string zoom = "100%")
        {
            if (seleniumBase.GetBrowserZoom().HasValue(zoom))
            {
                return;
            }

            var info = zoom.HasValue("1") || zoom.HasValue("100%")
                ? $"Restoring default [\"{zoom}\"] zoom level"
                : $"Setting zoom level to \"{zoom}\"";

            seleniumBase.WriteEvent(LogEventType.Information, info);
            seleniumBase.WebDriver.ExecuteJavascript($"document.body.style.zoom = '{zoom}'");
        }

        /// <summary>
        /// Accepts or Dismisses an alert.
        /// </summary>
        /// <param name="timeoutMs"></param>
        /// <param name="pollIntervalMs"></param>
        /// <param name="value"></param>
        /// <param name="cancel"></param>
        /// <param name="switchTo"></param>
        public void CloseBrowserAlert(ApplicationTimeouts timeoutMs = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollIntervalMs = ApplicationTimeouts.Quick,
            string? value = null,
            bool cancel = true,
            bool switchTo = true)
        {
            var alert = seleniumBase.GetAlert(timeoutMs, pollIntervalMs);
            var text = alert.Text;

            switch (true)
            {
                case { } when cancel:
                    alert.Dismiss();
                    break;
                case { } when value.IsNullOrEmpty():
                    alert.Accept();
                    break;
                default:
                    alert.SendKeys(value!);
                    alert.Accept();
                    break;
            }

            if (switchTo)
            {
                seleniumBase.WebDriver.SwitchTo().DefaultContent();
            }

            var method = GeneralExtensions.GetCurrentMethod();
            seleniumBase.WriteEvent(LogEventType.Information, $"[{method}] -> Closed alert with text: {text}", false);
        }

        /// <summary>
        /// Close the specified window tab
        /// </summary>
        /// <param name="current"></param>
        public void CloseTab(bool current)
        {
            var driver = seleniumBase.WebDriver;
            var currentWindowHandle = driver.CurrentWindowHandle;
            var existing = driver.WindowHandles.ToList();
            var handleToClose = current ? currentWindowHandle : existing.Except([currentWindowHandle]).First();
            var updatedWindowHandle = existing.Except([handleToClose]).First();

            if (handleToClose != currentWindowHandle)
            {
                driver.SwitchTo().Window(handleToClose);
            }

            driver.Close();
            driver.SwitchTo().Window(updatedWindowHandle);
        }

        /// <summary>
        /// Close the specified window tab
        /// </summary>
        /// <param name="handleToClose"></param>
        public void CloseTab(string handleToClose)
        {
            var driver = seleniumBase.WebDriver;
            var handles = driver.WindowHandles.Except([handleToClose]).ToList();

            if (handles.IsEmpty())
            {
                return;
            }

            if (handleToClose != driver.CurrentWindowHandle)
            {
                driver.SwitchTo().Window(handleToClose);
            }

            driver.Close();
            driver.SwitchTo().Window(handles.First());
        }

        /// <summary>
        /// Performs an action that will result in a transition/update of the DOM
        /// and if specified, waits for the new page to finish loading before passing
        /// execution back to the calling member
        /// </summary>
        /// <param name="action"></param>
        /// <param name="waitForPageToLoad"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        public void DoPageTransition(
            Action action,
            bool waitForPageToLoad = false,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.Quick)
        {
            const string message = "the action/operation failed to complete before the expiration of the timeout!";
            var by = By.CssSelector("body");
            var innerHtml = seleniumBase.WebDriver.GetElement<ElementBase>(by, seleniumBase).InnerHtml;
            var condition = new Func<IWebDriver, bool>(d => d.GetElement<ElementBase>(by, seleniumBase).InnerHtml != innerHtml);

            action.Invoke();
            seleniumBase.WaitFor(condition, timeout, pollInterval, message);

            if (waitForPageToLoad)
            {
                seleniumBase.WaitForPageToLoad();
            }
        }

        /// <summary>
        /// Determines if any instances of the elements identified by the collection
        /// of locators exist on the current page
        /// </summary>
        /// <param name="locators"></param>
        /// <returns>A <see cref="T:bool">boolean</see> value</returns>
        public bool ElementsPresent(IEnumerable<(By, string)> locators)
        {
            var elementsPresent = false;

            foreach (var (by, value) in locators)
            {
                if (seleniumBase.GetElements<ElementBase>(by).IsEmpty())
                {
                    seleniumBase.WriteEvent(LogEventType.Information, $"No \"{value}\" elements were located by \"{by.Criteria}\"! {ValidLocatorStatement}");
                    continue;
                }

                elementsPresent = true;
            }

            return elementsPresent;
        }

        /// <summary>
        /// Executes JavaScript in the context of the currently selected frame or window.
        /// </summary>
        /// <param name="script"></param>
        /// <param name="args"></param>
        /// <returns>The object specified by generic type parameter T</returns>
        public void ExecuteJavascript(string script,
            params object[] args) => seleniumBase.WebDriver.ExecuteScript(script, args);

        /// <summary>
        /// Executes JavaScript in the context of the currently selected frame or window.
        /// </summary>
        /// <param name="script"></param>
        /// <param name="args"></param>
        /// <returns>The object specified by generic type parameter T</returns>
        public T ExecuteJavascript<T>(string script, params object[] args)
        {
            if (script.DoesNotHaveValue("return"))
            {
                throw new ArgumentException($"ExecuteJavascript<T> cannot return a type because no return statement exists in the script '{script}'");
            }

            try
            {
                var result = seleniumBase.WebDriver.ExecuteScript(script, args);
                return (T)Activator.CreateInstance(typeof(T), result, seleniumBase)!;
            } catch (Exception ex)
            {
                switch (true)
                {
                    case { } when ex is InvalidCastException:
                        throw new InvalidCastException($"Exception executing Javascript '{script}': {ex}");
                    case { } when ex.Message.Contains("UnexpectedJavaScriptError"):
                        return default!;
                    default:
                        throw;
                }
            }
        }

        /// <summary>
        /// Avoids a StaleElementReferenceExceptions by refreshing/re-apply
        /// locator strategy to retrieve element again.
        /// </summary>
        /// <remarks><see href="https://reflect.run/articles/how-to-deal-with-staleelementreferenceexception-in-selenium/">How to deal with StaleElementReferenceException</see>></remarks>
        /// <param name="element"></param>
        /// <param name="by"></param>
        /// <param name="operation"></param>
        /// <param name="maxRetries"></param>
        /// <returns>A <see cref="T:bool">boolean</see> value</returns>
        public bool ExecuteOperationOnWebElement(WebControlBase element,
            By by,
            Action<WebControlBase> operation,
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
                    element = seleniumBase.GetElement<WebControlBase>(by);
                }

                retries++;
            }

            return false;
        }

        /// <summary>
        /// Repeats conditional logic to find an element that is expected to be visible on the page
        /// using the specified <see cref="T:OpenQA.Selenium.By">By</see> locator mechanism, otherwise
        /// throws a WebDriverTimeout exception
        /// </summary>
        /// <param name="by"></param>
        /// <param name="timeOutMs"></param>
        /// <param name="pollingIntervalMs"></param>
        /// <returns>An <see cref="T:OpenQA.Selenium.IWebElement">IWebElement</see> interface that represents an HTML element.</returns>
        public IWebElement FindVisibleElement(By by,
            ApplicationTimeouts? timeOutMs = null,
            ApplicationTimeouts? pollingIntervalMs = null)
        {
            var timeout = timeOutMs ?? ApplicationTimeouts.Medium;
            var pollInterval = pollingIntervalMs ?? ApplicationTimeouts.Fast;

            by.WaitUntilVisible(seleniumBase, timeout, pollInterval);
            return seleniumBase
                .WebDriver
                .FindElements(by)
                .First(e => e.Displayed);
        }

        /// <summary>
        /// Executes a forward mouse click on the current page
        /// </summary>
        public void ForwardMouseClick()
        {
            var driver = seleniumBase.WebDriver.WrappedDriver;
            var mouse = new PointerInputDevice(PointerKind.Mouse, "default mouse");
            var actionBuilder = new ActionBuilder()
                .AddAction(mouse.CreatePointerDown(MouseButton.Forward))
                .AddAction(mouse.CreatePointerUp(MouseButton.Forward));

            ((IActionExecutor)driver).PerformActions(actionBuilder.ToActionSequenceList());
        }

        /// <summary>
        /// Apply conditional logic to wait until an alert is present then switches to the
        /// currently active modal dialog for this particular driver instance.
        /// </summary>
        /// <param name="timeoutMs"></param>
        /// <param name="pollIntervalMs"></param>
        /// <returns>A handle to the modal dialog.</returns>
        /// /// <exception cref="WebDriverTimeoutException"></exception>
        public IAlert GetAlert(ApplicationTimeouts timeoutMs,
            ApplicationTimeouts pollIntervalMs)
        {
            seleniumBase.WaitUntilAlertIsVisible(timeoutMs, pollIntervalMs);
            return seleniumBase.WebDriver?.SwitchTo().Alert()!;
        }

        /// <summary>
        /// The <see cref='Process'/> component that is associated with the current browser instance
        /// </summary>
        /// <returns>A <see cref="Process"/></returns>
        public Process GetBrowserProcessByName()
        {
            var processName = seleniumBase.DriverType.GetBrowserProcessName();
            var startTime = seleniumBase.AssemblyInitialized
                ? seleniumBase.AssemblyStartTime
                : seleniumBase.TestStartTime;

            var process = Process
                .GetProcessesByName(processName)
                .FirstOrDefault(p => p.MainWindowHandle != IntPtr.Zero && p.StartTime >= startTime);

            if (process != null)
            {
                return process ??
                       throw new InvalidOperationException($"No browser process found with name '{processName}'");
            }

            {
                // Fallback: try to get any browser process with a main window handle
                process = Process
                    .GetProcessesByName(processName)
                    // Last resort: get any process by name
                    .FirstOrDefault(p => p.MainWindowHandle != IntPtr.Zero) ?? Process.GetProcessesByName(processName).FirstOrDefault();
            }

            return process ?? throw new InvalidOperationException($"No browser process found with name '{processName}'");
        }

        /// <summary>
        /// Calls a JavaScript to get the zoom level of the current tab
        /// </summary>
        public string GetBrowserZoom() => seleniumBase.WebDriver.ExecuteJavascript("return document.body.style.zoom;").ToString()!;

        /// <summary>
        /// Finds an element using the specified <see cref="T:OpenQA.Selenium.By">By</see> locator
        /// mechanism , otherwise throws a NoSuchElementException exception
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="findsBy"></param>
        /// <returns>An <see cref="IList{T}">IList</see> collection of elements of generic type T</returns>
        /// <exception>Throws a <see cref="T:OpenQA.Selenium.NoSuchElementException">NoSuchElementException</see>> when not found</exception>
        public T GetElement<T>(By findsBy)
        {
            var element = seleniumBase.WebDriver.GetElement(findsBy);
            return (T)Activator.CreateInstance(typeof(T), element, seleniumBase)!;
        }

        /// <summary>
        /// Get a collection of elements using the specified locator
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="parent"></param>
        /// <param name="by"></param>
        /// <returns>An <see cref="IList{T}">IList</see> collection</returns>
        /// <exception>Throws a <see cref="T:OpenQA.Selenium.NoSuchElementException">NoSuchElementException</see>> when not found</exception>
        public ICollection<T> GetElements<T>(IWebElement parent, By by)
        {
            var elements = parent.FindElements(by);
            var err = $"Could not find any children/descendants of the parent element of the type '{typeof(T).Name}' with the locator \"{by.Criteria}\"! {ValidLocatorStatement}";

            return elements.IsEmpty()
                ? throw new NoSuchElementException(err)
                : elements.CreateWebControls<T>(seleniumBase);
        }

        /// <summary>
        /// Get a collection of elements using the specified locator
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="by"></param>
        /// <param name="control"></param>
        /// <returns>An <see cref="IList{T}">IList</see> collection</returns>
        /// <exception>Throws a <see cref="T:OpenQA.Selenium.NoSuchElementException">NoSuchElementException</see>> when not found</exception>
        public ICollection<T> GetElements<T>(By by,
            WebControlBase? control = null)
        {
            var parent = control?.WrappedElement;
            var elements = parent is null
                ? seleniumBase.WebDriver.FindElements(by)
                : parent.FindElements(by);
            var err = parent is null
                ? $"Could not find any elements of the type '{typeof(T).Name}' with the locator \"{by.Criteria}\"! {ValidLocatorStatement}"
                : $"Could not find any children/descendants of the parent element of the type '{typeof(T).Name}' with the locator \"{by.Criteria}\"! {ValidLocatorStatement}";

            return elements.IsEmpty()
                ? throw new NoSuchElementException(err)
                : elements.CreateWebControls<T>(seleniumBase);
        }

        /// <summary>
        /// Gets a reference to the interface through which the user can manipulate JavaScript alerts.
        /// </summary>
        /// <param name="timeout"></param>
        /// <param name="delay"></param>
        /// <returns>A handle to the dialog.</returns>
        public IAlert? GetVisibleAlert(ApplicationTimeouts timeout = ApplicationTimeouts.Quick,
            ApplicationTimeouts delay = ApplicationTimeouts.SuperFast)
        {
            try
            {
                return seleniumBase.GetAlert(timeout, delay);
            } catch (WebDriverTimeoutException)
            {
                return null;
            } catch (NoAlertPresentException)
            {
                return null;
            } catch (UnhandledAlertException)
            {
                return null;
            }
        }

        /// <summary>
        /// Finds all visible elements by text
        /// </summary>
        /// <param name="by"></param>
        /// <param name="text"></param>
        /// <returns>An <see cref="IEnumerable{T}">IEnumerable</see> collection of <see cref="T:OpenQA.Selenium.IWebElement">IWebElement</see> interfaces</returns>
        public IList<IWebElement> GetVisibleElementsByText(By by, string text)
        {
            using (new ImplicitWaitManager(seleniumBase))
            {
                return [.. seleniumBase.WebDriver.FindElements(by).Where(e => e.Displayed && e.Text.HasValue(text))];
            }
        }

        /// <summary>
        /// Invoke an action that encapsulates a method that has no parameters and does
        /// not return a value, then wait for the angular page to finish loading
        /// </summary>
        /// <param name="pageTransitionAction"></param>
        public void InvokeActionAndWaitForAngularPageToLoad(Action pageTransitionAction)
        {
            var by = By.TagName("body");
            var driver = seleniumBase.WebDriver;
            var innerHtml = driver.GetElement<ElementBase>(by, seleniumBase).InnerHtml;
            var condition = new Func<IWebDriver, bool>(d => d.GetElement<ElementBase>(by, seleniumBase).InnerHtml != innerHtml);

            pageTransitionAction.Invoke();
            seleniumBase.WaitFor(condition, seleniumBase.ShortTimeout);
            seleniumBase.WaitForPageToLoad();
        }

        /// <summary>
        /// Invoke an action that encapsulates a method that has no parameters and
        /// does not return a value, then repeat the <paramref name="condition"/> 
        /// until the logic is met or a timeout exception occurs
        /// </summary>
        /// <param name="action"></param>
        /// <param name="condition"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        public void InvokeActionAndWaitForCondition(Action action,
            Func<IWebDriver, bool> condition,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.Fast)
        {
            action.Invoke();
            seleniumBase.WaitFor(condition, timeout, pollInterval);
        }

        /// <summary>
        /// Use Javascript to determine whether JQuery is defined
        /// </summary>
        /// <returns>A boolean (<see langword="true"/> or <see langword="false"/>) value.</returns>
        public bool JQueryIsUnDefined() => seleniumBase.WebDriver.ExecuteJavascript<bool>("return (typeof jQuery === 'undefined');");

        /// <summary>
        /// Moves the mouse to the specified offset of the last known mouse coordinates.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void MoveByOffset(int x, int y)
        {
            var driver = seleniumBase.WebDriver;
            new Actions(driver).MoveByOffset(x, y).Build().Perform();
        }

        /// <summary>
        /// Moves the mouse from the upper left corner to the specified coordinates of
        /// the current viewport by the provided offset, then clicks the mouse.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void MoveByOffsetAndClick(int x, int y)
        {
            var driver = seleniumBase.WebDriver;
            new Actions(driver)
                .MoveByOffset(x, y)
                .Click()
                .Build()
                .Perform();
        }

        /// <summary>
        /// Moves the mouse from the upper left corner of the current viewport by the provided offset.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void MoveToLocation(int x, int y)
        {
            var driver = seleniumBase.WebDriver;
            new Actions(driver)
                .MoveToLocation(x, y)
                .Build()
                .Perform();
        }

        /// <summary>
        /// Moves the mouse from the upper left corner to the specified coordinates of
        /// the current viewport, then clicks the mouse.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void MoveToLocationAndClick(int x, int y)
        {
            var driver = seleniumBase.WebDriver;
            new Actions(driver)
                .MoveToLocation(x, y)
                .Click()
                .Build()
                .Perform();
        }

        /// <summary>
        /// Creates a pointer move action to an absolute coordinate.
        /// </summary>
        /// <param name="xOffset"></param>
        /// <param name="yOffset"></param>
        public void MoveToPointInViewport(int xOffset,
            int yOffset)
        {
            var driver = seleniumBase.WebDriver.WrappedDriver;
            var mouse = new PointerInputDevice(PointerKind.Mouse, "default mouse");
            var actionBuilder = new ActionBuilder()
                .AddAction(mouse.CreatePointerMove(CoordinateOrigin.Viewport, xOffset, yOffset, TimeSpan.Zero));

            ((IActionExecutor)driver).PerformActions(actionBuilder.ToActionSequenceList());
        }

        /// <summary>
        /// Wrapper for NavigateTo method that sets the URL the browser is currently displaying.
        /// </summary>
        /// <param name="uri">Uniform Resource Indicator used to instruct the driver to navigate the browser to a specified location</param>
        /// <param name="pageLoad">Optional parameter used to temporarily update the page load timeout for long loading page</param>
        public void NavigateToUri(
            Uri uri,
            ApplicationTimeouts? pageLoad = null) => NavigateTo(seleniumBase, uri.AbsoluteUri, pageLoad);

        /// <summary>
        /// Wrapper for NavigateTo method that sets the URL the browser is currently displaying.
        /// </summary>
        /// <param name="url"><see cref="string">Address</see>/> used to instruct the driver to navigate the browser to a specified location</param>
        /// <param name="pageLoad"></param>
        public void NavigateToUrl(
            string url,
            ApplicationTimeouts? pageLoad = null) => NavigateTo(seleniumBase, url, pageLoad);

        /// <summary>
        /// opens a new browser tab with the specified URL, then switches to the new tab
        /// </summary>
        /// <param name="url"></param>
        public void OpenLinkInNewTab(string url)
        {
            var driver = seleniumBase.WebDriver;
            var hWndCount = driver.WindowHandles.Count;
            var jScript = $"window.open('{url}');";
            var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > hWndCount);

            driver.ExecuteJavascript(jScript);
            seleniumBase.WaitFor(waitFor, seleniumBase.MediumShortTimeout, seleniumBase.SuperFastTimeout);
            driver.SwitchTo().Window(driver.WindowHandles.Last());
        }

        /// <summary>
        /// Wrapper that uses JavaScript to open a blank page in a new tab then
        /// switches to the new tab, returning a new instance of <see cref="EventFiringWebDriver"/>.
        /// </summary>
        /// <returns><see cref="EventFiringWebDriver"/></returns>
        public EventFiringWebDriver OpenNewTab()
        {
            const string script = "window.open('about:blank');";
            var driver = seleniumBase.WebDriver;
            var handles = driver.WindowHandles.ToList();
            var hWndCount = handles.Count;
            var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > hWndCount);

            driver.ExecuteJavascript(script);
            seleniumBase.WaitFor(waitFor, ApplicationTimeouts.SuperShort, ApplicationTimeouts.SuperFast);
            var wnd = driver.WindowHandles.Except(handles).First();

            driver.SwitchTo().Window(wnd);
            return new EventFiringWebDriver(driver);
        }

        /// <summary>
        /// Starts monitoring JavaScript engine events and collects uncaught exception messages.
        /// </summary>
        /// <param name="messages">Receives the list of uncaught JavaScript exception messages. Lock the list when reading it while monitoring is active.</param>
        /// <returns>The started monitor. Stop and dispose it when it is no longer needed.</returns>
        public IJavaScriptEngine StartJavaScriptEngineMonitor(ref List<string> messages)
        {
            var list = new List<string>();
            var monitor = new JavaScriptEngine(seleniumBase.WebDriver.WrappedDriver);

            monitor.JavaScriptExceptionThrown += (_, e) =>
            {
                lock (list)
                {
                    list.Add(e.Message);
                }
            };
            try
            {
                monitor.StartEventMonitoring().GetAwaiter().GetResult();
            } catch (WebDriverException ex)
            {
                monitor.Dispose();
                throw new TestException("Unable to start the JavaScript engine monitor. " +
                    "Check that the browser, browser driver, and Selenium.WebDriver package support compatible DevTools versions. " +
                    $"Selenium reported: {ex.Message} {ex.InnerException?.Message}", ex);
            } catch
            {
                monitor.Dispose();
                throw;
            }
            messages = list;
            return monitor;
        }

        /// <summary>
        /// Repeatedly applies the <paramref name="condition"/> function until one of the following
        /// occurs:
        /// <para>
        /// <list type="bullet">
        /// <item>the function returns neither null nor false</item>
        /// <item>the function throws an exception that is not in the list of ignored exception types</item>
        /// <item>the timeout expires</item>
        /// </list>
        /// </para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="condition"></param>
        /// <param name="timeout"></param>
        /// <param name="interval"></param>
        /// <param name="exception"></param>
        /// <param name="failOnError"></param>
        public void WaitFor<T>(Func<T> condition,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts interval = ApplicationTimeouts.Short,
            string exception = "the specified condition was not met before the expiration of the timeout!",
            bool failOnError = true)
        {
            try
            {
                using var fluent = seleniumBase.FluentWaitBuilder(timeout, interval, exception, failOnError);
                fluent.Wait.Until(_ => condition);
            } catch (WebDriverTimeoutException wte)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{exception}\n{wte.Message}");

                if (failOnError)
                {
                    throw;
                }
            } catch (Exception e)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{e.HResult}\n{e.Message}");
                throw;
            }
        }

        /// <summary>
        /// Repeatedly applies the <paramref name="condition"/> function until one of the following
        /// occurs:
        /// <para>
        /// <list type="bullet">
        /// <item>the function returns neither null nor false</item>
        /// <item>the function throws an exception that is not in the list of ignored exception types</item>
        /// <item>the timeout expires</item>
        /// </list>
        /// </para>
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="timeout"></param>
        /// <param name="interval"></param>
        /// <param name="exception"></param>
        /// <param name="failOnError"></param>
        public void WaitFor<TInput, TResult>(Func<TInput, TResult> condition,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts interval = ApplicationTimeouts.Short,
            string exception = "the specified condition was not met before the expiration of the timeout!",
            bool failOnError = true)
        {
            try
            {
                using var fluent = seleniumBase.FluentWaitBuilder(timeout, interval, exception, failOnError);
                fluent.Wait.Until(_ => condition);
            } catch (WebDriverTimeoutException wte)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{exception}\n{wte.Message}");
                if (failOnError)
                {
                    throw;
                }
            } catch (Exception e)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{e.HResult}\n{e.Message}");
                throw;
            }
        }

        /// <summary>
        /// Repeatedly applies the <paramref name="condition"/> function until one of the following
        /// occurs:
        /// <para>
        /// <list type="bullet">
        /// <item>the function returns neither null nor false</item>
        /// <item>the function throws an exception that is not in the list of ignored exception types</item>
        /// <item>the timeout expires</item>
        /// </list>
        /// </para>
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="timeout"></param>
        /// <param name="interval"></param>
        /// <param name="exception"></param>
        /// <param name="failOnError"></param>
        public void WaitFor(Func<IWebDriver, bool> condition,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts interval = ApplicationTimeouts.Short,
            string exception = "the specified condition was not met before the expiration of the timeout!",
            bool failOnError = true)
        {
            try
            {
                using var fluent = seleniumBase.FluentWaitBuilder(timeout, interval, exception, failOnError);
                fluent.Wait.Until(condition);
            } catch (WebDriverTimeoutException wte)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{exception}\n{wte.Message}");
                if (failOnError)
                {
                    throw;
                }
            } catch (Exception e)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{e.HResult}\n{e.Message}");
                throw;
            }
        }

        /// <summary>
        /// Repeatedly applies the <paramref name="condition"/> function until one of the following
        /// occurs:
        /// <para>
        /// <list type="bullet">
        /// <item>the function returns neither null nor false</item>
        /// <item>the function throws an exception that is not in the list of ignored exception types</item>
        /// <item>the timeout expires</item>
        /// </list>
        /// </para>
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="timeout"></param>
        /// <param name="interval"></param>
        /// <param name="exception"></param>
        /// <param name="failOnError"></param>
        public void WaitFor(Func<IWebDriver, IWebDriver> condition,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts interval = ApplicationTimeouts.Short,
            string exception = "the specified condition was not met before the expiration of the timeout!",
            bool failOnError = true)
        {
            try
            {
                using var fluent = seleniumBase.FluentWaitBuilder(timeout, interval, exception, failOnError);
                fluent.Wait.Until(condition);
            } catch (WebDriverTimeoutException wte)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{exception}\n{wte.Message}");
                if (failOnError)
                {
                    throw;
                }
            } catch (Exception e)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{e.HResult}\n{e.Message}");
                throw;
            }
        }

        /// <summary>
        /// Using fluent waits, repeat logic until to query for when Angular
        /// finishes processing current requests
        /// </summary>
        public void WaitForAngular()
        {
            seleniumBase.WaitUntilJQueryIsReady();
            seleniumBase.WaitUntilAngularIsReady();
        }

        /// <summary>
        /// Using a fluent wait, repeat <paramref name="condition"/> logic until condition is
        /// met, or timeout exception occurs
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="condition"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="pollingInterval"></param>
        /// <param name="message"></param>
        /// <param name="failOnError"></param>
        /// <returns>An instance of <typeparamref name="T"/>; otherwise, the default value of <typeparamref name="T"/>.</returns>
        public T WaitForCondition<T>(Func<IWebDriver, T?> condition,
            ApplicationTimeouts timeoutMs = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Short,
            string message = "the specified condition was not met before the expiration of the timeout!",
            bool failOnError = true)
        {
            using var fluent = seleniumBase.FluentWaitBuilder(timeoutMs, pollingInterval, message, failOnError);
            return fluent.Wait.Until(condition);
        }

        /// <summary>
        /// Using a fluent wait, repeat <paramref name="condition"/> logic until condition is
        /// met, or timeout exception occurs
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="pollingInterval"></param>
        /// <param name="message"></param>
        /// <param name="failOnError"></param>
        public void WaitForCondition(Func<IWebDriver, IWebElement> condition,
            ApplicationTimeouts timeoutMs = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Short,
            string message = "the specified condition was not met before the expiration of the timeout!",
            bool failOnError = true)
        {
            using var fluent = seleniumBase.FluentWaitBuilder(timeoutMs, pollingInterval, message, failOnError);
            fluent.Wait.Until(condition);
        }

        /// <summary>
        /// Using a fluent wait, repeat <paramref name="condition"/> logic, ignoring specified exception
        /// until condition is met, or timeout exception occurs
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="ignoredExceptions"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="pollingInterval"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool WaitForConditionIgnoringExceptions(Func<IWebDriver, bool> condition,
            Type[]? ignoredExceptions = null,
            ApplicationTimeouts timeoutMs = ApplicationTimeouts.PageLoad,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast,
            string message = "the specified condition was not met before the expiration of the timeout!")
        {
            try
            {
                using var fluent = seleniumBase.FluentWaitBuilder(timeoutMs, pollingInterval, message);

                ignoredExceptions ??= [typeof(NoSuchElementException), typeof(StaleElementReferenceException)];
                fluent.Wait.IgnoreExceptionTypes(ignoredExceptions);
                return fluent.Wait.Until(condition);
            } catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Uses Javascript to first determine if JQuery is defined, then ultimately
        /// whether JQuery has finished loading
        /// </summary>
        public void WaitForJQueryToLoad()
        {
            try
            {
                const string jScript = "return (jQuery || {}).active === 0;";
                var condition = new Func<EventFiringWebDriver, bool>(d => d.ExecuteJavascript<bool>(jScript) is false);

                if (seleniumBase.WebDriver.ExecuteJavascript<bool>(jScript))
                {
                    return;
                }

                seleniumBase.WaitFor(condition);
                seleniumBase.WriteEvent(LogEventType.Information, "jQuery has finished loading", false);
            } catch (WebDriverException)
            {
                seleniumBase.WriteEvent(LogEventType.Information, "jQuery does not exist/is undefined on this page!", false);
            }
        }

        /// <summary>
        /// Use Javascript query the loading state of the document. When the value of this property
        /// </summary>
        /// <param name="defaultWaitTime"></param>
        /// <exception cref="WebDriverTimeoutException"></exception>
        public void WaitForPageIdleState(ApplicationTimeouts defaultWaitTime = ApplicationTimeouts.Quick)
        {
            var condition = new Func<IWebDriver, bool>(d => d.GetDocumentReadyState() == "complete");
            seleniumBase.WaitFor(condition, defaultWaitTime);
        }

        /// <summary>
        /// Use Javascript to query the loading state of the document.
        /// </summary>
        /// <param name="throwExceptionOnError"></param>
        /// <param name="filter"></param>
        /// <exception cref="WebDriverException"></exception>
        public void WaitForPageToLoad(
            bool throwExceptionOnError = true,
            Func<LogEntry, bool>? filter = null)
        {
            var driver = seleniumBase.WebDriver;

            driver.SwitchTo().ActiveElement();
            seleniumBase.WaitUntilDocumentIsReady();
            seleniumBase.WaitForAngular();
            seleniumBase.CheckBrowserLogsForErrors(throwExceptionOnError, filter);

            var message = driver.GetUnloadedPageResources();

            if (message.IsNullOrEmpty() || message.Contains("typeof $ === undefined"))
            {
                return;
            }

            throw new WebDriverException(message);
        }

        /// <summary>
        /// Use FluentWait to wait until an element is stale in the DOM
        /// </summary>
        /// <param name="element"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="pollingInterval"></param>
        public void WaitForStaleElement(IWebElement element,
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
        /// Wait until mobile element is  no longer attached to the DOM.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="pollingInterval"></param>
        public void WaitForStaleMobileElement(IMobileElement element,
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
        /// Repeats conditional logic until the specified condition is met, otherwise a
        /// timeout exception
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="timeout"></param>
        /// <param name="interval"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool WaitUntil(Func<IWebDriver, bool> condition,
            ApplicationTimeouts timeout = ApplicationTimeouts.PageLoad,
            ApplicationTimeouts interval = ApplicationTimeouts.Fast,
            string message = "the specified condition was not met before the expiration of the timeout!")
        {
            using var fluent = seleniumBase.FluentWaitBuilder(timeout, interval, message);
            return fluent.Wait.Until(condition);
        }

        /// <summary>
        /// Repeats conditional logic to checks if an active modal dialog exists for current driver instance.
        /// </summary>
        /// <param name="timeoutMs"></param>
        /// <param name="pollingInterval"></param>
        /// <exception cref="WebDriverTimeoutException"></exception>
        public void WaitUntilAlertIsPresent(ApplicationTimeouts timeoutMs,
            ApplicationTimeouts pollingInterval)
        {
            try
            {
                if (seleniumBase.WebDriver is null)
                {
                    throw new WebDriverException("The current instance of IWebDriver is null!");
                }

                using var fluent = seleniumBase.FluentWaitBuilder(timeoutMs, pollingInterval);
                fluent.Wait.Until(d => d.AlertIsVisible());
            } catch (WebDriverTimeoutException)
            {
                //ignored
            } catch (Exception)
            {
                //ignored
            }
        }

        /// <summary>
        /// Repeats conditional logic to determine when an active modal dialog
        /// exists for current driver instance, otherwise a timeout exception.
        /// </summary>
        /// <param name="timeout"></param>
        /// <param name="interval"></param>
        /// <param name="message"></param>
        /// <param name="failOnError"></param>
        public void WaitUntilAlertIsVisible(ApplicationTimeouts timeout = ApplicationTimeouts.MediumLong,
            ApplicationTimeouts interval = ApplicationTimeouts.Fast,
            string message = "the specified condition was not met before the expiration of the timeout!",
            bool failOnError = true)
        {
            using var fluent = seleniumBase.FluentWaitBuilder(timeout, interval, message, failOnError);
            fluent.Wait.Until(d => d.AlertIsVisible());
        }

        /// <summary>
        /// Use a series of Javascript queries to check that angular is defined, and if so,
        /// when background processes have completed
        /// </summary>
        public void WaitUntilAngularIsReady()
        {
            try
            {
                var driver = seleniumBase.WebDriver;
                var steps = new List<KeyValuePair<int, string>>
                {
                    new(0, "return typeof angular === 'undefined';"),
                    new(1, "return window.angular !== undefined"),
                    new(2, "return window.getAllAngularTestabilities() !== 'undefined';"),
                };

                foreach (var (index, value) in steps)
                {
                    switch (index)
                    {
                        case 0 when driver.ExecuteJavascript<bool>(value):
                            return;
                        case 1 when driver.ExecuteJavascript<bool>(value):
                            seleniumBase.WaitWhileAngularLegacyComponentsAreLoading();
                            break;
                        case 2 when driver.ExecuteJavascript<bool>(value):
                            seleniumBase.WaitWhileAngularComponentsAreLoading();
                            break;
                    }
                }
            } catch (Exception ex)
            {
                seleniumBase.WriteEvent(LogEventType.Information, $"{ex}");
            }
        }

        /// <summary>
        /// Use Javascript to query the readyState property which returns the (loading) status of the current document.
        /// </summary>
        public void WaitUntilDocumentIsReady()
        {
            const string message = "the required document readyState condition was not met before the expiration of the timeout!";
            var driver = seleniumBase.WebDriver;
            var jsReady = driver.ExecuteJavascript<string>("return document.readyState") == "complete";
            var wait = new Func<IWebDriver, bool>(d => d.ExecuteJavascript<string>("return document.readyState") == "complete");

            if (jsReady)
            {
                return;
            }

            seleniumBase.WriteEvent(LogEventType.Information, "The DOM document is loading...");
            seleniumBase.WaitFor(wait, exception: message);
        }

        /// <summary>
        /// Repeat conditional logic to query for when JQuery is no longer active
        /// </summary>
        public void WaitUntilJQueryIsReady()
        {
            try
            {
                if (seleniumBase.JQueryIsUnDefined())
                {
                    return;
                }

                seleniumBase.WaitForJQueryToLoad();
            } catch (Exception ex)
            {
                seleniumBase.WriteEvent(LogEventType.Exception, $"{ex}");
            }
        }

        /// <summary>
        /// Wait until an element is no longer attached to the DOM.
        /// </summary>
        /// <param name="by"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilStale(By by,
            ApplicationTimeouts timeoutMs = ApplicationTimeouts.MediumLong,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            using var fluent = seleniumBase.FluentWaitBuilder(timeoutMs, pollingInterval);

            fluent.Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            fluent.Wait.Until(d => !d.GetElements(by).Any());
        }

        /// <summary>
        /// Repeat conditional logic until the current angular page has finished loading
        /// </summary>
        public void WaitWhileAngularComponentsAreLoading()
        {
            try
            {
                var driver = seleniumBase.WebDriver;
                var scripts = new[]
                {
                    "return window.getAllAngularTestabilities()[0]._ngZone.isStable",
                    "return window.getAllAngularTestabilities()[0]._ngZone.hasPendingMicrotasks === false"
                };

                if (scripts.Any(script => driver.ExecuteJavascript<bool>(script)))
                {
                    return;
                }

                seleniumBase.WaitWhileAngularPageLoads();
                seleniumBase.WriteEvent(LogEventType.Debug, "Angular has completed all pending tasks for the current page");
            } catch (Exception ex)
            {
                seleniumBase.WriteEvent(LogEventType.Warning, ex.Message);
            }
        }

        /// <summary>
        /// Wait while legacy angular components (AngularJS v1) are loading
        /// </summary>
        public void WaitWhileAngularLegacyComponentsAreLoading()
        {
            try
            {
                var driver = seleniumBase.WebDriver;
                var angularInjectorUnDefined = driver.ExecuteJavascript<bool>("return angular.element(document).injector() === undefined");

                if (angularInjectorUnDefined)
                {
                    return;
                }

                seleniumBase.WaitWhileAngularLoads();
            } catch (Exception)
            {
                seleniumBase.WriteEvent(LogEventType.Debug, "There are no legacy Angular components running on this web page!");
            }
        }

        /// <summary>
        /// Repeat conditional logic until the current angular page has finished loading
        /// </summary>
        public void WaitWhileAngularLoads()
        {
            try
            {
                const string js = "return angular.element(document).injector().get('$http').pendingRequests.length === 0";
                var condition = new Func<IWebDriver, bool>(d => d.ExecuteJavascript<bool>(js));

                seleniumBase.WaitFor(() => condition);
            } catch (WebDriverException)
            {
                // ignored...
            }
        }

        /// <summary>
        /// Repeat conditional logic until the current angular page has finished loading
        /// </summary>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        public void WaitWhileAngularPageLoads(ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
        {
            string message;

            try
            {
                var condition = new Func<IWebDriver, bool>(ExpectedConditions.AngularHasFinishedLoading());

                message = "Angular is in use by the current page but has failed to become idle within the specified timeout!";
                seleniumBase.WaitFor(condition, timeout, pollInterval, exception: message);
            } catch (Exception)
            {
                var condition = new Func<IWebDriver, bool>(d => d.GetDocumentReadyState() == "complete");

                message = "the required document readyState condition was not met before the expiration of the timeout!";
                seleniumBase.WaitFor(() => condition, exception: message);
            }
        }
    }

    private const string ValidLocatorStatement = "Verify the locator is valid and that the control exists on the page.";

    private static void NavigateTo(
        SeleniumBase seleniumBase,
        string url,
        ApplicationTimeouts? timeout = null)
    {
        try
        {
            switch (seleniumBase.AutomationTestType)
            {
                case AutomationTestTypes.WEB or AutomationTestTypes.WEB_NO_ASSEM_INIT:
                    if (timeout is not null)
                    {
                        var driver = seleniumBase.WebDriver;
                        var pageLoad = driver.Manage().Timeouts().PageLoad;

                        driver.Manage().Timeouts().PageLoad = TimeSpan.FromMilliseconds((int)timeout);
                        driver.Navigate().GoToUrl(url);
                        driver.Manage().Timeouts().PageLoad = pageLoad;
                    } else
                    {
                        seleniumBase.WebDriver.Navigate().GoToUrl(url);
                    }

                    break;
            }

            seleniumBase.WriteEvent(LogEventType.Information, $"The browser hsa completed navigating to \"{url}\"");
        } catch (Exception)
        {
            seleniumBase.WriteEvent(LogEventType.Exception, $"An exception occurred while navigating to \"{url}\"!");
            throw;
        }
    }
}
