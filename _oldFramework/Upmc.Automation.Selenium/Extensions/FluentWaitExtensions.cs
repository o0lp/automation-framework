namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// fluent wait extension methods
/// </summary>
public static class FluentWaitExtensions
{
    extension(SeleniumBase seleniumBase)
    {
        /// <summary>
        /// Extension method of the implementation of <see cref="FluentWait"/>
        /// </summary>
        /// <param name="timeout"></param>
        /// <param name="pollingInterval"></param>
        /// <param name="exception"></param>
        /// <param name="failOnError"></param>
        /// <param name="ignoredExceptionTypes"></param>
        /// <returns></returns>
        public FluentWait FluentWaitBuilder(
            ApplicationTimeouts timeout,
            ApplicationTimeouts pollingInterval,
            string exception = "Failed to meet the expected condition before expiration of specified timeout!",
            bool failOnError = true,
            IReadOnlyList<Type> ignoredExceptionTypes = null) => new(seleniumBase, timeout, pollingInterval, exception, failOnError, ignoredExceptionTypes);
    }
}