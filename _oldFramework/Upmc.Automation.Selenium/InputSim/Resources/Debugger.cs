namespace Upmc.Automation.Selenium.InputSim.Resources;

/// <summary>
/// the class that holds info and options for debugging
/// </summary>
public class Debugger : IDebugger
{
    /// <summary>
    /// A <see cref="string"/> that holds the author of this code.
    /// </summary>
    public string Author => "QA Automation";

    /// <summary>
    /// A <see cref="bool"/> specified whether debug info should be printed. Default false.
    /// </summary>
    public bool DoDebugInfo { get; set; } = false;

    /// <summary>
    /// A <see cref="string"/> that holds the current version of <see cref="InputSim32"/>.
    /// </summary>
    public string Version => "1.0.0.1";

    /// <summary>
    /// A method used for logging the info. Depends on <see cref="DoDebugInfo"/>.
    /// </summary>
    /// <param name="message">The message that should be logged to the console</param>
    public void Log(string message)
    {
        if (DoDebugInfo)
        {
            //ReportLogLevel.DEBUG.WriteToConsole($"{message}");
        }
    }
}