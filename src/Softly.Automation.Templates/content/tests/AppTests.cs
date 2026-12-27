#if (NUNIT)
using NUnit.Framework;
#elif (MSTEST)
using Microsoft.VisualStudio.TestTools.UnitTesting;
#else
using Xunit;
#endif
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.iOS;
#if (NUNIT)
using Softly.Automation.NUnit;
#elif (MSTEST)
using Softly.Automation.MSTest;
#else
using Softly.Automation.XUnit.V3;
#endif

namespace Company.Tests;

/// <summary>
/// The base class of the mobile tests. They need an Appium server, and an Android or iOS device, emulator or simulator.
/// Guide: https://automation-framework.o0lp.com/docs/mobile-testing.html
/// </summary>
#if (XUNIT)
public abstract class AppTests(ITestOutputHelper output) : SoftlyTest(output)
#else
public abstract class AppTests : SoftlyTest
#endif
{
    /// <summary>Set MOBILE_PLATFORM to ios to test on an iPhone or iPad. The default is Android.</summary>
    protected static bool IsIOS { get; } =
        string.Equals(Environment.GetEnvironmentVariable("MOBILE_PLATFORM"), "ios", StringComparison.OrdinalIgnoreCase);

    /// <summary>Opens the app in MOBILE_APP, a path to an .apk, .app or .ipa file, or else the device's Settings app.</summary>
    protected static AppiumDriver OpenApp()
    {
        var options = new AppiumOptions();
        if (Environment.GetEnvironmentVariable("MOBILE_APP") is { Length: > 0 } app)
        {
            options.App = Path.GetFullPath(app);
        }
        else if (IsIOS)
        {
            options.AddAdditionalAppiumOption("bundleId", "com.apple.Preferences");
        }
        else
        {
            options.AddAdditionalAppiumOption("appPackage", "com.android.settings");
            options.AddAdditionalAppiumOption("appActivity", ".Settings");
        }

        return Start(options);
    }

    /// <summary>Starts what the options ask for, on the device in MOBILE_DEVICE or else on the one that Appium finds.</summary>
    protected static AppiumDriver Start(AppiumOptions options)
    {
        var server = new Uri(Environment.GetEnvironmentVariable("APPIUM_URL") ?? "http://127.0.0.1:4723");
        if (Environment.GetEnvironmentVariable("MOBILE_DEVICE") is { Length: > 0 } device)
        {
            options.AddAdditionalAppiumOption("udid", device);
        }

        // The first start takes minutes, because Appium installs its helper app on the device. On iOS, it also builds it.
        var startTimeout = TimeSpan.FromMinutes(15);
        if (IsIOS)
        {
            options.PlatformName = "iOS";
            options.AutomationName = "XCUITest";
            options.AddAdditionalAppiumOption("simulatorStartupTimeout", 300_000);
            options.AddAdditionalAppiumOption("wdaLaunchTimeout", 600_000);
            options.AddAdditionalAppiumOption("webviewConnectTimeout", 60_000);
            return new IOSDriver(server, options, startTimeout);
        }

        options.PlatformName = "Android";
        options.AutomationName = "UiAutomator2";
        return new AndroidDriver(server, options, startTimeout);
    }
}
