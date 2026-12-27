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
        var server = new Uri(Environment.GetEnvironmentVariable("APPIUM_URL") ?? "http://127.0.0.1:4723");
        var app = Environment.GetEnvironmentVariable("MOBILE_APP");
        var options = new AppiumOptions
        {
            PlatformName = IsIOS ? "iOS" : "Android",
            AutomationName = IsIOS ? "XCUITest" : "UiAutomator2",
        };

        if (Environment.GetEnvironmentVariable("MOBILE_DEVICE") is { Length: > 0 } device)
        {
            options.DeviceName = device;
        }

        if (app is { Length: > 0 })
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

        // The first start takes minutes, because Appium installs its helper app on the device.
        var startTimeout = TimeSpan.FromMinutes(10);
        return IsIOS ? new IOSDriver(server, options, startTimeout) : new AndroidDriver(server, options, startTimeout);
    }
}
