using System.Runtime.CompilerServices;

namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// web control not enabled exception
/// </summary>
public class WebControlNotEnabledException : InvalidElementStateException
{
    /// <summary>
    /// web control not enabled exception default constructor
    /// </summary>
    public WebControlNotEnabledException() //: this("The control was expected to be enabled, but is disabled!")
    {
    }

    /// <summary>
    /// web control not enabled exception constructor with message
    /// </summary>
    /// <param name="message"></param>
    /// <param name="callerName"></param>
    public WebControlNotEnabledException(string message, [CallerMemberName] string callerName = null) : base(message)
    {
    }
}