namespace Upmc.Automation.Selenium.Reporting;

/// <summary>
/// step action class
/// </summary>
public class StepAction
{
    /// <summary>
    /// status of the step action
    /// </summary>
    public ReportLogLevel Status { get; set; }
    /// <summary>
    /// status message of the step action
    /// </summary>
    public string StatusMessage { get; set; }
    /// <summary>
    /// screenshot associated with the step action
    /// </summary>
    public string Screenshot { get; set; }
}