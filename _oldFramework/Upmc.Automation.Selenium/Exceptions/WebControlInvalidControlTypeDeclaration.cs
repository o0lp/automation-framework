using System.Runtime.CompilerServices;

namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// Exception to indicate cannot wrap current object as the requested type of element.
/// </summary>
/// <seealso cref="System.Exception" />
public class WebControlInvalidControlTypeDeclaration : Exception
{
    /// <summary>
    /// web control invalid control type declaration
    /// </summary>
    public WebControlInvalidControlTypeDeclaration() : base($"Cannot wrap the current object as the requested type of element!")
    {
    }

    /// <summary>
    /// web control invalid control type declaration
    /// </summary>
    /// <param name="message"></param>
    public WebControlInvalidControlTypeDeclaration(string message) : base(message)
    {
    }

    /// <summary>
    /// web control invalid control type declaration
    /// </summary>
    /// <param name="message"></param>
    /// <param name="callerName"></param>
    public WebControlInvalidControlTypeDeclaration(string message, [CallerMemberName] string callerName = null) : base($"{callerName} {message}")
    {
    }
}