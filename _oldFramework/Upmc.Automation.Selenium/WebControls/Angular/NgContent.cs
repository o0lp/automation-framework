namespace Upmc.Automation.Selenium.WebControls.Angular;

/// <summary>
/// ng-content web control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class NgContent(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : NgElementBase(mappedElement, seleniumBaseInstance);