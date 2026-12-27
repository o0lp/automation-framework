using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.iOS;
using Softly.Extensions;
using Waitr.Selenium;

namespace Shop.Mobile;

/// <summary>eng/mobile-check.sh adds this to a project from the template. docs/mobile-testing.md shows the same steps.</summary>
public sealed class MobileBrowserTests : AppTests
{
    [Test]
    public void ShowsAPageInTheBrowserOfTheDevice()
    {
        var options = new AppiumOptions
        {
            PlatformName = IsIOS ? "iOS" : "Android",
            AutomationName = IsIOS ? "XCUITest" : "UiAutomator2",
            BrowserName = IsIOS ? "Safari" : "Chrome",
        };
        if (Environment.GetEnvironmentVariable("MOBILE_DEVICE") is { Length: > 0 } device)
        {
            options.DeviceName = device;
        }

        var server = new Uri("http://127.0.0.1:4723");
        var startTimeout = TimeSpan.FromMinutes(10);
        using AppiumDriver driver = IsIOS
            ? new IOSDriver(server, options, startTimeout)
            : new AndroidDriver(server, options, startTimeout);
        driver.Navigate().GoToUrl("https://practice-automation.o0lp.com/");

        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(30), TimeSpan.FromMilliseconds(250));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        var heading = wait.Until(d => d.FindElement(By.CssSelector("[data-testid='hero-heading']")));

        heading.Text.ContainsText("test automation");
        // A page wider than the screen makes people scroll sideways.
        driver.ExecuteScript("return document.documentElement.scrollWidth <= window.innerWidth").IsEqualTo(true);
    }
}
