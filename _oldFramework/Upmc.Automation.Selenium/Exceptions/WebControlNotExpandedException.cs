namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// web control not expanded exception
/// </summary>
/// <param name="message"></param>
public class WebControlNotExpandedException(string message) : InvalidElementStateException(message)
{
    /// <summary>
    /// web control not expanded exception
    /// </summary>
    public WebControlNotExpandedException() : this("The UI Web Control was not expanded")
    {
    }
}