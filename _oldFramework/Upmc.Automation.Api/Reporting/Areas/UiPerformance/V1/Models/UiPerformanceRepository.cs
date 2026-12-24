namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;

/// <summary>
/// Represents a UI Performance repository and its associated count.
/// </summary>
public class UiPerformanceRepository
{
    /// <summary>
    /// Gets or sets the repository name.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the count.
    /// </summary>
    public int Count { get; set; }
}