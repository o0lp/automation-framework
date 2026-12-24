using System.Runtime.CompilerServices;

namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// web control value not found exception
/// </summary>
public class WebControlValueNotFoundException : InvalidElementStateException
{
    /// <summary>
    /// web control value not found exception default constructor
    /// </summary>
    public WebControlValueNotFoundException() //: this("The expected value was not found within the Web UI Grid Control")
    {
    }

    /// <summary>
    /// web control value not found exception constructor with message
    /// </summary>
    /// <param name="message"></param>
    /// <param name="callerName"></param>
    public WebControlValueNotFoundException(string message, [CallerMemberName] string callerName = null) : base(message)
    {
    }
}