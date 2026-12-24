namespace Upmc.Automation.Selenium.Reporting;

/// <summary>
/// feature report class
/// </summary>
public class Feature
{
    /// <summary>
    /// pas count
    /// </summary>
    public int PassCount { get; set; }
    /// <summary>
    /// fail count
    /// </summary>
    public int FailCount { get; set; }
    /// <summary>
    /// inconclusive count
    /// </summary>
    public int InconclusiveCount { get; set; }
    /// <summary>
    /// warning count
    /// </summary>
    public int WarningCount { get; set; }
    /// <summary>
    /// feature passed
    /// </summary>
    public bool FeaturePassed { get; set; }
    /// <summary>
    /// scenarios
    /// </summary>
    public List<Scenario> Scenarios { get; set; }
    /// <summary>
    /// feature name
    /// </summary>
    public string FeatureName { get; set; }
    /// <summary>
    /// feature result file path
    /// </summary>
    public string FeatureResultFilePath { get; set; }
}