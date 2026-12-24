#nullable enable
namespace Upmc.Automation.Selenium.Tests.TestViews;

/// <summary>
/// Provides a base view for framework-level UI automation tests, including page navigation, cookie management, and page load handling.
/// </summary>
public class FrameworkTestsBaseView(SeleniumBase seleniumBase) : PageObjectsBase(seleniumBase)
{
    /// <summary>
    /// Gets or sets the test page caption for the current view.
    /// </summary>
    protected TestPageCaptions TestPageCaption { get; set; }

    /// <summary>
    /// Waits for the page to load and throws an exception if there are unloaded resources or errors.
    /// </summary>
    /// <param name="timeoutMs">The timeout to wait for the page to load.</param>
    protected static void WaitForPageToLoad(ApplicationTimeouts timeoutMs = ApplicationTimeouts.Medium)
    {
        SeleniumBaseInstance.WebDriver.SwitchTo().ActiveElement();
        SeleniumBaseInstance.WaitForPageIdleState(timeoutMs);
        var message = SeleniumBaseInstance.WebDriver.GetUnloadedPageResources();

        if (message.IsNullOrEmpty() || message.Contains("typeof $ === undefined"))
        {
            return;
        }

        throw new WebDriverException(message);
    }

    /// <summary>
    /// Deletes all cookies in the browser and returns a new page view of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the page view to return.</typeparam>
    /// <returns>A new page view of type <typeparamref name="T"/>.</returns>
    public T DeleteAllCookies<T>()
    {
        SeleniumBaseInstance.WebDriver.Manage().Cookies.DeleteAllCookies();
        return CreatePage<T>();
    }

    /// <summary>
    /// Opens the specified SeleniumDev view and waits for the page to be visible.
    /// </summary>
    /// <param name="link">The available page link to open.</param>
    /// <returns>A <see cref="FrameworkTestsView"/> for the opened page.</returns>
    public FrameworkTestsView OpenSeleniumDevView(AvailablePageLinks link)
    {
        var baseUri = new Uri(FrameworkTestingSettings.SELENIUM_DEV_URL);
        var by = link.Locator ?? throw new NotImplementedException($"A locator has not been implemented for the \"{link.RelativePath}\" page !");
        var uri = new Uri(baseUri, link.RelativePath);

        SeleniumBaseInstance.NavigateToUri(uri);
        by.WaitUntilVisible(SeleniumBaseInstance, MediumShortTimeout, FastTimeout);
        return CreatePage<FrameworkTestsView>();
    }

    /// <summary>
    /// Opens the specified SeleniumDev view and waits for the page to be visible.
    /// </summary>
    /// <param name="link">The available page link to open.</param>
    /// <returns>A <see cref="FrameworkTestsView"/> for the opened page.</returns>
    public FrameworkTestsView OpenSeleniumHqView(AvailablePageLinks link)
    {
        var baseUri = new Uri(FrameworkTestingSettings.SELENIUM_HQ_URL);
        var by = link.Locator ?? throw new NotImplementedException($"A locator has not been implemented for the \"{link.RelativePath}\" page !");
        var uri = new Uri(baseUri, link.RelativePath);

        SeleniumBaseInstance.NavigateToUri(uri);
        by.WaitUntilVisible(SeleniumBaseInstance, MediumShortTimeout, FastTimeout);
        return CreatePage<FrameworkTestsView>();
    }

    /// <summary>
    /// Gets or sets the application title for the current view.
    /// </summary>
    private TestPageTitles AppTitle { get; set; }

    /// <summary>
    /// Navigates to the home page and waits for the page to load and the expected caption to be visible.
    /// </summary>
    /// <param name="uri">The URI of the home page.</param>
    private void NavigateToHomePage(Uri uri)
    {
        var appTitle = AppTitle.Description();
        var by = By.CssSelector("div > h1");
        var browser = SeleniumSettings.SELENIUM_BROWSER_TYPE;
        var caption = TestPageCaption.Description();
        var waitFor = new Func<IWebDriver, bool>(d => d.FindElements(by).Any(h => h.Text.Trim().ContainsValue(caption)));

        SeleniumBaseInstance.WriteEvent(LogEventType.Debug, $"Starting the application in a new instance of the {browser} browser.", false);
        SeleniumBaseInstance.NavigateToUri(uri);
        WaitForPageToLoad();
        SeleniumBaseInstance.WaitFor(waitFor, MediumTimeout, QuickTimeout);

        var pageTitle = SeleniumBaseInstance.WebDriver.Title.Trim();
        pageTitle.Should().Contain(appTitle, $"The current Webpage with title \"{pageTitle}\" was not expected at this time!");
    }
}