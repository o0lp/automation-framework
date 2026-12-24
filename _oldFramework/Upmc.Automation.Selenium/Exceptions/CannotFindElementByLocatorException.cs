namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// cannot find element by locator exception
/// </summary>
/// <param name="by"></param>
/// <param name="context"></param>
/// <param name="originalException"></param>
public class CannotFindElementByLocatorException(By by, ISearchContext context, Exception originalException = null)
    : NoSuchElementException($"Cannot find element by locator {by.Criteria}", originalException)
{
    private By By { get; } = by;
    private ISearchContext Context { get; } = context;
}