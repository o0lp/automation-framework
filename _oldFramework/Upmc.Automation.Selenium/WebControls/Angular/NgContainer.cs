namespace Upmc.Automation.Selenium.WebControls.Angular;

/// <summary>
/// ng-container web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class NgContainer(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : NgElementBase(mappedElement, seleniumBaseInstance);