namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// web control not collapsed exception
/// </summary>
/// <param name="message"></param>
public class WebControlNotCollapsedException(string message) : Exception(message)
{
    /// <summary>
    /// web control not collapsed exception
    /// </summary>
    public WebControlNotCollapsedException() : this("The web Control was expected to be collapsed!")
    {
    }
}