using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using LogLevel = OpenQA.Selenium.LogLevel;

namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// web driver extension methods
/// </summary>
public static class WebDriverExtensions
{
    extension(IWebDriver driver)
    {
        /// <summary>
        /// Checks if an active modal dialog exists for current driver instance.
        /// </summary>
        /// <returns>A <see cref="System.Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
        public bool AlertIsVisible()
        {
            try
            {
                driver?.SwitchTo().Alert();
                return true;
            } catch (NoAlertPresentException)
            {
                return false;
            } catch (UnhandledAlertException)
            {
                return true;
            }
        }

        /// <summary>
        /// Checks whether the browser uses native events.
        /// </summary>
        /// <returns>A <see cref="bool"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
        public bool AreNativeEventsEnabled()
        {
            var capabilitiesDriver = driver as IHasCapabilities;
            return capabilitiesDriver is not null &&
                   capabilitiesDriver.Capabilities.HasCapability(CapabilityType.HasNativeEvents) &&
                   (bool)capabilitiesDriver.Capabilities.GetCapability(CapabilityType.HasNativeEvents)!;
        }

        /// <summary>
        /// Executes JavaScript in the context of the currently selected frame or window.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The ExecuteScript method executes JavaScript
        /// in the context of the currently selected frame or window. This means that "document"
        /// will refer to the current document. If the script has a return value, then the following
        /// steps will be taken:
        /// </para>
        /// <para>
        /// <list type="bullet">
        /// <item><description>For an HTML element, this method returns a <see cref="T:OpenQA.Selenium.IWebElement" /></description></item>
        /// <item><description>For a number, a <see cref="T:System.Int64" /> is returned</description></item>
        /// <item><description>For a boolean, a <see cref="T:System.Boolean" /> is returned</description></item>
        /// <item><description>For all other cases a <see cref="T:System.String" /> is returned.</description></item>
        /// <item><description>For an array,we check the first element, and attempt to return a
        /// <see cref="T:System.Collections.Generic.List`1" /> of that type, following the rules above. Nested lists are not
        /// supported.</description></item>
        /// <item><description>If the value is null or there is no return value,
        /// <see langword="null" /> is returned.</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Arguments must be a number (which will be converted to a <see cref="T:System.Int64" />),
        /// a <see cref="T:System.Boolean" />, a <see cref="T:System.String" /> or a <see cref="T:OpenQA.Selenium.IWebElement" />,
        /// or a <see cref="T:OpenQA.Selenium.IWrapsElement" />.
        /// An exception will be thrown if the arguments do not meet these criteria.
        /// The arguments will be made available to the JavaScript via the "arguments" magic
        /// variable, as if the function were called via "Function.apply"
        /// </para>
        /// </remarks>
        /// <param name="script"></param>
        /// <param name="args"></param>
        public object ExecuteJavascript(
            string script,
            params object[] args) => driver.GetJavascriptExecutor().ExecuteScript(script, args);

        /// <summary>
        /// Executes JavaScript in the context of the currently selected frame or window.
        /// </summary>
        /// <param name="script"></param>
        /// <param name="args"></param>
        /// <returns>The object specified by generic type parameter T</returns>
        public T ExecuteJavascript<T>(
            string script,
            params object[] args)
        {
            if (script.DoesNotHaveValue("return"))
            {
                throw new ArgumentException($"Cannot return a type when no return statement exists in the script \"{script}\"");
            }

            try
            {
                return (T)driver.GetJavascriptExecutor().ExecuteScript(script, args);
            } catch (Exception ex)
            {
                switch (true)
                {
                    case { } when ex is InvalidCastException:
                        throw new InvalidCastException($"Exception executing Javascript '{script}': {ex}");
                    case { } when ex.Message.Contains("UnexpectedJavaScriptError"):
                        return default;
                }

                throw;
            }
        }

        /// <summary>
        /// Use Javascript to query the loading state of the document. When the value of this property
        /// changes, a <see href="https://developer.mozilla.org/en-US/docs/Web/API/Document/readystatechange_event">readystatechange</see>
        /// event fires on the document object.
        /// </summary>
        /// <returns></returns>
        public string GetDocumentReadyState()
        {
            const string jScript = "return document.readyState";
            return driver.ExecuteJavascript<string>(jScript);
        }

