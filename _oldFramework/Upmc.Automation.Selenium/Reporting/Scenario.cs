namespace Upmc.Automation.Selenium.Reporting;

/// <summary>
/// scenario details for reporting
/// </summary>
public class Scenario
{
    /// <summary>
    /// pass
    /// </summary>
    public int PassCount { get; set; }
    /// <summary>
    /// fail
    /// </summary>
    public int FailCount { get; set; }
    /// <summary>
    /// inconclusive
    /// </summary>
    public int InconclusiveCount { get; set; }
    /// <summary>
    /// warning
    /// </summary>
    public int WarningCount { get; set; }
    /// <summary>
    /// scenario passed
    /// </summary>
    public bool ScenarioPassed { get; set; }
    /// <summary>
    /// execution begin time
    /// </summary>
    public DateTimeOffset ExecutionBeginTime { get; set; }
    /// <summary>
    /// execution end time
    /// </summary>
    public DateTimeOffset ExecutionEndTime { get; set; }
    /// <summary>
    /// steps
    /// </summary>
    public List<TestStep> Steps { get; set; }
    /// <summary>
    /// feature name
    /// </summary>
    public string FeatureName { get; set; }
    /// <summary>
    /// scenario name
    /// </summary>
    public string ScenarioName { get; set; }
}