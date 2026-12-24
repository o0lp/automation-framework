#nullable enable
using System.Collections.ObjectModel;
using System.Diagnostics;

// ReSharper disable SwitchExpressionHandlesSomeKnownEnumValuesWithExceptionInDefault
namespace Upmc.Automation.Selenium.Base;

/// <summary>
/// Provides a base class for all page objects, including common browser and element operations for UI automation.
/// </summary>
public abstract class PageObjectsBase : IPageObjects
{
    /// <summary>
    /// extended wait timeout
    /// </summary>
    protected static ApplicationTimeouts ExtendedTimeout => SeleniumBaseInstance.ExtendedTimeout;

    /// <summary>
    /// fast wait timeout
    /// </summary>
    protected static ApplicationTimeouts FastTimeout => SeleniumBaseInstance.FastTimeout;

    /// <summary>
    /// implicit wait timeout
    /// </summary>
    protected static ApplicationTimeouts ImplicitTimeout => SeleniumBaseInstance.ImplicitTimeout;

    /// <summary>
    /// intermediate wait timeout
    /// </summary>
    protected static ApplicationTimeouts IntermediateTimeout => SeleniumBaseInstance.IntermediateTimeout;

    /// <summary>
    /// long wait timeout
    /// </summary>
    protected static ApplicationTimeouts LongTimeout => SeleniumBaseInstance.LongTimeout;

    /// <summary>
    /// medium fast wait timeout
    /// </summary>
    protected static ApplicationTimeouts MediumFastTimeout => SeleniumBaseInstance.MediumFastTimeout;

    /// <summary>
    /// medium long wait timeout
    /// </summary>
    protected static ApplicationTimeouts MediumLongTimeout => SeleniumBaseInstance.MediumLongTimeout;

    /// <summary>
    /// medium quick wait timeout
    /// </summary>
    protected static ApplicationTimeouts MediumQuickTimeout => SeleniumBaseInstance.MediumQuickTimeout;

    /// <summary>
    /// medium short wait timeout
    /// </summary>
    protected static ApplicationTimeouts MediumShortTimeout => SeleniumBaseInstance.MediumShortTimeout;

    /// <summary>
    /// medium wait timeout
    /// </summary>
    protected static ApplicationTimeouts MediumTimeout => SeleniumBaseInstance.MediumTimeout;

    /// <summary>
    /// page load wait timeout
    /// </summary>
    protected static ApplicationTimeouts PageLoadTimeout => SeleniumBaseInstance.PageLoadTimeout;

    /// <summary>
    /// quick wait timeout
    /// </summary>
    protected static ApplicationTimeouts QuickTimeout => SeleniumBaseInstance.QuickTimeout;

    /// <summary>
    /// really extended wait timeout
    /// </summary>
    protected static ApplicationTimeouts ReallyExtendedTimeout => SeleniumBaseInstance.ReallyExtendedTimeout;

    /// <summary>
    /// really long timeout
    /// </summary>
    protected static ApplicationTimeouts ReallyLongTimeout => SeleniumBaseInstance.ReallyLongTimeout;

    /// <summary>
    /// short wait timeout
    /// </summary>
    protected static ApplicationTimeouts ShortTimeout => SeleniumBaseInstance.ShortTimeout;

    /// <summary>
    /// superfast wait timeout
    /// </summary>
    protected static ApplicationTimeouts SuperExtendedTimeout => SeleniumBaseInstance.SuperExtendedTimeout;

    /// <summary>
    /// super short wait timeout
    /// </summary>
    protected static ApplicationTimeouts SuperFastTimeout => SeleniumBaseInstance.SuperFastTimeout;

    /// <summary>
    /// super long timeout
    /// </summary>
    protected static ApplicationTimeouts SuperLongTimeout => SeleniumBaseInstance.SuperLongTimeout;

    /// <summary>
    /// super short wait timeout
    /// </summary>
    protected static ApplicationTimeouts SuperShortTimeout => SeleniumBaseInstance.SuperShortTimeout;

    /// <summary>
    /// ultra-fast wait timeout
    /// </summary>
    protected static ApplicationTimeouts UltraFastTimeout => SeleniumBaseInstance.UltraFastTimeout;

    /// <summary>
    /// very-long wait timeout
    /// </summary>
    protected static ApplicationTimeouts VeryLongTimeout => SeleniumBaseInstance.VeryLongTimeout;
    /// <summary>
    /// automation base instance
    /// </summary>
    protected static SeleniumBase SeleniumBaseInstance { get; set; } = null!;

    /// <summary>
    /// web driver instance
    /// </summary>
    protected static EventFiringWebDriver WebDriver { get; set; } = null!;

    /// <summary>
    /// mobile driver instance
    /// </summary>
    protected static IMobileDriver MobileDriver => SeleniumBaseInstance.MobileDriver;

    /// <summary>
    /// android mobile driver instance
    /// </summary>
    protected static AndroidDriver AndroidMobileDriver => SeleniumBaseInstance.AndroidMobileDriver;

    /// <summary>
    /// ios mobile driver instance
    /// </summary>
    protected static IOSDriver IosMobileDriver => SeleniumBaseInstance.IosMobileDriver;

    /// <summary>
    /// page object base constructor
    /// </summary>
    /// <param name="seleniumBase"></param>
    protected PageObjectsBase(SeleniumBase seleniumBase)
    {
        SeleniumBaseInstance = seleniumBase;
        WebDriver = seleniumBase.WebDriver;
    }

