using System.Runtime.CompilerServices;

namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// web application error exception
/// </summary>
public class WebApplicationError : Exception
{
    /// <summary>
    /// web application error exception default constructor
    /// </summary>
    public WebApplicationError() //: this("The expected value was not found within the current view context")
    {
    }

    /// <summary>
    /// web application error exception constructor with message
    /// </summary>
    /// <param name="message"></param>
    /// <param name="callerName"></param>
    public WebApplicationError(string message, [CallerMemberName] string callerName = null) : base(message)
    {
    }

    /// <summary>
    /// web application error exception constructor with message and inner exception
    /// </summary>
    /// <param name="message"></param>
    /// <param name="exception"></param>
    /// <param name="callerName"></param>
    public WebApplicationError(string message, Exception exception, [CallerMemberName] string callerName = null) : base(message, exception)
    {
    }
}