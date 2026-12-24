namespace Upmc.Automation.Selenium.WebDriver;

/// <summary>
/// Provides methods to create and manage Android WebDriver/Appium driver instances and emulators.
/// </summary>
public class AndroidDriverTypeInstance : IWebDriverTypeInstance
{
    /// <summary>
	/// Creates a new Android WebDriver instance using Appium.
	/// </summary>
	/// <returns>A configured <see cref="WebDriverType"/> instance for Android.</returns>
	public WebDriverType Create()
    {
        try
        {
            SeleniumSettings.AndroidSdkManagerInstance.CreateEmulator();

            var options = SeleniumSettings.SELENIUM_DEVICE_PLATFORM.SetAppiumOptions();
            var service = AppiumServiceBuilderExtensions
                .BuildAppiumService()
                .PopulateWith(options);

            service.Start();
            return new WebDriverType((int)service.GetId())
            {
                WebDriver = new EventFiringWebDriver(new AndroidDriver(service, options))
            };
        } catch (Exception e)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole(e.Message);
            throw;
        }
    }
}