    /// <summary>
    /// Verify if any errors and inconclusive tests were recorded during
    /// the test run
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="sa"></param>
    /// <returns>The PageObject specified by generic type parameter T</returns>
    public T AssertTestWarningsAndErrors<T>(SoftAssertions sa)
    {
        sa.AssertNoErrorsOrExceptions();
        return CreatePage<T>();
    }

    /// <summary>
    /// Locates and element then performs a native click on the element. 
    /// </summary>
    /// <param name="by"></param>
    protected static void ClickWebElement(By by) => WebDriver.GetElement(by).Click();

    /// <summary>
    /// Determines if an alert is visible, then accepts or dismisses the alert
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>The PageObject specified by generic type parameter T</returns>
    public T CloseBrowserAlert<T>(
        ApplicationTimeouts timeout = ApplicationTimeouts.SuperShort,
        ApplicationTimeouts delay = ApplicationTimeouts.UltraFast)
    {
        SeleniumBaseInstance.GetVisibleAlert(timeout, delay)?.CloseBrowserAlert();
        return CreatePage<T>();
    }

    /// <summary>
    /// Close the first window or tab that equals the handle of the current window
    /// </summary>
    public void CloseCurrentWindowTab()
    {
        var handles = WebDriver.WindowHandles;

        if (handles.Count is 1)
        {
            return;
        }

        var current = WebDriver.CurrentWindowHandle;
        var first = handles.ToList().Except([current]).First();

        WebDriver.SwitchTo().Window(current).Close();
        WebDriver.SwitchTo().Window(first);
    }

    /// <summary>
    /// If <paramref name="current"/> is true, then close the current
    /// browser tab, otherwise close the next tab
    /// </summary>
    /// <param name="current"></param>
    public void CloseTab(bool current = true)
    {
        var handles = WebDriver.WindowHandles.ToList();

        if (handles.Count is 1)
        {
            return;
        }

        var currentHandle = WebDriver.CurrentWindowHandle;
        var handleToClose = current ? currentHandle : handles.Except([currentHandle]).First();
        var first = handles.Except([handleToClose]).First();

        WebDriver.SwitchTo().Window(handleToClose);
        WebDriver.Close();
        WebDriver.SwitchTo().Window(first);
    }

    /// <summary>
    /// If <paramref name="current"/> is true, then close the current
    /// browser tab, otherwise close the next tab
    /// </summary>
    /// <param name="current"></param>
    public T CloseTab<T>(bool current = true)
    {
        var handles = WebDriver.WindowHandles.ToList();

        if (handles.Count is 1)
        {
            return CreatePage<T>();
        }

        var currentHandle = WebDriver.CurrentWindowHandle;
        var handleToClose = current ? currentHandle : handles.Except([currentHandle]).First();
        var first = handles.Except([handleToClose]).First();

        WebDriver.SwitchTo().Window(handleToClose);
        WebDriver.Close();
        WebDriver.SwitchTo().Window(first);
        return CreatePage<T>();
    }

    /// <summary>
    /// Quits the current instance of the WebDriver, closing every
    /// associated window, then switches to the first window handle
    /// of the <see cref="T:OpenQA.Selenium.Support.Events.EventFiringWebDriver">EventFiringWebDriver</see>
    /// passed in and returns that instance.
    /// </summary>
    /// <returns>A new browser window containing an instance of the specified Page Object </returns>
    public void CloseWindow()
    {
        var handles = WebDriver.WindowHandles;

        if (handles.Count is 1)
        {
            return;
        }

        var current = WebDriver.CurrentWindowHandle;
        var first = handles.Except([current]).First();

        WebDriver.SwitchTo().Window(current).Close();
        WebDriver.SwitchTo().Window(first);
        WebDriver.Manage().Window.Maximize();
    }

    /// <summary>
    /// Quits the current instance of the WebDriver, closing every
    /// associated window, then switches to the first window handle
    /// of the <see cref="T:OpenQA.Selenium.Support.Events.EventFiringWebDriver">EventFiringWebDriver</see>
    /// passed in and returns that instance.
    /// </summary>
    /// <returns>A new browser window containing an instance of the specified Page Object </returns>
    public T CloseWindow<T>()
    {
        var handles = WebDriver.WindowHandles;

        if (handles.Count is 1)
        {
            return CreatePage<T>();
        }

        var current = WebDriver.CurrentWindowHandle;
        var first = handles.Except([current]).First();

        WebDriver.SwitchTo().Window(current).Close();
        WebDriver.SwitchTo().Window(first);
        WebDriver.Manage().Window.Maximize();
        return CreatePage<T>();
    }

    /// <summary>
    /// Creates an instance of the specified type and registers it with the ContainerFactory
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>The PageObject specified by generic type parameter T</returns>
    protected T CreatePage<T>() => ((T)Activator.CreateInstance(typeof(T), SeleniumBaseInstance)!);

    /// <summary>
    /// Gets the collection of window handles representing all open browser windows.
    /// </summary>
    public ReadOnlyCollection<string> GetListOfWindowHandles => WebDriver.WindowHandles;

    /// <summary>
    /// First gets the computed CSS properties and values of the current element, then
    /// calls the getComputedStyle() method which returns a CSSStyleDeclaration object
    /// ( collection of CSS property-value pairs ) from the getPropertyValue method is
    /// called in order to obtain/return the value of the specified property.
    /// </summary>
    /// <param name="cssLocator"></param>
    /// <param name="pseudoElement"></param>
    /// <param name="property"></param>
    /// <param name="parent"></param>
    /// <returns><see cref="string"/></returns>
    protected static string GetPropertyValueFromPseudoElement(
        string cssLocator,
        string pseudoElement,
        string property,
        WebControlBase? parent = null!)
    {
        var js = $"return window.getComputedStyle(document.querySelector('{cssLocator}'),'::{pseudoElement}').getPropertyValue('{property}');";
        return parent is not null
            ? parent.ExecuteJavascriptOnElement<string>(js)
            : WebDriver.ExecuteJavascript<string>(js);
    }

