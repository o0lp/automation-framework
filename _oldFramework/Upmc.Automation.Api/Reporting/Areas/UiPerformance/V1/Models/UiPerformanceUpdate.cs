namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;

/// <summary>
/// Represents an update model for UI performance metrics.
/// </summary>
public class UiPerformanceUpdate
{
    /// <summary>
    /// Gets or sets the URL of the page being measured.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the used JavaScript heap size in bytes.
    /// </summary>
    public long UsedJSHeapSize { get; set; }

    /// <summary>
    /// Gets or sets the total JavaScript heap size in bytes.
    /// </summary>
    public long TotalJSHeapSize { get; set; }

    /// <summary>
    /// Gets or sets the JavaScript heap size limit in bytes.
    /// </summary>
    public long JsHeapSizeLimit { get; set; }

    /// <summary>
    /// Gets or sets the secondary used JavaScript heap size in bytes.
    /// </summary>
    public long UsedJSHeapSize2 { get; set; }

    /// <summary>
    /// Gets or sets the percentage of used JavaScript heap size.
    /// </summary>
    public double UsedJSHeapSizePercentage { get; set; }
}