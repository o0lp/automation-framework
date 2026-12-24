namespace Upmc.Automation.Selenium.Interfaces;

internal interface IWebDriverFactory
{
    EventFiringWebDriver CreateEventFiringWebDriverInstance();
    void Destroy(DateTime startTime);
    WebDriverType DriverTypeInstance { get; set; }
}