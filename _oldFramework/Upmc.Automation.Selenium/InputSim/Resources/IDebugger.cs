namespace Upmc.Automation.Selenium.InputSim.Resources;

/// <summary>
/// idebugger interface for InputSim32
/// </summary>
public interface IDebugger
{
    /// <summary>
    /// A <see cref="string"/> that holds the author of this code.
    /// </summary>
    public string Author => "QA Automation";

    /// <summary>
    /// A <see cref="bool"/> that tells wether debug info should be printed to the console. Default false.
    /// </summary>
    public bool DoDebugInfo { get; set; }

    /// <summary>
    /// A <see cref="string"/> that holds the current version of <see cref="InputSim32"/>.
    /// </summary>
    public string Version => "1.0.0";

    /// <summary>
    /// A method used for logging the info. Depends on <see cref="DoDebugInfo"/>.
    /// </summary>
    /// <param name="message">The message that should be logged to the console</param>
    public void Log(string message);
}