        /// <summary>
        /// Defines the interface through which the user can execute JavaScript.
        /// </summary>
        /// <returns>An interface through which the user can execute JavaScript</returns>
        public IJavaScriptExecutor GetJavascriptExecutor() => (IJavaScriptExecutor)driver;

        /// <summary>
        /// Sets the size of the outer browser window, including title bars and window borders.
        /// </summary>
        /// <param name="maximize"></param>
        /// <param name="scaleFactor"></param>
        public void SetBrowserWindowSize(bool maximize = true, double scaleFactor = 0.8)
        {
            switch (maximize)
            {
                case true:
                    if (driver.Manage().Window.Position.X <= 0 && driver.Manage().Window.Position.Y <= 0)
                    {
                        return;
                    }

                    driver.Manage().Window.Maximize();
                    return;
                default:
                    var size = driver.Manage().Window.Size;
                    var width = size.Width;
                    var height = size.Height;
                    var screenWidth = width * scaleFactor;
                    var screenHeight = height * scaleFactor;

                    new Action<IWebDriver, Size, Point?>(ResizeAction).Invoke(driver, new Size((int)screenWidth, (int)screenHeight), null);
                    break;
            }
        }

        /// <summary>
        /// Use Javascript to set the latitude and longitude of the browser under test
        /// </summary>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        public void SetGeographicLocation(double latitude, double longitude)
        {
            var script = $"window.navigator.geolocation.getCurrentPosition = function(success) {{ var position = {{ 'coords': {{ 'latitude': '{latitude}', 'longitude': '{longitude}'}}}}; success(position);}}";
            driver.ExecuteJavascript(script);
        }

        /// <summary>
        /// To simulate mouse leaving web page, use JavaScript to trigger mouseleave event
        /// </summary>
        public void TriggerMouseleaveEvent()
        {
            const string script = "var event = new MouseEvent('mouseleave', {view: window, bubbles: true, cancelable: true}); document.body.dispatchEvent(event);";
            driver.ExecuteJavascript(script);
        }

        /// <summary>
        /// Uses JavaScript to get the number of pixels required to scroll to the top of the page
        /// </summary>
        /// <returns>A <see cref="T:System.Double">double-precision floating-point number</see>/></returns>
        public double GetScrollTop() => double.Parse(driver.GetJavascriptExecutor().ExecuteScript("return document.body.scrollTop;")?.ToString()!, CultureInfo.InvariantCulture);
    }

    extension(SeleniumBase seleniumBase)
    {
        /// <summary>
        /// Gets the set of <see cref="T:OpenQA.Selenium.LogEntry" /> objects for the specified logs.
        /// </summary>
        public void CheckBrowserLogs()
        {
            var driver = seleniumBase.WebDriver;
            var logEntries = driver
                .WrappedDriver
                .Manage()
                .Logs
                .GetLog(LogType.Browser)
                .Where(l => l.Level is LogLevel.Warning or LogLevel.Severe)
                .OrderBy(l => l.Timestamp)
                .ToList();

            logEntries.ForEach(le => seleniumBase.WriteEvent(LogEventType.Debug, $"{le.Timestamp}: {le.Level}  {le.Message}"));
        }

        /// <summary>
        /// Review logs for this driver instance, check for errors.
        /// </summary>
        /// <param name="throwExceptionOnError"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        public bool CheckBrowserLogsForErrors(
            bool throwExceptionOnError = true,
            Func<LogEntry, bool> filter = null)
        {
            var browserLogs = new List<LogEntry>();
            var driver = seleniumBase.WebDriver;
            var errorsToWatch = new[]
            {
                "Invalid Receipt/Delivery header format",
                "the server responded with a status of 502 (Proxy Error)",
                "There was a problem",
                "The underlying provider",
                "status of 4",
                "status of 5",
                "Failed to",
                "Unable to create"
            };
            var logsHaveErrors = false;

            try
            {
                browserLogs.AddRange(driver.Manage().Logs.GetLog(LogType.Browser));
                browserLogs.AddRange(driver.Manage().Logs.GetLog(LogType.Driver));
            } catch
            {
                //IE Driver is buggy - cannot get browser logs. https://github.com/SeleniumHQ/selenium/issues/2831
            }

            // When using local profile, ChromeDriver will search for the url rather than
            // navigate to it. Because some resources cannot be loaded, this generates error
            // messages in the browser log, so we will ignore any of those messages. 
            browserLogs = [.. browserLogs
            .Where(x => !x.Message.HasValue("google") &&
                        !x.Message.HasValue("chrome-search") &&
                        !x.Message.HasValue("status of 404"))];

            if (filter != null)
            {
                browserLogs = [.. browserLogs.Where(filter)];
            }

            browserLogs
                .Where(logs => errorsToWatch.Any(err => logs.Message.HasValue(err)))
                .ForEach(logEntry =>
                {
                    switch (true)
                    {
                        case { } when logEntry.Message.HasValue("Failed to"):
                        case { } when logEntry.Message.HasValue("status of 401"):
                            return;
                        default:
                            var message = $"[{GeneralExtensions.GetCurrentMethod()}] -> Browser Log Error: {logEntry.Level} -- {logEntry.Message}";

                            logsHaveErrors = true;
                            seleniumBase.WriteEvent(LogEventType.Warning, message);
                            break;
                    }
                });

            if (throwExceptionOnError && logsHaveErrors)
            {
                //TODO: Talk to Mike
                //throw new Exception("Errors during page load - Check Standard Out Log for details");
            }

            return logsHaveErrors;
        }

