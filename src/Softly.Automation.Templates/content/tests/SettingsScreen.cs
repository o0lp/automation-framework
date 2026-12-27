using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using Waitr.Selenium;

namespace Company.Tests;

/// <summary>A screen object. It keeps the locators of one screen in one place, for both platforms.</summary>
public sealed class SettingsScreen(AppiumDriver driver, bool isIOS)
{
    public IWebElement Accessibility => Find(isIOS
        ? MobileBy.AccessibilityId("Accessibility")
        // Scrolls until the row is on the screen.
        : MobileBy.AndroidUIAutomator("new UiScrollable(new UiSelector().scrollable(true)).scrollIntoView(new UiSelector().text(\"Accessibility\"))"));

    private IWebElement Find(By locator)
    {
        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(30), TimeSpan.FromMilliseconds(250));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        try
        {
            return wait.Until(d => d.FindElement(locator));
        }
        catch (WebDriverTimeoutException exception)
        {
            // The elements that are on the screen instead, with the IDs to find them by.
            throw new WebDriverTimeoutException($"{locator} is not on the screen:\n{driver.PageSource}", exception);
        }
    }
}
