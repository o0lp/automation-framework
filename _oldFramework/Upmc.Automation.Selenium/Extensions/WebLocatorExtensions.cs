#nullable enable
namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// web locator extension methods
/// </summary>
public static class WebLocatorExtensions
{
    extension(By by)
    {
        /// <summary>
        /// Checks whether the element identified by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// currently exists in the DOM
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <returns></returns>
        public bool DoesElementExist(
            SeleniumBase seleniumBase) => seleniumBase.WebDriver.GetWebElements(seleniumBase, by).Any();

        /// <summary>
        /// Checks whether the element identified by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// does not currently exist in the DOM
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <returns></returns>
        public bool ElementDoesNotExist(
            SeleniumBase seleniumBase) => seleniumBase.WebDriver.GetWebElements(seleniumBase, by).IsEmpty();

        /// <summary>
        /// Repeatedly applies conditional logic to check whether the element identified
        /// by the specified <see cref="T:OpenQA.Selenium.By">locator</see> exists in the
        /// DOM or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        /// <returns></returns>
        public bool ElementExists(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Fast,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
        {
            try
            {
                var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementExists(seleniumBase, by));
                return by.DoesElementExist(seleniumBase) || seleniumBase.WaitUntil(condition, timeout, pollInterval);
            } catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Repeatedly applies conditional logic to check whether the element identified by 
        /// the specified <see cref="T:OpenQA.Selenium.By">locator</see> exists in the
        /// current context or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="parent"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        /// <returns></returns>
        public bool ElementExists(
            SeleniumBase seleniumBase,
            IWebControl parent,
            ApplicationTimeouts timeout = ApplicationTimeouts.Fast,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
        {
            try
            {
                var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementExists(seleniumBase, by, parent));
                return by.DoesElementExist(seleniumBase) || seleniumBase.WaitUntil(condition, timeout, pollInterval);
            } catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Repeatedly applies conditional logic to check whether the element identified by
        /// the specified <see cref="T:OpenQA.Selenium.By">locator</see> is present in the DOM
        /// or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="parent"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        /// <returns></returns>
        public bool ElementExists(
            SeleniumBase seleniumBase,
            IWebElement parent,
            ApplicationTimeouts timeout = ApplicationTimeouts.Fast,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
        {
            try
            {
                var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementExists(seleniumBase, by, parent));
                return by.DoesElementExist(seleniumBase) || seleniumBase.WaitUntil(condition, timeout, pollInterval);
            } catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks whether the element identified by the specified
        /// <see cref="T:OpenQA.Selenium.By">locator</see>
        /// contains a style attribute indicating  the element is
        /// <see>blocked
        ///     <cref>https://www.w3schools.com/css/css_display_visibility.asp</cref>
        /// </see>/>
        /// on the page
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <returns>Boolean value</returns>
        public bool ElementIsBlocked(
            SeleniumBase seleniumBase) => seleniumBase
            .GetElements<ElementBase>(by)
            .Any(e =>
            {
                var style = e.Style.Split(";").FirstOrDefault(s => s.HasValue("display"));
                return style is not null && (style.Split(":").Last().HasValue("block"));
            });

        /// <summary>
        /// Repeatedly applies conditional logic to check indicating whether an element identified by
        /// the specified <see cref="T:OpenQA.Selenium.By">locator</see> is enabled on the page or
        /// until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        /// <returns></returns>
        public bool ElementIsEnabled(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Fast,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
        {
            var condition = new Func<IWebDriver, bool>(d => d.GetWebElements(seleniumBase, by).Any(x => x.Enabled));
            var ignoredExceptions = new[] { typeof(NoSuchElementException), typeof(StaleElementReferenceException) };
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            return seleniumBase.WaitForConditionIgnoringExceptions(condition, ignoredExceptions, timeout, pollInterval, message);
        }

        /// <summary>
        /// Checks whether an element identified by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// is <see>hidden
        ///     <cref>:https://www.w3schools.com/css/css_display_visibility.asp</cref>
        /// </see>/> on the
        /// page
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <returns></returns>
        public bool ElementIsHidden(SeleniumBase seleniumBase) => seleniumBase
            .GetElements<ElementBase>(by)
            .Any(e =>
            {
                var style = e.Style.Split(";").FirstOrDefault(s => s.HasValue("display") || s.HasValue("visibility"));
                return style is not null && (style.Split(":").Last().HasValue("none") || style.HasValue("hidden"));
            });

        /// <summary>
        /// Repeatedly applies conditional logic to check that the required element is not visible on the page
        /// or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        /// <returns></returns>
        public bool ElementIsNotVisible(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Fast,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
        {
            var condition = new Func<IWebDriver, bool>(d => d.GetWebElements(seleniumBase, by).All(x => !x.Displayed));
            var ignoredExceptions = new[]
            {
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException)
        };
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            return seleniumBase.WaitForConditionIgnoringExceptions(condition, ignoredExceptions, timeout, pollInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to check whether the element identified by
        /// the specified <see cref="T:OpenQA.Selenium.By">locator</see> is visible on the page
        /// or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        /// <returns></returns>
        public bool ElementIsVisible(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Fast,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
        {
            var condition = new Func<IWebDriver, bool>(d => d.GetWebElements(seleniumBase, by).Any(x => x.Displayed));
            var ignoredExceptions = new[]
            {
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException)
        };
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            return seleniumBase.WaitForConditionIgnoringExceptions(condition, ignoredExceptions, timeout, pollInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to check whether the element identified by the specified
        /// <see cref="T:OpenQA.Selenium.By">locator</see> is visible on the page or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="parent"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        /// <returns></returns>
        public bool ElementIsVisible(
            SeleniumBase seleniumBase,
            WebControlBase parent,
            ApplicationTimeouts timeout = ApplicationTimeouts.Fast,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast) => by.ElementIsVisible(seleniumBase, parent.WrappedElement, timeout, pollInterval);

        /// <summary>
        /// Repeatedly applies conditional logic to check whether the element identified by the
        /// specified <see cref="T:OpenQA.Selenium.By">locator</see> is visible on the page
        /// or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="parent"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        /// <returns></returns>
        public bool ElementIsVisible(
            SeleniumBase seleniumBase,
            IWebElement parent,
            ApplicationTimeouts timeout = ApplicationTimeouts.Fast,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.SuperFast)
        {
            var condition = new Func<IWebDriver, bool>(_ => parent.GetWebElements(seleniumBase, by).Any(x => x.Displayed));
            var ignoredExceptions = new[]
            {
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException)
        };
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            return seleniumBase.WaitForConditionIgnoringExceptions(condition, ignoredExceptions, timeout, pollInterval, message);
        }

        /// <summary>
        /// Checks whether the element identified by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// no longer exists in the DOM
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <returns></returns>
        public bool ElementNoLongerExists(SeleniumBase seleniumBase) => seleniumBase.WebDriver.GetWebElements(seleniumBase, by).IsEmpty();

        /// <summary>
        /// Checks whether the element identified by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// is visible on the page or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <returns></returns>
        public bool IsVisible(SeleniumBase seleniumBase) => seleniumBase.WebDriver.GetWebElements(seleniumBase, by).Any(e => e.Displayed);

        /// <summary>
        /// Repeatedly applies conditional logic checking that the required pseudo-element that matches
        /// the specified <see cref="T:OpenQA.Selenium.By">locator</see>  is present on the web page or
        /// until the timeout expires.
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="pseudoElement"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        /// <param name="property"></param>
        public void WaitForPseudoElement(
            SeleniumBase seleniumBase,
            string pseudoElement,
            string property = "",
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            var selector = by.Criteria;
            var driver = seleniumBase.WebDriver;
            var ignoredExceptions = new[] { typeof(Exception) };
            var jScript = property.IsNullOrEmpty()
                ? $"return window.getComputedStyle(document.querySelector('{selector}'),'::{pseudoElement}').length !== 0;"
                : $"return window.getComputedStyle(document.querySelector('{selector}'),'::{pseudoElement}').getPropertyValue('{property}').length !== 0;";
            var condition = new Func<IWebDriver, bool>(_ => driver.ExecuteJavascript<bool>(jScript));
            var message = $"the pseudo element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            seleniumBase.WaitForConditionIgnoringExceptions(condition, ignoredExceptions, timeout, pollingInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic checking that all elements present on the web page that matches
        /// the specified <see cref="T:OpenQA.Selenium.By">locator</see> are visible or until the timeout expires.
        /// <see cref="T:https://www.w3schools.com/css/css_display_visibility.asp">Visibility</see> means that the
        /// elements are not only displayed but also have a height and width that is greater than 0.
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollInterval"></param>
        public void WaitForVisibilityOfAllElements(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollInterval = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.VisibilityOfAllElementsLocatedBy(by));
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            seleniumBase.WaitFor(() => condition, timeout, pollInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether an instance of the
        /// element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see> is blocked in the current context, and
        /// is configured to ignore NoSuchElementExceptions and StaleElementReferenceException
        /// exceptions while waiting for the required condition or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilBlocked(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(d =>
            {
                var elements = d.GetElements<ElementBase>(by);
                return elements.FirstOrDefault(x => x.Style.Split(":").Any(s => s.HasValue("block;"))) is not null;
            });
            var ignoredExceptions = new[] { typeof(NoSuchElementException), typeof(StaleElementReferenceException) };
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            seleniumBase.WaitForConditionIgnoringExceptions(condition, ignoredExceptions, timeout, pollingInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether an instance of the
        /// element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// is clickable in the current context or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollIntervalMs"></param>
        public void WaitUntilClickAble(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollIntervalMs = ApplicationTimeouts.Fast)
        {
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";
            seleniumBase.WaitForCondition(ExpectedConditions.ElementToBeClickAble(by), timeout, pollIntervalMs, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether an instance of the
        /// element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// is enabled in the current context or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilEnabled
        (
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(_ => by.ElementIsEnabled(seleniumBase));
            var message = $"the element located by \"{by.Criteria}\" was not enabled before the expiration of the timeout";

            seleniumBase.WaitFor(condition, timeout, pollingInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether an instance of the
        /// element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// exists in the current context or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilExists(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            if (by.DoesElementExist(seleniumBase))
            {
                return;
            }

            var condition = ExpectedConditions.ElementExists(seleniumBase, by);
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout!";

            seleniumBase.WaitFor(condition, timeout, pollingInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether an instance of the
        /// child element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// exists in the current context or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="parent"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilExists(
            SeleniumBase seleniumBase,
            WebControlBase parent,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            by.WaitUntilExists(seleniumBase, parent.WrappedElement, timeout, pollingInterval);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether an instance of the
        /// element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// exists in the current context or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="parent"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilExists(
            SeleniumBase seleniumBase,
            IWebElement parent,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            if (by.DoesElementExist(seleniumBase))
            {
                return;
            }

            var condition = ExpectedConditions.ElementExists(seleniumBase, by, parent);
            var message = $"the child of the {parent.TagName} element located by \"{by.Criteria}\" was not found to exist in the DOM before the expiration of the timeout interval!";

            seleniumBase.WaitFor(condition, timeout, pollingInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether an instance of the
        /// element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// no longer exists in the current context or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilNoLongerExists(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Medium,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            if (by.ElementDoesNotExist(seleniumBase))
            {
                return;
            }

            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout!";

            seleniumBase.WaitFor(() => by.ElementDoesNotExist(seleniumBase), timeout, pollingInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether an instance of the
        /// element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// is no longer visible in the current context or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilNoLongerVisible(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            if (by.ElementDoesNotExist(seleniumBase))
            {
                return;
            }

            var condition = new Func<IWebDriver, bool>(ExpectedConditions.InvisibilityOfElementLocated(by));
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";
            seleniumBase.WaitFor(condition, timeout, pollingInterval, message);
        }

        /// <summary>
        /// waits until the element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilStale(
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.StalenessOf(seleniumBase, by));
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            seleniumBase.WaitFor(condition, timeout, pollingInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to derive whether instance of the
        /// required element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// exists in the current context until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilVisible
        (
            SeleniumBase seleniumBase,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementIsVisibleBy(seleniumBase, by));
            var message = $"the element located by \"{by.Criteria}\" did not meet the required condition before the expiration of the timeout";

            seleniumBase.WaitFor(condition, timeout, pollingInterval, message);
        }

        /// <summary>
        /// Repeatedly applies conditional logic to wait until the child of the parent
        /// element located by the specified <see cref="T:OpenQA.Selenium.By">locator</see>
        /// is visible on the current page or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="parent"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilVisible
        (
            SeleniumBase seleniumBase,
            WebControlBase parent,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast) => by.WaitUntilVisible(seleniumBase, parent.WrappedElement, timeout, pollingInterval);

        /// <summary>
        /// Repeatedly applies conditional logic to wait until the element located
        /// by the specified <see cref="T:OpenQA.Selenium.By">locator</see> is visible
        /// on the current page or until the timeout expires
        /// </summary>
        /// <param name="seleniumBase"></param>
        /// <param name="parent"></param>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        public void WaitUntilVisible
        (
            SeleniumBase seleniumBase,
            IWebElement parent,
            ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
            ApplicationTimeouts pollingInterval = ApplicationTimeouts.Fast)
        {
            var condition = new Func<IWebDriver, bool>(ExpectedConditions.ElementIsVisibleBy(seleniumBase, by, parent));
            var message = $"the child of the {parent.TagName} element located by \"{by.Criteria}\" was not found to be displayed before the expiration of the timeout";

            seleniumBase.WaitFor(condition, timeout, pollingInterval, message);
        }
    }

    extension(SeleniumBase seleniumBase)
    {
        /// <summary>
        /// Repeatedly applies conditional logic checking whether the required pseudo-element that matches
        /// the specified <see cref="T:OpenQA.Selenium.By">locator</see> is present on the web page or until the timeout expires.
        /// </summary>
        /// <param name="by"></param>
        /// <param name="pseudoElement"></param>
        /// <param name="max"></param>
        /// <param name="delay"></param>
        public void WaitForPseudoElement(
            By by,
            string pseudoElement,
            int max = 25,
            ApplicationTimeouts delay = ApplicationTimeouts.SuperFast)
        {
            var criteria = by.Criteria;
            var jScript = $"return window.getComputedStyle(document.querySelector('{criteria}'),':{pseudoElement}').length !== 0;";
            var message = $"the pseudo element located by \"{criteria}\" did not meet the required condition before the expiration of the timeout";
            var wrappedDriver = seleniumBase.WebDriver.WrappedDriver;

            seleniumBase.WriteEvent(LogEventType.Debug, $"Script: {jScript}");

            for (var i = 1; i <= max; i++)
            {
                try
                {
                    var content = (string)wrappedDriver.ExecuteJavascript(jScript)!;
                    if (!content.IsNullOrEmpty())
                    {
                        return;
                    }
                } catch (Exception e)
                {
                    if (i == max)
                    {
                        seleniumBase.WriteEvent(LogEventType.Warning, $"{i} {message} {e.Message}");
                    }

                    delay.TimeoutToInt().MatchApplicationTimeout().WaitForCustomTaskAsync().AsTaskResultAsync();
                }
            }
        }
    }
}