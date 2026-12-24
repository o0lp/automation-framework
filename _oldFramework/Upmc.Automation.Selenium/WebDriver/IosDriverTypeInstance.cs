namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Provides methods to create and manage iOS WebDriver/Appium driver instances.
/// </summary>
public class IosDriverTypeInstance : IWebDriverTypeInstance
{
    /// <summary>
    /// Creates and initializes a new instance of the WebDriverType for the Apple platform.
    /// </summary>
    /// <remarks>
    /// Sets up the Appium service with the appropriate options for the Apple platform
    /// and starts the service. It is important to handle any exceptions that may occur
    /// during the creation process, as they will be logged and rethrown.
    ///
    /// simctl: Control iOS Simulators from the command line 
    /// <see href="https://medium.com/xcblog/simctl-control-ios-simulators-from-command-line-78b9006a20dc"/>
    /// <see href="https://suelan.github.io/2020/02/05/iOS-Simulator-from-the-Command-Line"/>
    /// * List Simulators: View all available simulators, their device types, OS versions, and UDIDs.
    ///    xcrun simctl list
    ///    xcrun simctl list --json (for machine-readable output)
    /// * Managing Devices:
    ///    xcrun simctl boot [ device - udid ]
    ///    xcrun simctl create [ name ] [ device-type ] [ OS-version ]
    ///    xcrun simctl delete [ device-udid ] or unavailable
    ///    xcrun simctl shutdown [ device-udid ] or all
    /// </remarks>
    /// <returns>A WebDriverType instance representing the newly created WebDriver, configured for interacting with
    /// an iOS application.</returns>
    public WebDriverType Create()
    {
        try
        {
            var options = Platforms.Apple.SetAppiumOptions();
            var service = AppiumServiceBuilderExtensions
                .BuildAppiumService()
                .PopulateWith(options);

            service.Start();
            return new WebDriverType((int)service.GetId())
            {
                WebDriver = new EventFiringWebDriver(new IOSDriver(service, options))
            };
        } catch (Exception e)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole(e.Message);
            throw;
        }
    }
}