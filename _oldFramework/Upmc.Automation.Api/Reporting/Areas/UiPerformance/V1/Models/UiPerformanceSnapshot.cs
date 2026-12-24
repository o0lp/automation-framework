namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;

/// <summary>
/// Represents a snapshot of UI performance metrics, including counts and collections of performance data.
/// </summary>
public class UiPerformanceSnapshot
{
    /// <summary>
    /// Gets or sets the total number of UI performance records.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Gets or sets the number of UI performance records from the last 30 days.
    /// </summary>
    public int Count30Days { get; set; }

    /// <summary>
    /// Gets or sets the collection of UI performance repositories.
    /// </summary>
    public IEnumerable<UiPerformanceRepository> Repositories { get; set; }

    /// <summary>
    /// Gets or sets the collection of the newest UI performance records.
    /// </summary>
    public IEnumerable<UiPerformanceModel> Newest { get; set; }

    /// <summary>
    /// Gets or sets the collection of the oldest UI performance records.
    /// </summary>
    public IEnumerable<UiPerformanceModel> Oldest { get; set; }
}