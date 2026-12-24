namespace Upmc.Automation.Selenium.WebControls;

/// <summary>
/// element base class
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public class ElementBase(IWebElement element, SeleniumBase autoBase) : WebControlAccessibility(element, autoBase);
