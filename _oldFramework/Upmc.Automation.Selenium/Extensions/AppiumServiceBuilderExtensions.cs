namespace Upmc.Automation.Selenium.Extensions;

/// <summary>
/// Provides extension methods for building and configuring Appium services and options.
/// </summary>
public static class AppiumServiceBuilderExtensions
{
    /// <summary>
    /// Builds a new Appium local service using the default builder.
    /// </summary>
    /// <returns>The built <see cref="AppiumLocalService"/> instance.</returns>
    public static AppiumLocalService BuildAppiumService() => new AppiumServiceBuilder().UsingAnyFreePort().Build(); // Uses any available free port;

    /// <summary>
    /// Creates an Android Virtual Device (AVD) using the specified settings if it does not already exist.
    /// </summary>
    /// <remarks>This method checks if an AVD with the specified name already exists before attempting
    /// to create a new one. It utilizes the Android SDK manager to handle the creation process and will throw an
    /// exception if any errors occur during execution.</remarks>
    public static void CreateEmulator(this AndroidSdkManager androidSdkManager)
    {
        try
        {
            var avdName = SeleniumSettings.APPIUM_EMULATOR_OR_SIMULATOR_NAME;

            if (androidSdkManager.AvdManager.ListAvds().Any(e => e.Name.HasValue(avdName)))
            {
                return;
            }

            var avdPackageId = SeleniumSettings.APPIUM_AVD_PACKAGE_ID;
            var device = SeleniumSettings.APPIUM_MOBILE_DEVICE_MODEL;
            var path = SeleniumSettings.AvdHomeScope.AndroidAvdHomeTemp;
            var skin = SeleniumSettings.APPIUM_AVD_OR_EMULATOR_SKIN;

            androidSdkManager.CreateAndroidVirtualDevice(avdName, avdPackageId, device, path, skin);
            androidSdkManager.AvdManager.ListAvds().Any(e => e.Name.HasValue(avdName)).Should().BeTrue();
        } catch (Exception e)
        {
            ReportLogLevel.EXCEPTION.WriteToConsole(e.ToString());
            throw;
        }
    }

    /// <summary>
    /// Starts the Appium server using PowerShell.
    /// </summary>
    /// <summary>
    /// Sets Appium options for the specified platform using the provided settings.
    /// </summary>
    /// <param name="platformName">The platform name.</param>
    /// <returns>The configured <see cref="AppiumOptions"/> instance.</returns>
    public static AppiumOptions SetAppiumOptions(this Platforms platformName)
    {
        var deviceName = SeleniumSettings.APPIUM_EMULATOR_OR_SIMULATOR_NAME;
        var options = new AppiumOptions
        {
            App = SeleniumSettings.APK_OR_BUNDLE_PATH,
            AutomationName = platformName switch
            {
                Platforms.Android => AutomationName.AndroidUIAutomator2,
                Platforms.Apple => AutomationName.iOSXcuiTest,
                _ => AutomationName.AndroidUIAutomator2
            },
            DeviceName = deviceName,
            PlatformName = platformName.Description()
        };
        var mobileCapabilities = SetMobileCapabilities(platformName);

        mobileCapabilities
            .Keys
            .ForEach(key =>
            {
                var value = mobileCapabilities[key];

                if (!value.ToString().IsNullOrEmpty())
                {
                    options.AddAdditionalAppiumOption(key, value);
                }
            });
        return options;
    }

    /// <summary>
    /// Configures and returns a set of mobile automation capabilities based on the specified platform settings.
    /// </summary>
    /// <remarks>Supports Android and Apple platforms by applying platform-specific capabilities. Throws an
    /// exception if an unsupported platform is specified.</remarks>
    /// <param name="platformName"></param>
    /// <returns>A dictionary containing key-value pairs representing the mobile capabilities for the selected platform. The
    /// returned dictionary can be used to initialize a mobile automation session.</returns>
    /// <exception cref="NotSupportedException">Thrown when the specified platform in the settings is not supported by this method.</exception>
    private static Dictionary<string, object> SetMobileCapabilities(Platforms platformName)
    {
        var chromeOptions = new ChromeOptions();

        chromeOptions.AddArgument("--disable-fre"); // disabled first run experience
        chromeOptions.AddArgument("--no-first-run");

        return platformName switch
        {
            Platforms.Android => new Dictionary<string, object>
            {
                { AdditionalMobileCapabilityType.AllowCors, true },
                { AndroidMobileCapabilityType.AndroidDeviceReadyTimeout, ApplicationTimeouts.VeryLong },
                { AndroidMobileCapabilityType.AndroidInstallTimeout, ApplicationTimeouts.VeryLong },
                { AndroidMobileCapabilityType.AppActivity, SeleniumSettings.APP_ACTIVITY },
                { AndroidMobileCapabilityType.AppPackage, SeleniumSettings.APK_OR_BUNDLE_PATH },
                { AndroidMobileCapabilityType.AutoGrantPermissions, true },
                { AndroidMobileCapabilityType.Avd, SeleniumSettings.APPIUM_EMULATOR_OR_SIMULATOR_NAME },
                { AndroidMobileCapabilityType.ChromeOptions, chromeOptions },
                { AndroidMobileCapabilityType.DeviceReadyTimeout, ApplicationTimeouts.VeryLong },
                { AdditionalMobileCapabilityType.NewCommandTimeout, ApplicationTimeouts.VeryLong.TimeoutToInt() },
                { AdditionalMobileCapabilityType.NoReset, false },
            },
            Platforms.Apple => new Dictionary<string, object>
            {
                { AdditionalMobileCapabilityType.AllowCors, true },
                { IOSMobileCapabilityType.BundleId, SeleniumSettings.APK_OR_BUNDLE_PATH },
                { IOSMobileCapabilityType.LaunchTimeout, ApplicationTimeouts.VeryLong.TimeoutToInt() },
                { IOSMobileCapabilityType.SafariAllowPopups, true },
                { IOSMobileCapabilityType.SafariIgnoreFraudWarning, true },
                { IOSMobileCapabilityType.SafariOpenLinksInBackground, false },
            },
            Platforms.Windows => throw new NotSupportedException($"Platform \"{platformName.Description()} is not supported in this context!"),
            _ => throw new NotSupportedException($"Platform \"{platformName.Description()} is not supported in this context!")
        };
    }
}