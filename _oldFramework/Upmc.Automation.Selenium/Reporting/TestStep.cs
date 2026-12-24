namespace Upmc.Automation.Selenium.Reporting;

/// <summary>
/// test step class
/// </summary>
public class TestStep
{
    /// <summary>
    /// scenario name
    /// </summary>
    public string ScenarioName { get; set; }

    /// <summary>
    /// step name
    /// </summary>
    public string StepName { get; set; }

    /// <summary>
    /// step actions
    /// </summary>
    public List<StepAction> StepActions { get; set; }

    /// <summary>
    /// status of the step
    /// </summary>
    public ReportLogLevel Status { get; set; }

    /// <summary>
    /// step number
    /// </summary>
    public int StepNumber { get; set; }
}