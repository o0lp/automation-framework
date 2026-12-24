namespace Upmc.Automation.Selenium.WebControls.Angular;

/// <summary>
/// ng element base class
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class NgElementBase(IWebElement element, SeleniumBase autoBase) : ElementBase(element, autoBase);
