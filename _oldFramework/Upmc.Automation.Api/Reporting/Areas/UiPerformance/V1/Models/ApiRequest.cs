namespace Upmc.Automation.Api.Reporting.Areas.UiPerformance.V1.Models;

/// <summary>
/// Represents a UI Performance API request, including URL and JavaScript heap size metrics.
/// </summary>
public class ApiRequest
{
    /// <summary>
    /// Gets or sets the URL for the UI performance request.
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
}