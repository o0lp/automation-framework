using System.Runtime.CompilerServices;

namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// web page not loaded exception
/// </summary>
public class WebPageNotLoadedException : WebDriverException
{
    /// <summary>
    /// web page not loaded exception
    /// </summary>
    public WebPageNotLoadedException() //: this("The Application view was not loaded")
    {
    }

    /// <summary>
    /// web page not loaded exception
    /// </summary>
    /// <param name="message"></param>
    /// <param name="callerName"></param>
    public WebPageNotLoadedException(string message, [CallerMemberName] string callerName = null) : base(message)
    {
    }
}