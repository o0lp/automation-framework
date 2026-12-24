namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;

/// <summary>
/// Represents the data required to insert a UI Performance record in version 1.
/// </summary>
public class UiPerformanceInsert
{
    /// <summary>
    /// Gets or sets the repository name.
    /// </summary>
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the environment.
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Gets or sets the URL.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the used JS heap size.
    /// </summary>
    public long UsedJSHeapSize { get; set; }

    /// <summary>
    /// Gets or sets the total JS heap size.
    /// </summary>
    public long TotalJSHeapSize { get; set; }

    /// <summary>
    /// Gets or sets the JS heap size limit.
    /// </summary>
    public long JsHeapSizeLimit { get; set; }

    /// <summary>
    /// Gets or sets the used JS heap size 2.
    /// </summary>
    public long UsedJSHeapSize2 { get; set; }

    /// <summary>
    /// Gets or sets the used JS heap size percentage.
    /// </summary>
    public double UsedJSHeapSizePercentage { get; set; }
}