    /// <summary>
    /// Locates an element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see> then creates
    /// instance of the specified type. If <param name="parent"/> is null, the method will
    /// throw an ArgumentNullException
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="findsBy"></param>
    /// <param name="parent"></param>
    /// <param name="failIfNotFound"></param>
    /// <param name="failIfNotVisible"></param>
    /// <returns>The type specified by generic type parameter T</returns>
    /// <exception cref="ArgumentNullException"></exception>
    protected static T GetWebControl<T>(
        By findsBy,
        WebControlBase parent,
        bool failIfNotFound = true,
        bool failIfNotVisible = false) where T : IWebControl
    {
        const string message = $"A null or un-instantiated object has been passed in for the \"{nameof(parent)}\" parameter!";
        return parent is null
            ? throw new ArgumentNullException(nameof(parent), message)
            : GetWebControl<T>(findsBy, parent.WrappedElement, failIfNotFound, failIfNotVisible);
    }

    /// <summary>
    /// Locates an element using the specified locator then creates and returns
    /// an instance of type <typeparam name="T"/> to the caller. Note if the element is not
    /// located, and <param name="failIfNotVisible"/> is true, the method will throw a
    /// NoSuchElementException exception.
    /// </summary>
    /// <param name="findsBy"></param>
    /// <param name="searchContext"></param>
    /// <param name="failIfNotFound"></param>
    /// <param name="failIfNotVisible"></param>
    /// <returns>The type specified by generic type parameter T</returns>
    /// <exception cref="NoSuchElementException"></exception>
    protected static T GetWebControl<T>(
        By findsBy,
        IWebElement? searchContext = null,
        bool failIfNotFound = true,
        bool failIfNotVisible = false) where T : IWebControl
    {
        var sw = Stopwatch.StartNew();

        try
        {
            switch (true)
            {
                case { } when typeof(T).Implements<ICanBeDisabled>() || typeof(T).Implements<ICanHideWhenEmpty>():
                    var disabledOrHidden = GetHiddenControl<T>(findsBy, sw, searchContext!, failIfNotFound, failIfNotVisible);
                    var disabled = disabledOrHidden.WrappedElement.GetDomProperty("disabled").IsNullOrEmpty();

                    if (!disabled && disabledOrHidden is ICanBeDisabled canBeDisabled)
                    {
                        canBeDisabled.Disabled = true;
                    }

                    if (!disabledOrHidden.Displayed && disabledOrHidden is ICanHideWhenEmpty canHideWhenEmpty)
                    {
                        canHideWhenEmpty.Hidden = true;
                    }

                    return disabledOrHidden;
                default:
                    var element = searchContext is null
                        ? WebDriver.GetWebElement(SeleniumBaseInstance, findsBy)
                        : searchContext.GetWebElement(SeleniumBaseInstance, findsBy);
                    return ((T)Activator.CreateInstance(typeof(T), element, SeleniumBaseInstance)!);
            }
        } catch (Exception ex)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"Searching for an element with locator \"{findsBy.Criteria}\" threw an exception {ex.Message}");

            if (!failIfNotFound && !failIfNotVisible)
            {
                return (T)Activator.CreateInstance(typeof(T), null, SeleniumBaseInstance)!;
            }

