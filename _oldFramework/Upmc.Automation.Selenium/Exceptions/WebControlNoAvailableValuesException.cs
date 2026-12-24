using System.Runtime.CompilerServices;

namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// web control has no available values exception
/// </summary>
public class WebControlNoAvailableValuesException : Exception
{
    /// <summary>
    /// web control has no available values exception
    /// </summary>
    public WebControlNoAvailableValuesException() //: this("No values available for the control under test")
    {
    }

    /// <summary>
    /// web control has no available values exception
    /// </summary>
    /// <param name="message"></param>
    /// <param name="callerName"></param>
    public WebControlNoAvailableValuesException(string message, [CallerMemberName] string callerName = null) : base(message)
    {
    }
}