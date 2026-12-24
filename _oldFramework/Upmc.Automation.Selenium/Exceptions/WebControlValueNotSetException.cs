using System.Runtime.CompilerServices;

namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// web control value not set exception
/// </summary>
public class WebControlValueNotSetException : WebDriverException
{
    /// <summary>
    /// web control value not set exception
    /// </summary>
    public WebControlValueNotSetException() //: this("The UI Web Control value was not set to the requested value")
    {
    }

    /// <summary>
    /// web control value not set exception
    /// </summary>
    /// <param name="expectedValue"></param>
    /// <param name="actualValue"></param>
    /// <param name="callerName"></param>
    public WebControlValueNotSetException(string expectedValue, string actualValue, [CallerMemberName] string callerName = null)
        : this($"The UI Web Control value could not be set to the requested value. Expected value:'{expectedValue}' Actual value:'{actualValue}'")
    {
    }

    /// <summary>
    /// web control value not set exception
    /// </summary>
    /// <param name="message"></param>
    /// <param name="callerName"></param>
    public WebControlValueNotSetException(string message, [CallerMemberName] string callerName = null) : base(message)
    {
    }
}