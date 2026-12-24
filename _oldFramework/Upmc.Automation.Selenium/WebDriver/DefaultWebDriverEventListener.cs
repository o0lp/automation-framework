namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Default event listener for WebDriver events, providing logging for various WebDriver actions.
/// </summary>
// ReSharper disable once ClassNeverInstantiated.Global
public class DefaultWebDriverEventListener : EventFiringWebDriver
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DefaultWebDriverEventListener"/> class.
    /// </summary>
    /// <param name="driver">The underlying <see cref="IWebDriver"/> instance.</param>
    protected DefaultWebDriverEventListener(IWebDriver driver) : base(driver) { }

    /// <summary>
    /// Called after an alert is dismissed.
    /// </summary>
    public static void AfterAlertDismiss(object sender, WebElementEventArgs e) => ReportLogLevel.INFORMATION.WriteToConsole($"The AfterAlertDismiss event was fired. The \"{e.Element.Text}\" alert was dismissed!");

    /// <summary>
    /// Called after an alert is accepted.
    /// </summary>
    public static void AfterAlertAccept(object sender, WebElementEventArgs e) => ReportLogLevel.INFORMATION.WriteToConsole($"The AfterAlertAccept event was fired. The \"{e.Element.Text}\" alert was accepted!");

    /// <summary>
    /// Called after an element is found by a search method.
    /// </summary>
    public static void AfterFindsBy(object sender, FindElementEventArgs e) => ReportLogLevel.INFORMATION.WriteToConsole("The AfterFindsBy event fired.");

    /// <summary>
    /// Called after navigation back.
    /// </summary>
    public static void AfterNavigateBack(object sender, WebDriverNavigationEventArgs e) => ReportLogLevel.INFORMATION.WriteToConsole("The AfterNavigateBack event was fired");

    /// <summary>
    /// Called after navigation to a URL.
    /// </summary>
    public static void AfterNavigatedTo(object sender, WebDriverNavigationEventArgs e) => ReportLogLevel.INFORMATION.WriteToConsole($"The AfterNavigatedTo event was fired. Url: \"{e.Url}\"");

    /// <summary>
    /// Called before clicking on an element.
    /// </summary>
    public static void BeforeClickOn(object sender, WebElementEventArgs e) => ReportLogLevel.INFORMATION.WriteToConsole($"The BeforeClickOn event was fired. Value: {e.Element.GetDomAttribute("value")}");

    /// <summary>
    /// Called before an element is found by a search method.
    /// </summary>
    public static void BeforeFindsBy(object sender, FindElementEventArgs e) => ReportLogLevel.INFORMATION.WriteToConsole($"The BeforeFindsBy event was fired while searching for {e.FindMethod}");

    /// <summary>
    /// Called after an element is clicked.
    /// </summary>
    public static void OnElementClicked(object sender, WebElementEventArgs e)
    {
        try
        {
            if (e.Element.TagName.IsNullOrEmpty())
            {
                return;
            }

            ReportLogLevel.INFORMATION.WriteToConsole(e.Element.Text.IsNullOrEmpty()
                ? $"The OnElementClicked event was fired after an element with the \"<{e.Element.TagName}>\" tag was clicked!"
                : $"The OnElementClicked event was fired after an element with the \"<{e.Element.TagName}>\" tag and text \"{e.Element.Text}\" was clicked!");
        } catch (Exception)
        {
            //ignore
        }
    }

    /// <summary>
    /// Called before an element is clicked.
    /// </summary>
    public static void OnElementClicking(object sender, WebElementEventArgs e)
    {
        ReportLogLevel.INFORMATION.WriteToConsole(e.Element.Text.IsNullOrEmpty()
            ? $"The OnElementClicking event was fired because an element with the \"<{e.Element.TagName}>\" tag is being clicked."
            : $"The OnElementClicking event was fired because an element with the \"<{e.Element.TagName}>\" tag and text \"{e.Element.Text}\" is being clicked.");
    }

    /// <summary>
    /// Called after an element's value has changed.
    /// </summary>
    public static void OnElementValueChanged(object sender, WebElementValueEventArgs e)
    {
        var className = e.Element.GetDomAttribute("class");
        var tag = e.Element.TagName;
        var attribute = className.IsNullOrEmpty() ? tag : className;

        ReportLogLevel.INFORMATION.WriteToConsole($"The OnElementValueChanged event was fired when an \"{attribute}\" element value was changed to {e.Value}!");
    }

    /// <summary>
    /// Called before an element's value is changed.
    /// </summary>
    public static void OnElementValueChanging(object sender, WebElementValueEventArgs e)
    {
        var className = e.Element.GetDomAttribute("class");
        var tag = e.Element.TagName;
        var attribute = className.IsNullOrEmpty() ? tag : className;

        ReportLogLevel.INFORMATION.WriteToConsole($"The OnElementValueChanging event was fired when an \"{attribute}\" element value is changing to {e.Value}!");
    }

    /// <summary>
    /// Called when a WebDriver exception is thrown.
    /// </summary>
    public static void OnExceptionThrown(object sender, WebDriverExceptionEventArgs e)
    {
        var exceptionName = e.ThrownException.GetType().Name;

        switch (exceptionName)
        {
            //case "ElementNotVisibleException":
            //case "StaleElementReferenceException":
            case "NoAlertPresentException":
                ReportLogLevel.INFORMATION.WriteToConsole($"{exceptionName} - {e.ThrownException.Message}");
                break;
            default:
                ReportLogLevel.EXCEPTION.WriteToConsole($"See Error: {exceptionName} - {e.ThrownException.Message}");
                break;
        }
    }

    /// <summary>
    /// Called after navigation to a new URL is completed.
    /// </summary>
    public static void OnNavigatedTo(object sender, WebDriverNavigationEventArgs e) => ReportLogLevel.INFORMATION.WriteToConsole($"The OnNavigatedTo event was fired. Navigated to {e.Driver.Url}");
}