            switch (true)
            {
                case { } when ex is WebControlInvalidControlTypeDeclaration:
                    throw new WebControlInvalidControlTypeDeclaration(ex.Message);
                case { } when ex.InnerException is WebControlInvalidControlTypeDeclaration:
                    throw new WebControlInvalidControlTypeDeclaration(ex.InnerException.Message);
                default:
                    var message = new StringBuilder()
                        .Append($"An \"{ex.Message}\" exception has occurred. ")
                        .Append($"after {sw.ElapsedMilliseconds} milliseconds while ")
                        .Append($"searching for a control with the locator \"{findsBy.Criteria}\"! ")
                        .Append("Please verify that the control exists on the page and that the correct locator is being used.")
                        .ToString();

                    SeleniumBaseInstance.WriteEvent(LogEventType.Error, message);
                    throw;
            }
        } finally
        {
            sw.Stop();
        }
    }

    /// <summary>
    /// Returns an instance of the specified element type from the IWebElement
    /// parameter
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="element"></param>
    /// <returns>The type specified by generic type parameter T</returns>
    /// <exception cref="NoSuchElementException"></exception>
    protected static T GetWebControl<T>(IWebElement element) where T : IWebControl
    {
        try
        {
            return element.CreateWebControl<T>(SeleniumBaseInstance);
        } catch (Exception ex)
        {
            var message = $"Creating an instance of control type '{typeof(T).Name}' with the tag '{element.TagName}' threw an exception! {ex.Message}";
            throw new NoSuchElementException(message);
        }
    }

    /// <summary>
    /// Finds all<see cref="T:OpenQA.Selenium.IWebElement">IWebElements</see> within the current context
    /// using the given specified <see cref="T:OpenQA.Selenium.By">locator</see>/> mechanism.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="findsBy"></param>
    /// <param name="parent"></param>
    /// <param name="failOnNotFound"></param>
    /// <returns>An <see>IList<cref>T:IList</cref></see>/> of the type specified by generic type parameter T</returns>
    protected static IList<T> GetWebControls<T>(
        By findsBy,
        WebControlBase parent,
        bool failOnNotFound = true) => GetWebControls<T>(findsBy, parent.WrappedElement, failOnNotFound);

    /// <summary>
    /// Finds all<see cref="T:OpenQA.Selenium.IWebElement">IWebElements</see> within the current context
    /// using the given specified <see cref="T:OpenQA.Selenium.By">locator</see>/> mechanism.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="findsBy"></param>
    /// <param name="parent"></param>
    /// <param name="failOnNotFound"></param>
    /// <returns>An <see>IList<cref>T:IList</cref></see>/> of the type specified by generic type parameter T</returns>
    /// <exception cref="NoSuchElementException"></exception>
    protected static IList<T> GetWebControls<T>(By findsBy, IWebElement? parent = null, bool failOnNotFound = true)
    {
        var elements = parent == null
            ? WebDriver.GetWebElements(SeleniumBaseInstance, findsBy)
            : parent.GetWebElements(SeleniumBaseInstance, findsBy);
        var message = $"Could not find any controls of the type '{typeof(T).Name}' with the locator \"{findsBy.Criteria}\"! Verify that the control exists on the page.";

        if (elements is null && failOnNotFound)
        {
            throw new NoSuchElementException(message);
        }

        return elements!.CreateWebControls<T>(SeleniumBaseInstance);
    }

    /// <summary>
    /// Wait for the required element located by the <param name="by"/> locator
    /// to become visible then returns an instance from the current context. Note that
    /// if the element is not visible 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="by"></param>
    /// <param name="timeout"></param>
    /// <param name="pollingInterval"></param>
    /// <returns>An instance of the type specified by generic type parameter T</returns>
    protected static T GetWebControlWhenVisible<T>(
        By by,
        ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
        ApplicationTimeouts pollingInterval = ApplicationTimeouts.UltraFast)
    {
        by.WaitUntilVisible(SeleniumBaseInstance, timeout, pollingInterval);
        return GetWebControls<T>(by).First();
    }

    /// <summary>
    /// Wait for the required element located by the <param name="by"/> locator
    /// to become visible then returns an instance from the current context.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="by"></param>
    /// <param name="parent"></param>
    /// <param name="timeout"></param>
    /// <param name="pollingInterval"></param>
    /// <returns>An instance of the type specified by generic type parameter T</returns>
    protected static T GetWebControlWhenVisible<T>(
        By by,
        WebControlBase parent,
        ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
        ApplicationTimeouts pollingInterval = ApplicationTimeouts.UltraFast)
    {
        by.WaitUntilVisible(SeleniumBaseInstance, parent, timeout, pollingInterval);
        return GetWebControls<T>(by, parent).First();
    }

    /// <summary>
    /// Gets the source of the page last loaded by the browser.
    /// </summary>
    /// <remarks>
    /// If the page has been modified after loading (for example, by JavaScript)
    /// there is no guarantee that the returned text is that of the modified page.
    /// Please consult the documentation of the particular driver being used to
    /// determine whether the returned text reflects the current state of the page
    /// or the text last sent by the web server. The page source returned is a
    /// representation of the underlying DOM: do not expect it to be formatted
    /// or escaped in the same way as the response sent from the web server.
    /// </remarks>
    public string GetWebPageSource => WebDriver.PageSource;

    /// <summary>
    /// Gets the title of the current browser window.
    /// </summary>
    public string GetWebPageTitle => WebDriver.Title;

    /// <summary>
    /// Gets the URL the browser is currently displaying.
    /// </summary>
    public string GetWebPageUrl => WebDriver.Url;

    /// <summary>
    /// Runs accessibility testing using axe-core and logs incomplete and violation nodes.
    /// </summary>
    /// <param name="reportDescription">
    /// An optional description used to name Axe report artifacts.
    /// If not provided, the artifact name is derived from the current page URL.
    /// </param>
    /// <param name="throwOnViolations">
    /// When <see langword="true"/>, throws a <see cref="TestException"/> if any accessibility violations are found.
    /// </param>
    /// <param name="takeScreenshotOnViolations">
    /// When <see langword="true"/>, captures a single screenshot before throwing for accessibility violations.
    /// </param>
    /// <param name="ignoredRules">
    /// Optional list of Axe rule ids to suppress from violation failure evaluation.
    /// </param>
    /// <param name="ignoredRuleTargets">
    /// Optional list of rule-target suppressions to exclude specific violation nodes.
    /// </param>
    /// <returns>The results of the axe-core accessibility check.</returns>
    public AxeResults RunAxeCheck(
        string reportDescription = "",
        bool throwOnViolations = true,
        bool takeScreenshotOnViolations = true,
        IReadOnlyList<string>? ignoredRules = null,
        IReadOnlyList<AxeIgnoredRuleTarget>? ignoredRuleTargets = null)
    {
        var pageUrl = GetWebPageUrl;
        var artifactName = GetAxeArtifactName(reportDescription, pageUrl);
        var rawAxeResults = WebDriver.RunAxe();
        var suppressionResult = AxeSuppressionProcessor.Apply(rawAxeResults, ignoredRules, ignoredRuleTargets);
        var axeResults = suppressionResult.FilteredResults;

        if (suppressionResult.UnusedIgnoredRules.Count > 0 || suppressionResult.UnusedIgnoredRuleTargets.Count > 0)
        {
            var messageBuilder = new StringBuilder()
                .AppendLine("Axe suppression configuration includes entries that did not match any current violations.")
                .AppendLine("Remove stale suppressions before re-running the test.");

            if (suppressionResult.UnusedIgnoredRules.Count > 0)
            {
                messageBuilder.AppendLine($"Unused ignored rules: {string.Join(", ", suppressionResult.UnusedIgnoredRules)}");
            }

            if (suppressionResult.UnusedIgnoredRuleTargets.Count > 0)
            {
                messageBuilder.AppendLine("Unused ignored rule targets:");
                foreach (var unusedRuleTarget in suppressionResult.UnusedIgnoredRuleTargets)
                {
                    messageBuilder.AppendLine($"- RuleId='{unusedRuleTarget.RuleId}', Target='{unusedRuleTarget.Target}'");
                }
            }

            throw new TestException(messageBuilder.ToString());
        }

        var axeResultsRootDirectory = Helper.GetPathFromFolderName("", @"Reporting\AxeResults");
        var axeRunDirectory = Path.Combine(axeResultsRootDirectory, $"{artifactName}_axe_run_{DateTime.Now:yyyyMMddHHmmssfff}");
        Directory.CreateDirectory(axeRunDirectory);

        string? violationScreenshotPath = null;
        if (takeScreenshotOnViolations && axeResults.Violations.Count > 0)
        {
            var screenshotFileName = $"{artifactName}_axe_violations.png";
            var expectedPath = Path.Combine(axeRunDirectory, screenshotFileName);

            SeleniumBaseInstance.TakeScreenShot(axeRunDirectory, screenshotFileName);

            violationScreenshotPath = File.Exists(expectedPath)
                ? expectedPath
                : Directory.EnumerateFiles(axeRunDirectory, $"{artifactName}_axe_violations*.png").FirstOrDefault();
        }

        string? axeReportPath = null;
        string? axeReportWriteError = null;

        try
        {
            axeReportPath = AxeHtmlReportWriter.WriteReportAsync(
                axeResults,
                pageUrl,
                violationScreenshotPath,
                axeRunDirectory,
                artifactName).GetAwaiter().GetResult();

            if (!string.IsNullOrWhiteSpace(axeReportPath))
            {
                SeleniumBaseInstance.AddTestResultFile(axeReportPath);
            }
        } catch (Exception ex)
        {
            axeReportWriteError = ex.Message;
        }

        var axeMessage = AxeLogMessageBuilder.BuildScanLogMessage(
            axeResults,
            pageUrl,
            axeReportPath,
            axeReportWriteError);

        if (suppressionResult.SuppressedRuleCount > 0 || suppressionResult.SuppressedNodeCount > 0)
        {
            axeMessage += Environment.NewLine +
                          $"[AXE][SUPPRESSION] Suppressed Rules: {suppressionResult.SuppressedRuleCount}, Suppressed Nodes: {suppressionResult.SuppressedNodeCount}";
        }

        SeleniumBaseInstance.WriteEvent(LogEventType.Information, axeMessage, false);

        if (throwOnViolations && axeResults.Violations.Count > 0)
        {
            var axeTestExceptionMessage = AxeLogMessageBuilder.BuildViolationExceptionMessage(
                axeResults,
                pageUrl,
                axeReportPath,
                violationScreenshotPath);
            throw new TestException(axeTestExceptionMessage);
        }

        return axeResults;
    }

    /// <summary>
    /// Locates and clicks on the required web element
    /// </summary>
    /// <param name="locator"></param>
    /// <param name="useNativeClick"></param>
    /// <param name="timeout"></param>
    /// <param name="pollingInterval"></param>
    protected static void LocateAndClickWebElement(
        By locator,
        bool useNativeClick = true,
        ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
        ApplicationTimeouts pollingInterval = ApplicationTimeouts.SuperFast)
    {
        locator.WaitUntilClickAble(SeleniumBaseInstance, timeout, pollingInterval);

        var element = GetWebControl<ElementBase>(locator);

        switch (useNativeClick)
        {
            case true:
                element.WrappedElement.Click();
                return;
            default:
                element.MoveToAndClick();
                return;
        }
    }

    /// <summary>
    /// Logs a test step
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="message"></param>
    /// <returns>An instance of the type specified by generic type parameter T</returns>
    public T LogTestStep<T>(string message)
    {
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, message);
        return CreatePage<T>();
    }

    /// <summary>
    /// Navigate to page with specified <paramref name="url"/>
    /// </summary>
    /// <param name="url"></param>
    /// <returns></returns>
    public T NavigateToPage<T>(string url)
    {
        SeleniumBaseInstance.NavigateToUrl(url);
        return CreatePage<T>();
    }

    /// <summary>
    /// Open the linked page in a new tab
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="link"></param>
    /// <returns>An instance of the type specified by generic type parameter T</returns>
    public T OpenHyperlinkInNewTab<T>(Hyperlink link)
    {
        link.ControlClickOnLinkToOpenInNewTab();
        return CreatePage<T>();
    }

    /// <summary>
    /// Uses Javascript to open the linked page in a new Window
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="link"></param>
    /// <returns>An instance of the type specified by generic type parameter T</returns>
    public T OpenHyperlinkInNewWindow<T>(Hyperlink link)
    {
        link.OpenLinkInNewWindow();
        return CreatePage<T>();
    }

    /// <summary>
    /// Uses Javascript to open the linked page in a new Window
    /// </summary>
    /// <param name="link"></param>
    public void OpenLinkInNewTab(string link = "about:blank")
    {
        var handles = WebDriver.WindowHandles.ToList();
        var hWndCount = handles.Count;
        var jScript = $"window.open('{link}');";
        var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > hWndCount);

        WebDriver.ExecuteJavascript(jScript);
        SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeout, SuperFastTimeout);
        var wnd = WebDriver.WindowHandles.Except(handles).First();
        WebDriver.SwitchTo().Window(wnd);
    }

    /// <summary>
    /// Opens a new browser tab using Javascript and switches the focus for future commands to the new tab
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    [Obsolete("OpenNewBrowserTab has been superseded. Please update your code to use one of the overloads of OpenNewTab")]
    public T OpenNewBrowserTab<T>()
    {
        const string script = "window.open('about:blank');";
        var handles = WebDriver.WindowHandles.ToList();
        var hWndCount = handles.Count;
        var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > hWndCount);

        WebDriver.ExecuteJavascript(script);
        SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeout, SuperFastTimeout);
        var wnd = WebDriver.WindowHandles.Except(handles).First();

        WebDriver.SwitchTo().Window(wnd);
        return CreatePage<T>();
    }

    /// <summary>
    /// Opens a new browser window using Javascript and switches the focus for future commands to the new window
    /// </summary>
    /// <param name="minimizeCurrentWindow"></param>
    /// <param name="maximizeNewWindow"></param>
    /// <param name="scaleFactor"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    [Obsolete("OpenNewBrowserWindow has been superseded. Please update your code to use one of the overloads of OpenNewWindow")]
    public EventFiringWebDriver OpenNewBrowserWindow(
        bool minimizeCurrentWindow = true,
        bool maximizeNewWindow = true,
        double scaleFactor = 0.8)
    {
        if (minimizeCurrentWindow)
        {
            WebDriver.Manage().Window.Minimize();
        }

        var driver = (DriverType switch
        {
            DriverTypes.Chrome => new ChromeDriverTypeInstance().Create(),
            DriverTypes.Edge => new EdgeDriverTypeInstance().Create(),
            DriverTypes.Firefox => new FirefoxDriverTypeInstance().Create(),
            _ => throw new ArgumentOutOfRangeException($"DriverType {DriverType} is currently not supported in this context!")
        }).WebDriver;
        var handle = driver.CurrentWindowHandle;

        driver.SwitchTo().Window(handle);
        driver.SetBrowserWindowSize(maximizeNewWindow, scaleFactor);
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, "Opened new browser window");
        return driver;
    }

    /// <summary>
    /// Creates a new browser tab window and switches the focus for future commands
    /// </summary>
    /// <returns><see cref="T:OpenQA.Selenium.IWebDriver">IWebDriver</see></returns>
    public void OpenNewTab()
    {
        var handles = WebDriver.WindowHandles.ToList();
        var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.ToList().Except(handles).ToList().IsNotEmpty());

        WebDriver.SwitchTo().NewWindow(WindowType.Tab);
        SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeout, SuperFastTimeout);

        var wnd = WebDriver.WindowHandles.Except(handles).First();

        WebDriver.SwitchTo().Window(wnd);
    }

    /// <summary>
    /// Creates a new browser tab window and switches the focus for future commands
    /// </summary>
    /// <returns><see cref="T:OpenQA.Selenium.IWebDriver">IWebDriver</see></returns>
    public T OpenNewTab<T>()
    {
        var handles = WebDriver.WindowHandles.ToList();
        var waitFor = new Func<IWebDriver, bool>(d => d.WindowHandles.ToList().Except(handles).ToList().IsNotEmpty());

        WebDriver.SwitchTo().NewWindow(WindowType.Tab);
        SeleniumBaseInstance.WaitFor(waitFor, MediumShortTimeout, SuperFastTimeout);

        var wnd = WebDriver.WindowHandles.Except(handles).First();

        WebDriver.SwitchTo().Window(wnd);
        return CreatePage<T>();
    }

    /// <summary>
    /// Creates a new browser window and switches the focus for future commands
    /// of this driver to the new window.
    /// </summary>
    /// <param name="minimizeCurrentWindow"></param>
    /// <param name="maximizeNewWindow"></param>
    /// <param name="scaleFactor"></param>
    /// <returns>A new window containing an instance of the Page Object specified by generic type parameter T</returns>
    public void OpenNewWindow(
        bool minimizeCurrentWindow = true,
        bool maximizeNewWindow = true,
        double scaleFactor = 0.8)
    {
        if (minimizeCurrentWindow)
        {
            WebDriver.Manage().Window.Minimize();
        } else if (maximizeNewWindow)
        {
            WebDriver.SetBrowserWindowSize(false, scaleFactor);
        }

        WebDriver.SwitchTo().NewWindow(WindowType.Window);
        WebDriver.SetBrowserWindowSize(maximizeNewWindow, scaleFactor);
        WebDriver.Navigate().GoToUrl("about:blank");
        WebDriver.ExecuteJavascript("window.stop();");
    }

    /// <summary>
    /// Creates a new browser window and switches the focus for future commands
    /// of this driver to the new window.
    /// </summary>
    /// <param name="minimizeCurrentWindow"></param>
    /// <param name="maximizeNewWindow"></param>
    /// <param name="scaleFactor"></param>
    /// <returns>A new window containing an instance of the Page Object specified by generic type parameter T</returns>
    public T OpenNewWindow<T>(
        bool minimizeCurrentWindow = true,
        bool maximizeNewWindow = true,
        double scaleFactor = 0.8)
    {
        if (minimizeCurrentWindow)
        {
            WebDriver.Manage().Window.Minimize();
        } else if (maximizeNewWindow)
        {
            WebDriver.SetBrowserWindowSize(false, scaleFactor);
        }

        WebDriver.SwitchTo().NewWindow(WindowType.Window);
        WebDriver.SetBrowserWindowSize(maximizeNewWindow, scaleFactor);
        WebDriver.Navigate().GoToUrl("about:blank");
        WebDriver.ExecuteJavascript("window.stop();");
        return CreatePage<T>();
    }

    /// <summary>
    /// Refreshes the current page.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>The PageObject specified by generic type parameter T</returns>
    public T ReloadPage<T>()
    {
        WebDriver.Navigate().Refresh();
        return CreatePage<T>();
    }

    /// <summary>
    /// Selects either the first frame on the page or the main document when a page contains iFrames.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>The Page Object specified by generic type parameter T</returns>
    public T SwitchBackToDefaultContent<T>()
    {
        WebDriver.SwitchTo().DefaultContent();
        return CreatePage<T>();
    }

    /// <summary>
    /// Instructs the driver to send future commands to the first frame or window.
    /// </summary>
    public void SwitchToFirstWindow() => WebDriver.SwitchTo().Window(WebDriver.WindowHandles.First());

    /// <summary>
    /// Instructs the driver to send future commands to the first frame or window.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>The Page Object specified by generic type parameter T</returns>
    public T SwitchToFirstWindow<T>()
    {
        WebDriver.SwitchTo().Window(WebDriver.WindowHandles.First());
        return CreatePage<T>();
    }

    /// <summary>
    /// Instructs the driver to send future commands to the current/new frame or window.
    /// </summary>
    public void SwitchToNewWindow() => WebDriver.SwitchTo().Window(WebDriver.WindowHandles.Last());

    /// <summary>
    /// Instructs the driver to send future commands to the current/new frame or window.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>The Page Object specified by generic type parameter T</returns>
    public T SwitchToNewWindow<T>()
    {
        WebDriver.SwitchTo().Window(WebDriver.WindowHandles.Last());
        return CreatePage<T>();
    }

    /// <summary>
    /// Instructs the driver to send future commands to the frame or window with handle <param name="hWnd"/>.
    /// </summary>
    /// <param name="hWnd"></param>
    /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
    public void SwitchToWindowByName(string hWnd)
    {
        if (WebDriver.WindowHandles.All(h => h != hWnd))
        {
            throw new NoSuchWindowException($"No window was found with the handle \"{hWnd}\"!");
        }

        WebDriver.SwitchTo().Window(hWnd);
    }

    /// <summary>
    /// Instructs the driver to send future commands to the frame or window with handle <param name="hWnd"/>.
    /// </summary>
    /// <param name="hWnd"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns>The Page Object specified by generic type parameter T</returns>
    public T SwitchToWindowByName<T>(string hWnd)
    {
        if (WebDriver.WindowHandles.All(h => h != hWnd))
        {
            throw new NoSuchWindowException($"No window was found with the handle \"{hWnd}\"!");
        }

        WebDriver.SwitchTo().Window(hWnd);
        return CreatePage<T>();

    }

    /// <summary>
    /// Instructs the driver to send future commands to the frame or window with a specific url
    /// </summary>
    /// <param name="url"></param>
    /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
    public void SwitchToWindowContainingUrl(string url)
    {
        if (WebDriver.WindowHandles.FirstOrDefault(h => WebDriver.SwitchTo().Window(h).Url.HasValue(url)) is not null)
        {
            return;
        }

        throw new NoSuchWindowException($"No window was found containing the url \"{url}\"!");
    }

    /// <summary>
    /// Instructs the driver to send future commands to the frame or window with a specific url
    /// </summary>
    /// <param name="url"></param>
    /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
    /// <typeparam name="T"></typeparam>
    /// <returns>The Page Object specified by generic type parameter T</returns>
    public T SwitchToWindowContainingUrl<T>(string url) => WebDriver.WindowHandles.FirstOrDefault(h => WebDriver.SwitchTo().Window(h).Url.HasValue(url)) is not null
        ? CreatePage<T>()
        : throw new NoSuchWindowException($"No window was found containing the url \"{url}\"!");

    /// <summary>
    /// Instructs the driver to send future commands to the frame or window with a specific title.
    /// Note this method should be avoided when web pages implement a common/generic title
    /// </summary>
    /// <param name="title"></param>
    /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
    public void SwitchToWindowWithTitle(string title)
    {
        if (WebDriver.WindowHandles.FirstOrDefault(h => WebDriver.SwitchTo().Window(h).Title.HasValue(title)) is not null)
        {
            return;
        }

        throw new NoSuchWindowException($"No window was found containing the title \"{title}\"!");
    }

    /// <summary>
    /// Instructs the driver to send future commands to the frame or window with a specific title.
    /// Note this method should be avoided when web pages implement a common/generic title
    /// </summary>
    /// <param name="title"></param>
    /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
    /// <typeparam name="T"></typeparam>
    /// <returns>The Page Object specified by generic type parameter T</returns>
    public T SwitchToWindowWithTitle<T>(string title) => WebDriver.WindowHandles.FirstOrDefault(h => WebDriver.SwitchTo().Window(h).Title.HasValue(title)) is not null
            ? CreatePage<T>()
            : throw new NoSuchWindowException($"No window was found containing the title \"{title}\"!");

    /// <summary>
    /// 
    /// </summary>
    /// <param name="button"></param>
    /// <param name="attribute"></param>
    /// <param name="before"></param>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
	public static void WaitForPlayToStartStop(
        WebControlBase button,
        string attribute,
        string before,
        ApplicationTimeouts timeout = ApplicationTimeouts.Long,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.Quick)
    {
        var condition = new Func<IWebDriver, bool>(_ => button.DomAttribute(attribute).DoesNotHaveValue(before));
        SeleniumBaseInstance.WaitFor(condition, timeout, pollInterval);
    }

    /// <summary>
    /// waits for a new browser window to open. Note that if no new window appears within the specified timeout, a WebDriverTimeoutException is thrown.
    /// </summary>
    /// <param name="cntCurrent"></param>
    /// <param name="timeout"></param>
    /// <param name="pollInterval"></param>
    public void WaitForNewWindow(
        int cntCurrent,
        ApplicationTimeouts timeout = ApplicationTimeouts.Long,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.Quick)
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > cntCurrent);
            SeleniumBaseInstance.WaitFor(condition, timeout, pollInterval);
        } catch (WebDriverTimeoutException e)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"{e}");
            throw;
        }
    }

    /// <summary>
    /// Waits for a new browser window to open and returns a page object of the specified type.
    /// </summary>
    /// <remarks>If no new window appears within the specified timeout, a WebDriverTimeoutException is thrown.
    /// This method is typically used after an action that is expected to open a new browser window or tab.</remarks>
    /// <typeparam name="T">The type of the page object to return. Must have a parameterless constructor.</typeparam>
    /// <param name="cntCurrent">The current number of open browser windows. The method waits until the number of windows exceeds this value.</param>
    /// <param name="timeout">The maximum amount of time to wait for a new window to appear. The default is ApplicationTimeouts.Long.</param>
    /// <param name="pollInterval">The interval at which to poll for the new window. The default is ApplicationTimeouts.Quick.</param>
    /// <returns>A page object of type T representing the newly opened window.</returns>
    public T WaitForNewWindow<T>(
        int cntCurrent,
        ApplicationTimeouts timeout = ApplicationTimeouts.Long,
        ApplicationTimeouts pollInterval = ApplicationTimeouts.Quick)
    {
        try
        {
            var condition = new Func<IWebDriver, bool>(d => d.WindowHandles.Count > cntCurrent);

            SeleniumBaseInstance.WaitFor(condition, timeout, pollInterval);
            return CreatePage<T>();
        } catch (WebDriverTimeoutException e)
        {
            SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"{e}");
            throw;
        }
    }

    private static DriverTypes DriverType => SeleniumBaseInstance.DriverType;

    private static string GetAxeArtifactName(string reportDescription, string pageUrl)
    {
        const int maxArtifactNameLength = 80;

        var rawArtifactName = reportDescription;
        var useCamelCase = true;

        if (string.IsNullOrWhiteSpace(rawArtifactName))
        {
            rawArtifactName = pageUrl;

            if (Uri.TryCreate(pageUrl, UriKind.Absolute, out var parsedUrl))
            {
                var pathSegments = parsedUrl.AbsolutePath
                    .Split('/', StringSplitOptions.RemoveEmptyEntries);

                if (pathSegments.Length == 0)
                {
                    rawArtifactName = parsedUrl.Host.Split('.').FirstOrDefault() ?? parsedUrl.Host;
                    useCamelCase = false;
                } else
                {
                    rawArtifactName = pathSegments.Last();
                    useCamelCase = rawArtifactName.Any(character => !char.IsLetterOrDigit(character));
                }
            }
        }

        var words = new List<string>();
        var currentWord = new StringBuilder();

        foreach (var character in rawArtifactName)
        {
            if (char.IsLetterOrDigit(character))
            {
                currentWord.Append(character);
                continue;
            }

            if (currentWord.Length > 0)
            {
                words.Add(currentWord.ToString());
                currentWord.Clear();
            }
        }

        if (currentWord.Length > 0)
        {
            words.Add(currentWord.ToString());
        }

        var formattedName = string.Concat(words.Select(word =>
        {
            var lowerWord = word.ToLowerInvariant();
            return char.ToUpperInvariant(lowerWord[0]) + lowerWord[1..];
        }));

        if (!useCamelCase)
        {
            formattedName = formattedName.ToLowerInvariant();
        }

        if (string.IsNullOrWhiteSpace(formattedName))
        {
            throw new TestException("RunAxeCheck could not derive a valid artifact name from reportDescription or page URL.");
        }

        if (formattedName.Length > maxArtifactNameLength)
        {
            formattedName = formattedName[..maxArtifactNameLength];
        }

        return formattedName;
    }

    /// <summary>
    /// Creates an instance of the hidden element of the specified type located by <paramref name="findsBy"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="findsBy"></param>
    /// <param name="sw"></param>
    /// <param name="searchContext"></param>
    /// <param name="failIfNotFound"></param>
    /// <param name="failIfNotVisible"></param>
    /// <returns>The object specified by generic type parameter T</returns>
    /// <exception cref="NoSuchElementException"></exception>
    private static T GetHiddenControl<T>(
        By findsBy,
        Stopwatch sw,
        ISearchContext? searchContext = null,
        bool failIfNotFound = true,
        bool failIfNotVisible = false) where T : IWebControl
    {
        var element = searchContext is not null
            ? searchContext.GetWebElements(SeleniumBaseInstance, findsBy).FirstOrDefault()
            : WebDriver.GetWebElements(SeleniumBaseInstance, findsBy).FirstOrDefault();
        var msg = new StringBuilder()
            .Append($"The locator \"{findsBy.Criteria}\" returned no elements after {sw.ElapsedMilliseconds} milliseconds.")
            .Append("Please verify that the locator is correct and that the control exists in the DOM for the current page!")
            .ToString();

        if (element is null && failIfNotFound && failIfNotVisible)
        {
            throw new NoSuchElementException(msg);
        }

        return element is null
            ? (T)Activator.CreateInstance(typeof(T), null, SeleniumBaseInstance)!
            : (T)Activator.CreateInstance(typeof(T), element, SeleniumBaseInstance)!;
    }
}