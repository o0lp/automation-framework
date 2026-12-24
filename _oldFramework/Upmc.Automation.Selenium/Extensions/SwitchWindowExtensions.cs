namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// switch window extension methods
/// </summary>
public static class SwitchWindowExtensions
{
    extension(EventFiringWebDriver webDriver)
    {
        /// <summary>
        /// Instructs the driver to send future commands to the first frame or window.
        /// <see cref="T:OpenQA.Selenium.SwitchTo">SwitchTo</see>/>
        /// </summary>
        /// <returns>An <see cref="T:OpenQA.Selenium.IWebDriver" /> instance focused on the given window.</returns>
        /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
        public IWebDriver SwitchToFirstWindow()
        {
            var hWnd = webDriver.WindowHandles.First();
            return webDriver.SwitchTo().Window(hWnd);
        }

        /// <summary>
        /// Instructs the driver to send future commands to the current/new frame or window.
        /// <see cref="T:OpenQA.Selenium.SwitchTo">SwitchTo</see>/>
        /// </summary>
        /// <returns>An <see cref="T:OpenQA.Selenium.IWebDriver" /> instance focused on the given window.</returns>
        /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
        public IWebDriver SwitchToNewWindow() => webDriver.SwitchTo().Window(webDriver.WindowHandles.Last());

        /// <summary>
        /// Instructs the driver to send future commands to the frame or window with handle <param name="hWnd"/>.
        /// </summary>
        /// <returns>An <see cref="T:OpenQA.Selenium.IWebDriver" /> instance focused on the given window.</returns>
        /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
        public IWebDriver SwitchToWindowByName(string hWnd) => webDriver.SwitchTo().Window(hWnd);

        /// <summary>
        /// Instructs the driver to send future commands to the frame or window with a specific url
        /// </summary>
        /// <param name="url"></param>
        /// <returns>An <see cref="T:OpenQA.Selenium.IWebDriver" /> instance focused on the given window.</returns>
        /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
        public IWebDriver SwitchToWindowContainingUrl(string url)
        {
            foreach (var handle in webDriver.WindowHandles)
            {
                if (webDriver.SwitchTo().Window(handle).Url.HasValue(url))
                {
                    break;
                }
            }

            return webDriver;
        }

        /// <summary>
        /// Instructs the driver to send future commands to the frame or window with a specific title.
        /// Note this method should be avoided when web pages implement a common/generic title
        /// <see cref="T:OpenQA.Selenium.SwitchTo">SwitchTo</see>/>
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns>An <see cref="T:OpenQA.Selenium.IWebDriver" /> instance focused on the given window.</returns>
        /// <exception cref="T:OpenQA.Selenium.NoSuchWindowException">If the window cannot be found.</exception>
        public IWebDriver SwitchToWindowWithTitle(string searchParam)
        {
            foreach (var handle in webDriver.WindowHandles)
            {
                if (webDriver.SwitchTo().Window(handle).Title.HasValue(searchParam))
                {
                    break;
                }
            }

            return webDriver;
        }
    }
}