        /// <summary>
        /// Uses powershell to kill running instance of emulator then deletes the avd file
        /// </summary>
        /// <param name="emulatorName"></param>
        public void DestroyEmulator(string emulatorName)
        {
            seleniumBase.WriteEvent(LogEventType.Information, "Ending driver processes!");
            KillEmulator();
            DeleteAvd(seleniumBase, emulatorName);
        }

        /// <summary>
        /// Gets a set of <see cref="T:OpenQA.Selenium.LogEntry"/> objects from the browser log.
        /// Note: log timestamps are recorded as UTC
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>List of <see cref="T:OpenQA.Selenium.LogEntry"/> objects from the log</returns>
        public List<LogEntry> GetBrowserLogs(
            DateTime dt)
        {
            var driver = seleniumBase.WebDriver;
            var logs = driver.WrappedDriver.Manage().Logs;
            return [.. logs
                .GetLog(LogType.Browser)
                .Where(l => l.Timestamp >= dt)
                .OrderBy(l => l.Timestamp)
                .ToList()];
        }

        /// <summary>
        /// Gets the set of <see cref="T:OpenQA.Selenium.LogEntry" /> objects for the specified log type
        /// then prints it line by line to the test log.
        /// </summary>
        /// <param name="logs"></param>
        /// <param name="logTypes"></param>
        public void PrintDriverLogsToConsole(
            ILogs logs,
            IEnumerable<BrowserLogTypes> logTypes)
        {

            logTypes
                .ForEach(logType =>
                {
                    var description = logType.Description();
                    logs.GetLog(description)
                        .ForEach(entry => seleniumBase.WriteEvent(LogEventType.Information, $"{description} => {entry}"));
                });
        }
    }

    extension(IAlert alert)
    {
        /// <summary>
        /// Accepts or Dismisses an alert.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="cancel"></param>
        public void CloseBrowserAlert(
            string value = null,
            bool cancel = true)
        {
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

            ReportLogLevel.INFORMATION.WriteToConsole($"Alert with text \"{text}\" has been handled.");
        }
    }

    extension(EventFiringWebDriver driver)
    {
        /// <summary>
        /// Iterates the window handle collection, closing all but current or specified window.
        /// </summary>
        /// <param name="except"></param>
        public void CloseChildBrowserWindows(string except = null)
        {
            except ??= driver.CurrentWindowHandle;
            var handles = driver.WindowHandles.Except([except]).ToList();

            if (handles.IsEmpty())
            {
                return;
            }

            handles
                .ForEach(handle =>
                {
                    driver.SwitchTo().Window(handle);
                    driver.Close();
                });
            driver.SwitchTo().Window(except);
        }

        /// <summary>
        /// Iterates the window handle collection, closing all but current or specified window.
        /// </summary>
        public void CloseExtraneousWindows()
        {
            if (driver.WindowHandles.Count == 1)
            {
                return;
            }

            var current = driver.CurrentWindowHandle;
            var handles = driver.WindowHandles.Except([current]);

            handles.ForEach(handle => driver.SwitchTo().Window(handle).Close());
            driver.SwitchTo().Window(current);
            driver.Manage().Window.Maximize();
        }

        /// <summary>
        /// Close the current window tab
        /// </summary>
        public void CloseTab()
        {
            var existingWindowHandles = driver.WindowHandles.ToList();
            var handleToClose = driver.CurrentWindowHandle;
            var switchToWindowHandle = existingWindowHandles.Except([handleToClose]).First();

            if (handleToClose != driver.CurrentWindowHandle)
            {
                driver.SwitchTo().Window(handleToClose);
            }

            driver.Close();
            driver.SwitchTo().Window(switchToWindowHandle);
        }

        /// <summary>
        /// Close the specified window
        /// </summary>
        /// <param name="handleToClose"></param>
        public void CloseWindowHandle(string handleToClose)
        {
            if (driver.WindowHandles.FirstOrDefault(h => h.HasValue(handleToClose)).IsNullOrEmpty())
            {
                return;
            }

            var handles = driver.WindowHandles.Except([handleToClose]).ToList();

            if (handles.IsEmpty())
            {
                return;
            }

            driver.SwitchTo().Window(handleToClose);
            driver.Close();
            driver.SwitchTo().Window(handles.First());
            driver.SetBrowserWindowSize(true);
        }

        /// <summary>
        /// Deletes all cookies from the current session
        /// </summary>
        public void DeleteAllCookies() => driver.Manage().Cookies.DeleteAllCookies();

        /// <summary>
        /// Executes JavaScript in the context of the currently selected frame or window.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The ExecuteScript method executes JavaScript
        /// in the context of the currently selected frame or window. This means that "document"
        /// will refer to the current document. If the script has a return value, then the following
        /// steps will be taken:
        /// </para>
        /// <para>
        /// <list type="bullet">
        /// <item><description>For an HTML element, this method returns a <see cref="T:OpenQA.Selenium.IWebElement" /></description></item>
        /// <item><description>For a number, a <see cref="T:System.Int64" /> is returned</description></item>
        /// <item><description>For a boolean, a <see cref="T:System.Boolean" /> is returned</description></item>
        /// <item><description>For all other cases a <see cref="T:System.String" /> is returned.</description></item>
        /// <item><description>For an array,we check the first element, and attempt to return a
        /// <see cref="T:System.Collections.Generic.List`1" /> of that type, following the rules above. Nested lists are not
        /// supported.</description></item>
        /// <item><description>If the value is null or there is no return value,
        /// <see langword="null" /> is returned.</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Arguments must be a number (which will be converted to a <see cref="T:System.Int64" />),
        /// a <see cref="T:System.Boolean" />, a <see cref="T:System.String" /> or a <see cref="T:OpenQA.Selenium.IWebElement" />,
        /// or a <see cref="T:OpenQA.Selenium.IWrapsElement" />.
        /// An exception will be thrown if the arguments do not meet these criteria.
        /// The arguments will be made available to the JavaScript via the "arguments" magic
        /// variable, as if the function were called via "Function.apply"
        /// </para>
        /// </remarks>
        /// <param name="script"></param>
        /// <param name="args"></param>
        public object ExecuteJavascript(
            string script,
            params object[] args) => driver.GetJavascriptExecutor().ExecuteScript(script, args);

        /// <summary>
        /// Executes JavaScript in the context of the currently selected frame or window.
        /// </summary>
        /// <param name="script"></param>
        /// <param name="args"></param>
        /// <returns>The object specified by generic type parameter T</returns>
        public T ExecuteJavascript<T>(
            string script,
            params object[] args) => driver.WrappedDriver.ExecuteJavascript<T>(script, args);

        /// <summary>
        /// Defines the interface through which the user can execute JavaScript.
        /// </summary>
        /// <returns>An interface through which the user can execute JavaScript</returns>
        public IJavaScriptExecutor GetJavascriptExecutor() => driver.WrappedDriver.GetJavascriptExecutor();

        /// <summary>
        /// Uses JavaScript to get the number of pixels required to scroll to the top of the page
        /// </summary>
        /// <returns>A <see cref="T:System.Double">double-precision floating-point number</see>/></returns>
        public double GetScrollTop() => double.Parse(driver.GetJavascriptExecutor().ExecuteScript("return document.body.scrollTop;")?.ToString()!, CultureInfo.InvariantCulture);

        /// <summary>
        /// Uses JavaScript to get string representation of unloaded page resources
        /// </summary>
        /// <returns>A static <see cref="T:System.string">string</see> of characters</returns>
        public string GetUnloadedPageResources()
        {
            try
            {
                var jScript = new StringBuilder("if (document.readyState !== 'complete') { " +
                                                "return 'document.readyState !== complete' }; " +
                                                "if (performance.timing.javaScriptLoadEnd === 'undefined') " +
                                                "{ return 'performance.timing.javaScriptLoadEnd === undefined' }; " +
                                                "if (performance.timing.javaScriptLoadEnd === '0') " +
                                                "{ return 'performance.timing.javaScriptLoadEnd === 0' }; " +
                                                "return ''").ToString();
                return driver.ExecuteJavascript<string>(jScript);
            } catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// Sets the URL the browser is currently displaying to a blank page.
        /// </summary>
        public void OpenBlankPage()
        {
            const string url = "about:blank";

            if (driver.Url == url)
            {
                return;
            }

            driver.Url = url;
        }

        /// <summary>
        /// Opens the specified <paramref name="url"/> in a new tab, then switches
        /// the focus of future commands for the current driver to the new tab
        /// </summary>
        /// <param name="url"></param>
        public EventFiringWebDriver OpenLinkInNewTab(string url = "about:blank")
        {
            driver.ExecuteJavascript($"window.open('{url}');");
            return new EventFiringWebDriver(driver.SwitchTo().Window(driver.WindowHandles.Last()));
        }

        /// <summary>
        /// Wrapper that uses JavaScript to open a blank page in a new tab then
        /// switches to the new tab.
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <returns></returns>
        public void OpenNewTab(SeleniumBase seleniumBase)
        {
            const string script = "window.open('about:blank');";
            var handles = driver.WindowHandles.ToList();
            var hWndCount = handles.Count;
            var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > hWndCount);

            driver.ExecuteJavascript(script);
            seleniumBase.WaitFor(waitFor, ApplicationTimeouts.SuperShort, ApplicationTimeouts.SuperFast);
        }

        /// <summary>
        /// Resets the input state of the action executor.
        /// </summary>
        public void ResetInputState() => ((IActionExecutor)driver.WrappedDriver).ResetInputState();

        /// <summary>
        /// Scrolls the page to the specified coordinates
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public EventFiringWebDriver ScrollPage(int x, int y)
        {
            driver.ExecuteJavascript($"window.scrollTo({x},{y});");
            return driver;
        }

        /// <summary>
        /// Sends a sequence of keystrokes to the browser.
        /// </summary>
        /// <param name="value"></param>
        public void SendKeysToActiveElement(string value) => new Actions(driver).SendKeys(value).Build().Perform();

        /// <summary>
        /// Sets the size of the outer browser window, including title bars and window borders.
        /// </summary>
        /// <param name="maximize"></param>
        /// <param name="scaleFactor"></param>
        public void SetBrowserWindowSize(
            bool maximize = true,
            double scaleFactor = 0.8) => driver.WrappedDriver.SetBrowserWindowSize(maximize, scaleFactor);

        /// <summary>
        /// Sets the size of the outer browser window, including title bars and window borders.
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public void SetBrowserWindowSize(
            int width = 1024,
            int height = 768) => new Action<IWebDriver, Size, Point?>(ResizeAction).Invoke(driver.WrappedDriver, new Size(width, height), null);

        /// <summary>
        /// Invokes the specified <paramref name="action"/> then switches the focus of
        /// future commands for this driver to the window with the given name.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="newTabDelegate"></param>
        /// <param name="pageLoadTimeoutMs"></param>
        /// <param name="closePreviousTab"></param>
        /// <returns></returns>
        public string SwitchToTab(
            Action action,
            Func<string> newTabDelegate,
            ApplicationTimeouts pageLoadTimeoutMs,
            bool closePreviousTab = true)
        {
            var existingTabs = driver.WindowHandles.ToList();
            var existingTabsCount = existingTabs.Count;
            var waitFor = new Func<bool>(() => driver.WindowHandles.Count > existingTabsCount);

            action.Invoke();
            driver.WaitForThisCondition(waitFor, pageLoadTimeoutMs, new Exception("A new browser tab did not open as expected"));

            //for some reason, two new tabs are opened in MSIE. We'll keep one and close the others
            var newTab = driver.WindowHandles.Except(existingTabs).First();

            driver.SwitchTo().Window(newTab);

            if (!closePreviousTab)
            {
                return newTabDelegate.Invoke();
            }

            foreach (var tab in driver.WindowHandles.Where(h => h != newTab))
            {
                driver.SwitchTo().Window(tab);
                driver.Close();
            }

            driver.SwitchTo().Window(newTab);
            return newTabDelegate.Invoke();
        }
    }

    extension(IWebElement element)
    {
        /// <summary>
        /// Gets the interface through which the driver used to find an element is returned.
        /// </summary>
        /// <returns><see cref="EventFiringWebDriver"/></returns>
        public EventFiringWebDriver GetWebDriverFromWebElement()
        {
            var driver = (element.GetType().ToString() == "OpenQA.Selenium.Support.PageObjects.WebElementProxy")
                ? ((IWrapsDriver)element.GetType().GetProperty("WrappedElement")?.GetValue(element, null))?.WrappedDriver
                : ((IWrapsDriver)element).WrappedDriver;

            return new EventFiringWebDriver(driver!);
        }
    }

    extension(WebControlBase element)
    {
        /// <summary>
        /// Gets the interface through which the driver used to find an element is returned.
        /// </summary>
        /// <returns><see cref="EventFiringWebDriver"/></returns>
        public EventFiringWebDriver GetWebDriverFromWebControl() => new(((IWrapsDriver)element.WrappedElement).WrappedDriver);
    }

    extension(Type type)
    {
        /// <summary>
        /// Determines whether an instance of a specified type c can be assigned to a variable of the current type.
        /// </summary>
        /// <typeparam name="TInterface"></typeparam>
        /// <returns></returns>
        public bool Implements<TInterface>() where TInterface : class => typeof(TInterface).IsAssignableFrom(type);
    }

    extension(object value)
    {
        /// <summary>
        /// waits for the specified condition to be true within the given timeout period
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="millisecondsTimeout"></param>
        /// <param name="exception"></param>
        public void WaitForThisCondition(
            Func<bool> condition,
            ApplicationTimeouts millisecondsTimeout,
            Exception exception)
        {
            value.WaitForThisCondition(condition, millisecondsTimeout, exception.Message);
        }

        /// <summary>
        /// Waits for the specified condition to be true within the given timeout period
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="maxTimeout"></param>
        /// <param name="messageOnTimeOut"></param>
        /// <param name="delay"></param>
        /// <exception cref="TimeoutException"></exception>
        public void WaitForThisCondition(
            Func<bool> condition,
            ApplicationTimeouts maxTimeout,
            string messageOnTimeOut,
            ApplicationTimeouts delay = ApplicationTimeouts.Quick)
        {
            var sw = Stopwatch.StartNew();

            while (sw.ElapsedMilliseconds <= (int)maxTimeout)
            {
                try
                {
                    if (condition())
                    {
                        sw.Stop();
                        return;
                    }

                    delay.WaitForCustomTaskAsync().AsTaskResult();
                } catch (Exception)
                {
                    //ignored
                }
            }

            throw new Exception(messageOnTimeOut);
        }
    }

    private static void DeleteAvd(SeleniumBase seleniumBase, string emulatorName)
    {
        var startInfo = new ProcessStartInfo
        {
            Arguments = $"avdmanager delete avd -n {emulatorName}",
            FileName = "Powershell.exe"
        };
        var delAvd = Process.Start(startInfo);

        delAvd?.WaitForExit();
        seleniumBase.WriteEvent(LogEventType.Information, $"Deleted avd created for \"{emulatorName}\"");
    }

    private static void KillEmulator()
    {
        const string fileName = "powershell.exe";
        const string psCommand = "taskkill /F /IM";
        var taskList = new[]
        {
            "adb emu kill",
            $"{psCommand} cmd.exe",
            $"{psCommand} adb.exe",
            $"{psCommand} node.exe",
            $"{psCommand} emulator.exe",
            $"{psCommand} emulator64-crash-service.exe"
        };

        taskList
            .ForEach(task =>
            {
                var startInfo = new ProcessStartInfo
                {
                    Arguments = task,
                    FileName = fileName
                };

                Process.Start(startInfo)?.WaitForExit();
            });
    }

    /// <summary>
    /// Sets the position of the browser window relative to the upper-left corner of the screen.
    /// </summary>
    /// <param name="driver"></param>
    /// <param name="size"></param>
    /// <param name="point"></param>
    private static void ResizeAction(IWebDriver driver, Size size, Point? point)
    {
        driver.Manage().Window.Size = size;
        if (point is null)
        {
            return;
        }

        driver.Manage().Window.Position = point.Value;
    }
}