namespace Upmc.Automation.Selenium.Interfaces;

internal interface IWebDriverType
{
    EventFiringWebDriver WebDriver { get; set; }
    int ProcessId { get; set; }
}